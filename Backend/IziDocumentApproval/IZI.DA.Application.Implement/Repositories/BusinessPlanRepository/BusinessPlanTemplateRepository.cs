using Dapper;
using IZI.DA.Application.Dto.Args.BusinessPlan;
using IZI.DA.Application.Dto.DTOs.BusinessPlan;
using IZI.DA.Application.Dto.DTOs.Formula;
using IZI.DA.Application.Interface.Interface.IRepositories.IBusinessPlan;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Queries.Queries.BusinessPlan;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories.BusinessPlanRepository;

public class BusinessPlanTemplateRepository : IBusinessPlanTemplateRepository
{
    private readonly IConfiguration _configuration;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;

    public BusinessPlanTemplateRepository(IConfiguration configuration, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _referenceService = referenceService;
        _auditService = auditService;
    }

    public async Task<TemplateApi<BusinessPlanTemplateDTO>> CloneBusinessPlanTemplate(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findTemplate = await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplate>(BusinessPlanTemplateSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_TEMPLATE");
            }

            BusinessPlanTemplate newTemplate = new BusinessPlanTemplate();
            newTemplate.Id = Guid.NewGuid();
            newTemplate.Name = string.Format("Clone_{0}", findTemplate.Name);
            newTemplate.IsDefault = false;
            await _auditService.SetAuditFields(newTemplate, idUserCurrent, true);


            var addArrayItem = new List<BusinessPlanTemplateDetail>();

            var findTemplateDetail = await connection.QueryAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetByBusinessPlanTemplateId, new { BusinessPlanTemplateId = findTemplate.Id }, transaction: tran);
            if (findTemplateDetail.Any())
            {
                foreach (var item in findTemplateDetail)
                {
                    Guid businessPlanTemplateDetailId = item.Id;
                    var newItem = item;
                    newItem.Id = Guid.NewGuid();
                    newItem.BusinessPlanTemplateId = newTemplate.Id;
                    await _auditService.SetAuditFields(newItem, idUserCurrent, true);

                    addArrayItem.Add(newItem);
                }
            }


            foreach (var item in addArrayItem)
            {
                if (!string.IsNullOrEmpty(item.InternalFormula))
                {
                    var newFormulaDTO = JsonConvert.DeserializeObject<List<ReportFormulaDTOV2>>(item.InternalFormula);
                    if (newFormulaDTO != null)
                    {
                        newFormulaDTO.OrderBy(x => x.Index);
                        foreach (var formula in newFormulaDTO)
                        {
                            var findDetail = addArrayItem.FirstOrDefault(x => x.Index == formula.Index);
                            if (findDetail != null)
                            {
                                formula.Id = findDetail.Id;
                                formula.Index = findDetail.Index;
                                formula.FormulaId = findDetail.Id;
                                formula.FormulaName = findDetail.Name;
                            }
                        }
                        item.InternalFormula = JsonConvert.SerializeObject(newFormulaDTO);
                    }
                }
            }

            await connection.ExecuteAsync(BusinessPlanTemplateSqlQueries.QueryInsert, newTemplate, tran);


            foreach (var item in addArrayItem)
                await connection.ExecuteAsync(BusinessPlanTemplateDetailsSqlQueries.QueryInsert, item, transaction: tran);

            tran.Commit();
            return new TemplateApi<BusinessPlanTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<BusinessPlanTemplateDTO>> DeleteBusinessPlanTemplate(Guid id, Guid userId, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findTemplate = await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplate>(BusinessPlanTemplateSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_TEMPLATE");
            }
            else if (findTemplate.IsDefault == true)
            {
                throw new Exception($"CANNOT_DELETE_TEMPLATE_DEFAULT");
            }

            var find = (await connection.QueryAsync<BusinessPlan>(BusinessPlanSqlQueries.QueryGetAll, transaction: tran)).ToList();
            if (find.Any(e => e.BusinessPlanTemplateId == id))
            {
                throw new Exception("CANNOT_DELETE_TEMPLATE_USED");
            }

            var findTemplateDetails = (await connection.QueryAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetByBusinessPlanTemplateId, new { BusinessPlanTemplateId = id }, transaction: tran)).ToList();

            foreach (var item in findTemplateDetails)
            {
                await connection.ExecuteAsync(BusinessPlanTemplateDetailsSqlQueries.QueryDeleteById, new { Id = item.Id }, transaction: tran);
            }

            await connection.ExecuteAsync(BusinessPlanTemplateSqlQueries.QueryDeleteById, new { Id = id }, transaction: tran);

            tran.Commit();
            return new TemplateApi<BusinessPlanTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanTemplateDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<BusinessPlanTemplate>(BusinessPlanTemplateSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<BusinessPlanTemplateDTO>()), datas.Count);
    }

    public Task<TemplateApi<BusinessPlanTemplateDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanTemplateDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplate>(BusinessPlanTemplateSqlQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            List<BusinessPlanTemplateDetail> details = (await connection.QueryAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetByBusinessPlanTemplateId, new { BusinessPlanTemplateId = data.Id })).ToList();

            data.BusinessPlanTemplateDetails = details;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<BusinessPlanTemplateDTO>());
    }

    public Task<TemplateApi<BusinessPlanTemplateDTO>> InsertAsync(BusinessPlanTemplateDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<BusinessPlanTemplateDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanTemplateDTO>> SetDefaultBusinessPlanTemplate(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findTemplate = await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplate>(BusinessPlanTemplateSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_TEMPLATE");
            }
            findTemplate.IsDefault = true;

            await _auditService.SetAuditFields(findTemplate, idUserCurrent, false);

            await connection.ExecuteAsync(BusinessPlanTemplateSqlQueries.QueryUpdate, findTemplate, transaction: tran);


            var findTemplates = (await connection.QueryAsync<BusinessPlanTemplate>(BusinessPlanTemplateSqlQueries.QueryGetAll, transaction: tran)).ToList();

            foreach (var item in findTemplates.Where(e => e.Id != id && e.IsDefault))
            {
                item.IsDefault = false;
                await _auditService.SetAuditFields(item, idUserCurrent, false);
                await connection.ExecuteAsync(BusinessPlanTemplateSqlQueries.QueryUpdate, item, transaction: tran);
            }

            tran.Commit();
            return new TemplateApi<BusinessPlanTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public Task<TemplateApi<BusinessPlanTemplateDTO>> UpdateAsync(BusinessPlanTemplateDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanTemplateDTO>> UpSertBusinessPlanTemplate(BusinessPlanTemplateArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var findTemplate = (await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplate>(BusinessPlanTemplateSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

            if (findTemplate == null)
            {
                throw new Exception("CANNOT_FIND_BUSINESS_PLAN_TEMPLATE");
            }
            else if (findTemplate.IsDefault)
            {
                throw new Exception("CANNOT_UPSERT_BUSINESS_PLAN_TEMPLATE_DEFAULT");
            }
            else if (!string.IsNullOrEmpty(args.Name))
            {
                findTemplate.Name = args.Name;

                await _auditService.SetAuditFields(findTemplate, idUserCurrent, false);

                await connection.ExecuteAsync(BusinessPlanTemplateSqlQueries.QueryUpdate, findTemplate, transaction: tran);
            }

            var details = (await connection.QueryAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetByBusinessPlanTemplateId, new { BusinessPlanTemplateId = findTemplate.Id }, transaction: tran)).ToList();

            foreach (var entry in args.BusinessPlanTemplateDetails.Select((value, index) => new { Item = value, Line = index + 1 }))
            {
                var item = entry.Item;
                var lineNumber = entry.Line;
                var existingKhMasterData = await connection.QueryFirstOrDefaultAsync<KHMasterData>(KHMasterDataSqlQueries.QueryGetById, new { Id = item.KhId }, transaction: tran);

                if (item.BusinessPlanTemplateId.HasValue)
                {
                    var existingTemplate = await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplate>(
                        BusinessPlanTemplateSqlQueries.QueryGetById,
                        new { Id = item.BusinessPlanTemplateId },
                        transaction: tran);

                    if (existingTemplate == null)
                    {
                        throw new Exception($"ITEM_NOT_FOUND_BUSINESS_PLAN_TEMPLATE => INDEX_{lineNumber}");
                    }
                }

                if (item.VatRateId.HasValue)
                {
                    var existingVatRate = await connection.QueryFirstOrDefaultAsync<VatRate>(
                        VatRateSqlQueries.QueryGetVatRateById,
                        new { Id = item.VatRateId },
                        transaction: tran);

                    if (existingVatRate == null)
                    {
                        throw new Exception($"ITEM_NOT_FOUND_VAT_RATE => INDEX_{lineNumber}");
                    }
                }

                if (item.UomId.HasValue)
                {
                    var existingUnitOfMeasure = await connection.QueryFirstOrDefaultAsync<UnitOfMeasure>(
                        UnitOfMeasureSqlQueries.QueryGetUnitOfMeasureById,
                        new { Id = item.UomId },
                        transaction: tran);

                    if (existingUnitOfMeasure == null)
                    {
                        throw new Exception($"ITEM_NOT_FOUND_UNIT_OF_MEASURE => INDEX_{lineNumber}");
                    }
                }


                if (item.Id == null || item.Id == Guid.Empty)
                {
                    if (item.Index == 0)
                    {
                        throw new Exception($"{item.IndexCode} - {item.Name} => INDEX IS REQUIRED");
                    }

                    var newItem = new BusinessPlanTemplateDetail();
                    newItem.Id = Guid.NewGuid();
                    newItem.BusinessPlanTemplateId = findTemplate.Id;
                    newItem.Name = item.Name;
                    newItem.Index = item.Index;
                    newItem.IndexCode = item.IndexCode;
                    newItem.PartOf = item.PartOf;
                    newItem.IsBold = item.IsBold;
                    newItem.IsInternalFormula = item.IsTitle;
                    newItem.VatRateId = item.VatRateId;
                    newItem.IsTitle = item.IsTitle;
                    newItem.IsUseKh = item.IsUseKh;
                    newItem.KhId = item.KhId;
                    newItem.UomId = item.UomId;

                    if (item.KhId.HasValue && item.IsUseKh == true)
                    {
                        if (existingKhMasterData == null)
                        {
                            throw new Exception($"ITEM_NOT_FOUND_KH_MASTER_DATA => INDEX_{lineNumber}");
                        }
                        else
                        {
                            newItem.Name = existingKhMasterData.Name;
                        }
                    }

                    await _auditService.SetAuditFields(newItem, idUserCurrent, true);

                    await connection.ExecuteAsync(BusinessPlanTemplateDetailsSqlQueries.QueryInsert, newItem, transaction: tran);
                }
                else
                {
                    var findCurrentItem = details.FirstOrDefault(x => x.Id == item.Id);

                    if (findCurrentItem == null)
                    {
                        throw new Exception($"CANNOT_FIND_EXPLANATION_TEMPLATE => INDEX_{lineNumber}");
                    }

                    details = details.Where(x => x.Id != item.Id).ToList();

                    findCurrentItem.Name = item.Name;
                    findCurrentItem.Index = item.Index;
                    findCurrentItem.IndexCode = item.IndexCode;
                    findCurrentItem.PartOf = item.PartOf;
                    findCurrentItem.IsBold = item.IsBold;
                    findCurrentItem.IsInternalFormula = item.IsTitle;
                    findCurrentItem.VatRateId = item.VatRateId;
                    findCurrentItem.IsTitle = item.IsTitle;
                    findCurrentItem.IsUseKh = item.IsUseKh;
                    findCurrentItem.KhId = item.KhId;
                    findCurrentItem.UomId = item.UomId;

                    if (item.KhId.HasValue && item.IsUseKh == true)
                    {
                        if (existingKhMasterData == null)
                        {
                            throw new Exception($"ITEM_NOT_FOUND_KH_MASTER_DATA => INDEX_{lineNumber}");
                        }
                        else
                        {
                            findCurrentItem.Name = existingKhMasterData.Name;
                        }
                    }

                    await _auditService.SetAuditFields(findCurrentItem, idUserCurrent, false);

                    await connection.ExecuteAsync(BusinessPlanTemplateDetailsSqlQueries.QueryUpdate, findCurrentItem, transaction: tran);
                }
            }

            tran.Commit();
            return new TemplateApi<BusinessPlanTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }
}

