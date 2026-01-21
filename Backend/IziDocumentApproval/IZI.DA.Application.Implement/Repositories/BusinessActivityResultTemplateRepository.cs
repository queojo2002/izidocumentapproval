using Dapper;
using IZI.DA.Application.Dto.Args.BusinessActivityResults;
using IZI.DA.Application.Dto.DTOs.BusinessActivityResults;
using IZI.DA.Application.Dto.DTOs.Formula;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Queries.Queries.BusinessActivityResult;
using IZI.DA.Application.Queries.Queries.CashFlow;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

public class BusinessActivityResultTemplateRepository : IBusinessActivityResultTemplateRepository
{

    private readonly IConfiguration _configuration;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;

    public BusinessActivityResultTemplateRepository(IConfiguration configuration, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _referenceService = referenceService;
        _auditService = auditService;
    }

    public async Task<TemplateApi<BusinessActivityResultTemplateDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<BusinessActivityResultTemplateDTO>()), datas.Count);
    }

    public async Task<TemplateApi<BusinessActivityResultTemplateDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            List<BusinessActivityResultTemplateDetail> details = (await connection.QueryAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetByBusinessActivityResultTemplateId, new { BusinessActivityResultTemplateId = data.Id })).ToList();

            data.BusinessActivityResultTemplateDetails = details;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<BusinessActivityResultTemplateDTO>());
    }

    public async Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> GetListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateId(Guid businessActivityResultTemplateId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetByBusinessActivityResultTemplateId, new { BusinessActivityResultTemplateId = businessActivityResultTemplateId })).ToList();

        foreach (var item in datas)
        {
            if (item.IsInternalFormula)
            {
                if (!string.IsNullOrEmpty(item.InternalFormulaOpeningBalances))
                {
                    List<BusinessActivityResultTemplateDetailOpeningBalanceMappingDTO> openingBalanceMappingDTOs = new List<BusinessActivityResultTemplateDetailOpeningBalanceMappingDTO>();

                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(item.InternalFormulaOpeningBalances);

                    foreach (var itemParseData in parseData!.OrderBy(x => x.Index).ToList())
                    {
                        var businessActivityResultTemplateDetail = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetById, new { Id = itemParseData.Id }));

                        if (businessActivityResultTemplateDetail == null)
                        {
                            throw new Exception("CANNOT_FIND_ITEM_PARSE_DATA");
                        }

                        BusinessActivityResultTemplateDetailOpeningBalanceMappingDTO openingBalanceMappingDTO = new BusinessActivityResultTemplateDetailOpeningBalanceMappingDTO()
                        {
                            Id = itemParseData.Id != null ? itemParseData.Id.Value : itemParseData.FormulaId,
                            ReportFormulaId = itemParseData.Id != null ? itemParseData.Id.Value : itemParseData.FormulaId,
                            ReportFormula = new ReportFormulaDTO()
                            {
                                Id = itemParseData.Id,
                                Index = itemParseData.Index,
                                Operator = itemParseData.Operator,
                                FormulaName = businessActivityResultTemplateDetail.IndexCode + "." + businessActivityResultTemplateDetail.Name,
                                FormulaId = itemParseData.FormulaId,
                            }
                        };

                        openingBalanceMappingDTOs.Add(openingBalanceMappingDTO);
                    }

                    item.BusinessActivityResultTemplateDetailOpeningBalanceMappings = openingBalanceMappingDTOs.Select(u => u.Adapt<BusinessActivityResultTemplateDetailOpeningBalanceMapping>()).ToList();
                }

                if (!string.IsNullOrEmpty(item.InternalFormulaClosingBalances))
                {
                    List<BusinessActivityResultTemplateDetailClosingBalanceMappingDTO> closingBalanceMappingDTOs = new List<BusinessActivityResultTemplateDetailClosingBalanceMappingDTO>();

                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(item.InternalFormulaClosingBalances);

                    foreach (var itemParseData in parseData!.OrderBy(x => x.Index).ToList())
                    {
                        var cashFlowTemplateDetail = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = itemParseData.Id }));

                        if (cashFlowTemplateDetail == null)
                        {
                            throw new Exception("CANNOT_FIND_ITEM_PARSE_DATA");
                        }

                        BusinessActivityResultTemplateDetailClosingBalanceMappingDTO closingBalanceMappingDTO = new BusinessActivityResultTemplateDetailClosingBalanceMappingDTO()
                        {
                            Id = itemParseData.Id != null ? itemParseData.Id.Value : itemParseData.FormulaId,
                            ReportFormulaId = itemParseData.Id != null ? itemParseData.Id.Value : itemParseData.FormulaId,
                            ReportFormula = new ReportFormulaDTO()
                            {
                                Id = itemParseData.Id,
                                Index = itemParseData.Index,
                                Operator = itemParseData.Operator,
                                FormulaName = cashFlowTemplateDetail.IndexCode + "." + cashFlowTemplateDetail.Name,
                                FormulaId = itemParseData.FormulaId,
                            }
                        };

                        closingBalanceMappingDTOs.Add(closingBalanceMappingDTO);
                    }

                    item.BusinessActivityResultTemplateDetailClosingBalanceMappings = closingBalanceMappingDTOs.Select(u => u.Adapt<BusinessActivityResultTemplateDetailClosingBalanceMapping>()).ToList();
                }
            }
            else
            {
                var findItemDetailOpen = (await connection.QueryAsync<BusinessActivityResultTemplateDetailOpeningBalanceMapping>(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = item.Id })).ToList();

                if (findItemDetailOpen.Count > 0)
                {
                    foreach (var itemOP in findItemDetailOpen)
                    {
                        var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemOP.ReportFormulaId }));
                        itemOP.ReportFormula = formula;
                    }
                }

                var findItemDetailClo = (await connection.QueryAsync<BusinessActivityResultTemplateDetailClosingBalanceMapping>(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = item.Id })).ToList();

                if (findItemDetailClo.Count > 0)
                {
                    foreach (var itemClo in findItemDetailClo)
                    {
                        var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemClo.ReportFormulaId }));
                        itemClo.ReportFormula = formula;
                    }
                }

                item.BusinessActivityResultTemplateDetailOpeningBalanceMappings = findItemDetailOpen;
                item.BusinessActivityResultTemplateDetailClosingBalanceMappings = findItemDetailClo;
            }
        }


        return new Pagination().HandleGetAllRespond(0, 0, datas.Select(u => u.Adapt<BusinessActivityResultTemplateDetailDTO>()), datas.Count);
    }


    public async Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> UpSertBusinessActivityResultTemplate(BusinessActivityResultTemplateArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var findBusinessActivityResultTemplate = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

            if (findBusinessActivityResultTemplate == null)
            {
                throw new Exception("CANNOT_FIND_BUSINESS_ACTIVITY_RESULT_TEMPLATE");
            }
            else if (findBusinessActivityResultTemplate.IsDefault)
            {
                throw new Exception("CANNOT_UPSERT_BUSINESS_ACTIVITY_TEMPLATE_DEFAULT");
            }
            else if (!string.IsNullOrEmpty(args.Name))
            {
                findBusinessActivityResultTemplate.Name = args.Name;

                await _auditService.SetAuditFields(findBusinessActivityResultTemplate, idUserCurrent, false);

                await connection.ExecuteAsync(BusinessActivityResultTemplateSqlQueries.QueryUpdate, findBusinessActivityResultTemplate, transaction: tran);
            }

            var details = (await connection.QueryAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetByBusinessActivityResultTemplateId, new { BusinessActivityResultTemplateId = findBusinessActivityResultTemplate.Id }, transaction: tran)).ToList();

            foreach (var item in args.BusinessActivityResultTemplateDetails)
            {
                if (item.Id == null || item.Id == Guid.Empty)
                {
                    if (item.Index == 0)
                    {
                        throw new Exception($"{item.IndexCode} - {item.Name} => INDEX IS REQUIRED");
                    }

                    var newItem = new BusinessActivityResultTemplateDetail();
                    newItem.Id = Guid.NewGuid();
                    newItem.BusinessActivityResultTemplateId = findBusinessActivityResultTemplate.Id;
                    newItem.Name = item.Name;
                    newItem.Index = item.Index;
                    newItem.IndexCode = item.IndexCode;
                    newItem.PartOf = item.PartOf;
                    newItem.IsBold = item.IsBold;
                    newItem.MaSo = item.MaSo;
                    newItem.IsInternalFormula = item.IsInternalFormula;
                    newItem.ExplanationDetailName = item.ExplanationDetailName;

                    await _auditService.SetAuditFields(newItem, idUserCurrent, true);

                    await connection.ExecuteAsync(BusinessActivityResultTemplateDetailSqlQueries.QueryInsert, newItem, transaction: tran);
                }
                else
                {
                    var findCurrentItem = details.FirstOrDefault(x => x.Id == item.Id);

                    if (findCurrentItem == null)
                    {
                        throw new Exception("CANNOT_FIND_EXPLANATION_TEMPLATE");
                    }

                    details = details.Where(x => x.Id != item.Id).ToList();

                    findCurrentItem.Name = item.Name;
                    findCurrentItem.Index = item.Index;
                    findCurrentItem.IndexCode = item.IndexCode;
                    findCurrentItem.PartOf = item.PartOf;
                    findCurrentItem.IsBold = item.IsBold;
                    findCurrentItem.MaSo = item.MaSo;
                    findCurrentItem.IsInternalFormula = item.IsInternalFormula;
                    findCurrentItem.ExplanationDetailName = item.ExplanationDetailName;
                    await _auditService.SetAuditFields(findCurrentItem, idUserCurrent, false);

                    await connection.ExecuteAsync(BusinessActivityResultTemplateDetailSqlQueries.QueryUpdate, findCurrentItem, transaction: tran);
                }
            }

            tran.Commit();
            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }


    public async Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> DeleteBusinessActivityResultTemplateDetailById(Guid id, Guid userId, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var findBusinessActivityResultTemplateDetails = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetById, new { Id = id }, transaction: tran));

            if (findBusinessActivityResultTemplateDetails == null)
            {
                throw new Exception("CANNOT_FIND_BUSINESS_ACTIVITY_RESULT_TEMPLATE_DETAIL");
            }

            var findBusinessActivityResultTemplate = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetById, new { Id = findBusinessActivityResultTemplateDetails.BusinessActivityResultTemplateId }, transaction: tran));

            if (findBusinessActivityResultTemplate == null)
            {
                throw new Exception("CANNOT_FIND_BUSINESS_ACTIVITY_RESULT_TEMPLATE");
            }
            else if (findBusinessActivityResultTemplate.IsDefault)
            {
                throw new Exception("CANNOT_DELETE_BUSINESS_ACTIVITY_RESULT_TEMPLATE_DETAIL_DEFAULT");
            }

            await connection.ExecuteAsync(BusinessActivityResultTemplateDetailSqlQueries.QueryDeleteById, new { Id = id }, transaction: tran);

            tran.Commit();

            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> SetDefaultBusinessActivityResultTemplate(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findBusinessActivityResultTemplate = await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findBusinessActivityResultTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_BUSINESS_ACTIVITY_RESULT_TEMPLATE");
            }
            findBusinessActivityResultTemplate.IsDefault = true;

            await _auditService.SetAuditFields(findBusinessActivityResultTemplate, idUserCurrent, false);

            await connection.ExecuteAsync(BusinessActivityResultTemplateSqlQueries.QueryUpdate, findBusinessActivityResultTemplate, transaction: tran);


            var findBusinessActivityResultTemplates = (await connection.QueryAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetAll, transaction: tran)).ToList();

            foreach (var item in findBusinessActivityResultTemplates.Where(e => e.Id != id && e.IsDefault))
            {
                item.IsDefault = false;
                await _auditService.SetAuditFields(item, idUserCurrent, false);
                await connection.ExecuteAsync(BusinessActivityResultTemplateSqlQueries.QueryUpdate, item, transaction: tran);
            }

            tran.Commit();
            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }


    public async Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> UpSertFormulaOpeningBalance(BusinessActivityResultTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var currentItem = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

            if (currentItem == null)
            {
                throw new Exception("BUSINESS_ACTIVITY_RESULT_DETAIL_NOT_FOUND");
            }

            currentItem.IsInternalFormula = args.IsInternalFormula;

            if (args.IsInternalFormula)
            {
                var newReportList = new List<ReportFormulaDTO>();

                foreach (var itemLoop in args.Details)
                {
                    var newReportFormulas = new ReportFormulaDTO();
                    newReportFormulas.Id = itemLoop.FormulaId;
                    newReportFormulas.Index = itemLoop.Index;
                    newReportFormulas.Operator = itemLoop.Operator;
                    newReportFormulas.FormulaId = itemLoop.FormulaId; // Id của BusinessActivityResultTemplateDetail
                    newReportFormulas.FormulaName = itemLoop.FormulaName!;

                    var findBusinessActivityResultTemplateDetail = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

                    if (findBusinessActivityResultTemplateDetail != null)
                    {
                        newReportFormulas.FormulaName = findBusinessActivityResultTemplateDetail.IndexCode!;
                    }
                    newReportList.Add(newReportFormulas);
                }

                currentItem.InternalFormulaOpeningBalances = JsonConvert.SerializeObject(newReportList);

                await _auditService.SetAuditFields(currentItem, idUserCurrent, false);

                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailSqlQueries.QueryUpdate, currentItem, transaction: tran);

                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryDeleteByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = args.Id }, transaction: tran);

                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryDeleteByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = args.Id }, transaction: tran);
            }
            else
            {
                var findItem = (await connection.QueryAsync<BusinessActivityResultTemplateDetailOpeningBalanceMapping>(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = args.Id }, transaction: tran)).ToList();

                if (findItem != null && findItem.Count > 0)
                {
                    await connection.ExecuteAsync(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryDeleteByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = args.Id }, transaction: tran);
                }

                foreach (var itemLoop in args.Details)
                {
                    var findReportFormula = (await connection.QueryFirstOrDefaultAsync<Formula>(FormulaSqlQueries.QueryGetFormulaById, new { Id = itemLoop.FormulaId }, transaction: tran));

                    if (findReportFormula == null)
                    {
                        throw new Exception("FORMULA_ID_NOT_EXIST");
                    }

                    var newItemReportFormula = new ReportFormula();
                    newItemReportFormula.Id = Guid.NewGuid();
                    newItemReportFormula.FormulaId = findReportFormula.Id;
                    newItemReportFormula.FormulaName = findReportFormula.Name;
                    newItemReportFormula.ReportType = 1;
                    newItemReportFormula.Index = itemLoop.Index;
                    newItemReportFormula.Operator = itemLoop.Operator;

                    if (!string.IsNullOrEmpty(itemLoop.FinanceGroupAccountNo))
                    {
                        newItemReportFormula.FinanceGroupAccountNo = itemLoop.FinanceGroupAccountNo;
                    }

                    if (!string.IsNullOrEmpty(itemLoop.ContraGroupAccountNo))
                    {
                        newItemReportFormula.ContraGroupAccountNo = itemLoop.ContraGroupAccountNo;
                    }

                    await _auditService.SetAuditFields(newItemReportFormula, idUserCurrent, true);
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryInsert, newItemReportFormula, transaction: tran);


                    var newMapping = new BusinessActivityResultTemplateDetailOpeningBalanceMapping();
                    newMapping.Id = Guid.NewGuid();
                    newMapping.BusinessActivityResultTemplateDetailId = currentItem.Id;
                    newMapping.ReportFormulaId = newItemReportFormula.Id;

                    await _auditService.SetAuditFields(newMapping, idUserCurrent, true);
                    await connection.ExecuteAsync(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryInsert, newMapping, transaction: tran);
                }
            }


            tran.Commit();
            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> UpSertFormulaClosingBalance(BusinessActivityResultTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var currentItem = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

            if (currentItem == null)
            {
                throw new Exception("BUSINESS_ACTIVITY_RESULT_DETAIL_NOT_FOUND");
            }

            currentItem.IsInternalFormula = args.IsInternalFormula;

            if (args.IsInternalFormula)
            {
                var newReportList = new List<ReportFormulaDTO>();

                foreach (var itemLoop in args.Details)
                {
                    var newReportFormulas = new ReportFormulaDTO();
                    newReportFormulas.Id = itemLoop.FormulaId;
                    newReportFormulas.Index = itemLoop.Index;
                    newReportFormulas.Operator = itemLoop.Operator;
                    newReportFormulas.FormulaId = itemLoop.FormulaId; // Id của BusinessActivityResultTemplateDetail
                    newReportFormulas.FormulaName = itemLoop.FormulaName!;

                    var findBusinessActivityResultTemplateDetail = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

                    if (findBusinessActivityResultTemplateDetail != null)
                    {
                        newReportFormulas.FormulaName = findBusinessActivityResultTemplateDetail.IndexCode!;
                    }
                    newReportList.Add(newReportFormulas);
                }

                currentItem.InternalFormulaClosingBalances = JsonConvert.SerializeObject(newReportList);

                await _auditService.SetAuditFields(currentItem, idUserCurrent, false);

                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailSqlQueries.QueryUpdate, currentItem, transaction: tran);

                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryDeleteByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = args.Id }, transaction: tran);

                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryDeleteByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = args.Id }, transaction: tran);
            }
            else
            {
                var findItem = (await connection.QueryAsync<BusinessActivityResultTemplateDetailClosingBalanceMapping>(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = args.Id }, transaction: tran)).ToList();

                if (findItem != null && findItem.Count > 0)
                {
                    await connection.ExecuteAsync(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryDeleteByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = args.Id }, transaction: tran);
                }

                foreach (var itemLoop in args.Details)
                {
                    var findReportFormula = (await connection.QueryFirstOrDefaultAsync<Formula>(FormulaSqlQueries.QueryGetFormulaById, new { Id = itemLoop.FormulaId }, transaction: tran));

                    if (findReportFormula == null)
                    {
                        throw new Exception("FORMULA_ID_NOT_EXIST");
                    }

                    var newItemReportFormula = new ReportFormula();
                    newItemReportFormula.Id = Guid.NewGuid();
                    newItemReportFormula.FormulaId = findReportFormula.Id;
                    newItemReportFormula.FormulaName = findReportFormula.Name;
                    newItemReportFormula.ReportType = 1;
                    newItemReportFormula.Index = itemLoop.Index;
                    newItemReportFormula.Operator = itemLoop.Operator;

                    if (!string.IsNullOrEmpty(itemLoop.FinanceGroupAccountNo))
                    {
                        newItemReportFormula.FinanceGroupAccountNo = itemLoop.FinanceGroupAccountNo;
                    }

                    if (!string.IsNullOrEmpty(itemLoop.ContraGroupAccountNo))
                    {
                        newItemReportFormula.ContraGroupAccountNo = itemLoop.ContraGroupAccountNo;
                    }

                    await _auditService.SetAuditFields(newItemReportFormula, idUserCurrent, true);
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryInsert, newItemReportFormula, transaction: tran);


                    var newMapping = new BusinessActivityResultTemplateDetailClosingBalanceMapping();
                    newMapping.Id = Guid.NewGuid();
                    newMapping.BusinessActivityResultTemplateDetailId = currentItem.Id;
                    newMapping.ReportFormulaId = newItemReportFormula.Id;

                    await _auditService.SetAuditFields(newMapping, idUserCurrent, true);
                    await connection.ExecuteAsync(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryInsert, newMapping, transaction: tran);
                }
            }


            tran.Commit();
            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessActivityResultTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> GetFormulaOpeningBalanceByBusinessActivityResultTemplateDetailId(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var findItem = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetById, new { Id = id }));

        if (findItem == null)
        {
            throw new Exception("BUSINESS_ACTIVITY_RESULT_DETAIL_NOT_FOUND");
        }

        if (findItem.IsInternalFormula)
        {
            if (!string.IsNullOrEmpty(findItem.InternalFormulaOpeningBalances) && findItem.IsInternalFormula == true)
            {
                var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(findItem.InternalFormulaOpeningBalances);

                findItem.BusinessActivityResultTemplateDetailOpeningBalanceMappings = parseData
                        .OrderBy(x => x.Index)
                        .Select(y => new BusinessActivityResultTemplateDetailOpeningBalanceMapping()
                        {
                            Id = y.Id ?? y.FormulaId,
                            ReportFormulaId = y.Id ?? y.FormulaId,
                            ReportFormula = new ReportFormula()
                            {
                                Id = y.Id ?? Guid.NewGuid(),
                                Index = y.Index,
                                Operator = y.Operator,
                                FormulaName = y.FormulaName,
                                FormulaId = y.FormulaId
                            }
                        })
                        .ToList();
            }
        }
        else
        {
            var findItemDetailOP = (await connection.QueryAsync<BusinessActivityResultTemplateDetailOpeningBalanceMapping>(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = id })).ToList();

            if (findItemDetailOP.Count > 0)
            {
                foreach (var item in findItemDetailOP)
                {
                    var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = item.ReportFormulaId }));
                    item.ReportFormula = formula;
                }
            }

            findItem.BusinessActivityResultTemplateDetailOpeningBalanceMappings = findItemDetailOP;
        }


        return new Pagination().HandleGetByIdRespond(findItem.Adapt<BusinessActivityResultTemplateDetailDTO>());
    }

    public async Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> GetFormulaClosingBalanceByBusinessActivityResultTemplateDetailId(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var findItem = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetById, new { Id = id }));

        if (findItem == null)
        {
            throw new Exception("BUSINESS_ACTIVITY_RESULT_DETAIL_NOT_FOUND");
        }

        if (findItem.IsInternalFormula)
        {
            if (!string.IsNullOrEmpty(findItem.InternalFormulaClosingBalances) && findItem.IsInternalFormula == true)
            {
                var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(findItem.InternalFormulaClosingBalances);

                findItem.BusinessActivityResultTemplateDetailClosingBalanceMappings = parseData
                        .OrderBy(x => x.Index)
                        .Select(y => new BusinessActivityResultTemplateDetailClosingBalanceMapping()
                        {
                            Id = y.Id ?? y.FormulaId,
                            ReportFormulaId = y.Id ?? y.FormulaId,
                            ReportFormula = new ReportFormula()
                            {
                                Id = y.Id ?? Guid.NewGuid(),
                                Index = y.Index,
                                Operator = y.Operator,
                                FormulaName = y.FormulaName,
                                FormulaId = y.FormulaId
                            }
                        })
                        .ToList();
            }
        }
        else
        {
            var findItemDetailClo = (await connection.QueryAsync<BusinessActivityResultTemplateDetailClosingBalanceMapping>(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = id })).ToList();

            if (findItemDetailClo.Count > 0)
            {
                foreach (var item in findItemDetailClo)
                {
                    var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = item.ReportFormulaId }));
                    item.ReportFormula = formula;
                }
            }

            findItem.BusinessActivityResultTemplateDetailClosingBalanceMappings = findItemDetailClo;
        }


        return new Pagination().HandleGetByIdRespond(findItem.Adapt<BusinessActivityResultTemplateDetailDTO>());
    }


    public async Task<TemplateApi<BusinessActivityResultTemplateDTO>> CloneBusinessActivityResultTemplate(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findBusinessActivityResultTemplate = await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findBusinessActivityResultTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_BUSINESS_ACITIVTY_RESULT_TEMPLATE");
            }

            BusinessActivityResultTemplate newBusinessActivityResultTemplate = new BusinessActivityResultTemplate();
            newBusinessActivityResultTemplate.Id = Guid.NewGuid();
            newBusinessActivityResultTemplate.Name = string.Format("Clone_{0}", findBusinessActivityResultTemplate.Name);
            newBusinessActivityResultTemplate.IsDefault = false;
            await _auditService.SetAuditFields(newBusinessActivityResultTemplate, idUserCurrent, true);


            var addArrayItem = new List<BusinessActivityResultTemplateDetail>();
            var addArrayItemReportFormula = new List<ReportFormula>();
            var addArrayItemBusinessActivityResultTemplateDetailOpeningBalanceMapping = new List<BusinessActivityResultTemplateDetailOpeningBalanceMapping>();
            var addArrayItemBusinessActivityResultTemplateDetailClosingBalanceMapping = new List<BusinessActivityResultTemplateDetailClosingBalanceMapping>();

            var findBusinessActivityResultTemplateDetail = await connection.QueryAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetByBusinessActivityResultTemplateId, new { BusinessActivityResultTemplateId = findBusinessActivityResultTemplate.Id }, transaction: tran);
            if (findBusinessActivityResultTemplateDetail.Any())
            {
                foreach (var item in findBusinessActivityResultTemplateDetail)
                {
                    Guid businessActivityResultTemplateDetailId = item.Id;
                    var newItem = item;
                    newItem.Id = Guid.NewGuid();
                    newItem.BusinessActivityResultTemplateId = newBusinessActivityResultTemplate.Id;

                    await _auditService.SetAuditFields(newItem, idUserCurrent, true);



                    var businessActivityResultTemplateDetailOpeningBalance = (await connection.QueryAsync<BusinessActivityResultTemplateDetailOpeningBalanceMapping>(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = businessActivityResultTemplateDetailId }, transaction: tran)).ToList();
                    var businessActivityResultTemplateDetailClosingBalance = (await connection.QueryAsync<BusinessActivityResultTemplateDetailClosingBalanceMapping>(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = businessActivityResultTemplateDetailId }, transaction: tran)).ToList();


                    if (businessActivityResultTemplateDetailOpeningBalance != null &&
                        businessActivityResultTemplateDetailOpeningBalance.Any(x => x.ReportFormulaId != Guid.Empty))
                    {
                        newItem.BusinessActivityResultTemplateDetailOpeningBalanceMappings = businessActivityResultTemplateDetailOpeningBalance;

                        foreach (var itemCurrentYear in businessActivityResultTemplateDetailOpeningBalance)
                        {
                            var reportFormula = await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemCurrentYear.ReportFormulaId }, transaction: tran);
                            reportFormula.Id = Guid.NewGuid();

                            await _auditService.SetAuditFields(reportFormula, idUserCurrent, true);
                            addArrayItemReportFormula.Add(reportFormula);

                            var addItem = new BusinessActivityResultTemplateDetailOpeningBalanceMapping
                            {
                                Id = Guid.NewGuid(),
                                ReportFormulaId = reportFormula.Id,
                                BusinessActivityResultTemplateDetailId = newItem.Id
                            };

                            await _auditService.SetAuditFields(addItem, idUserCurrent, true);
                            addArrayItemBusinessActivityResultTemplateDetailOpeningBalanceMapping.Add(addItem);
                        }
                    }

                    if (businessActivityResultTemplateDetailClosingBalance != null &&
                        businessActivityResultTemplateDetailClosingBalance.Any(x => x.ReportFormulaId != Guid.Empty))
                    {
                        newItem.BusinessActivityResultTemplateDetailClosingBalanceMappings = businessActivityResultTemplateDetailClosingBalance;

                        foreach (var itemCurrentYear in businessActivityResultTemplateDetailClosingBalance)
                        {
                            var reportFormula = await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemCurrentYear.ReportFormulaId }, transaction: tran);
                            reportFormula.Id = Guid.NewGuid();

                            await _auditService.SetAuditFields(reportFormula, idUserCurrent, true);
                            addArrayItemReportFormula.Add(reportFormula);

                            var addItem = new BusinessActivityResultTemplateDetailClosingBalanceMapping
                            {
                                Id = Guid.NewGuid(),
                                ReportFormulaId = reportFormula.Id,
                                BusinessActivityResultTemplateDetailId = newItem.Id
                            };

                            await _auditService.SetAuditFields(addItem, idUserCurrent, true);
                            addArrayItemBusinessActivityResultTemplateDetailClosingBalanceMapping.Add(addItem);
                        }
                    }

                    addArrayItem.Add(newItem);
                }
            }


            foreach (var item in addArrayItem)
            {
                if (!string.IsNullOrEmpty(item.InternalFormulaOpeningBalances))
                {
                    var newFormulaDTO = JsonConvert.DeserializeObject<List<ReportFormulaDTOV2>>(item.InternalFormulaOpeningBalances);
                    newFormulaDTO.OrderBy(x => x.Index);

                    foreach (var formula in newFormulaDTO)
                    {
                        var findDetail = addArrayItem.FirstOrDefault(x => x.Index == formula.Index);
                        if (findDetail != null)
                        {
                            formula.Id = findDetail.Id;
                            formula.FormulaId = findDetail.Id;
                            formula.FormulaName = findDetail.Name;
                        }
                    }

                    item.InternalFormulaOpeningBalances = JsonConvert.SerializeObject(newFormulaDTO);
                }

                if (!string.IsNullOrEmpty(item.InternalFormulaClosingBalances))
                {
                    var newFormulaDTO = JsonConvert.DeserializeObject<List<ReportFormulaDTOV2>>(item.InternalFormulaClosingBalances);
                    newFormulaDTO.OrderBy(x => x.Index);

                    foreach (var formula in newFormulaDTO)
                    {
                        var findDetail = addArrayItem.FirstOrDefault(x => x.Index == formula.Index);
                        if (findDetail != null)
                        {
                            formula.Id = findDetail.Id;
                            formula.FormulaId = findDetail.Id;
                            formula.FormulaName = findDetail.Name;
                        }
                    }

                    item.InternalFormulaClosingBalances = JsonConvert.SerializeObject(newFormulaDTO);
                }
            }

            await connection.ExecuteAsync(BusinessActivityResultTemplateSqlQueries.QueryInsert, newBusinessActivityResultTemplate, tran);


            foreach (var item in addArrayItem)
                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailSqlQueries.QueryInsert, item, transaction: tran);

            foreach (var item in addArrayItemReportFormula)
                await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryInsert, item, transaction: tran);

            foreach (var item in addArrayItemBusinessActivityResultTemplateDetailOpeningBalanceMapping)
                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryInsert, item, transaction: tran);

            foreach (var item in addArrayItemBusinessActivityResultTemplateDetailClosingBalanceMapping)
                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryInsert, item, transaction: tran);


            tran.Commit();
            return new TemplateApi<BusinessActivityResultTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessActivityResultTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<BusinessActivityResultTemplateDTO>> DeleteBusinessActivityResultTemplate(Guid id, Guid userId, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findBusinessActivityResultTemplate = await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findBusinessActivityResultTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_BUSINESS_ACTIVITY_RESULT_TEMPLATE");
            }
            else if (findBusinessActivityResultTemplate.IsDefault == true)
            {
                throw new Exception($"CANNOT_DELETE_BUSINESS_ACTIVITY_RESULT_TEMPLATE_DEFAULT");
            }

            var findBusinessActivityResult = (await connection.QueryAsync<BusinessActivityResult>(BusinessActivityResultSqlQueries.QueryGetAll, transaction: tran)).ToList();
            if (findBusinessActivityResult.Any(e => e.BusinessActivityResultTemplateId == id))
            {
                throw new Exception("CANNOT_DELETE_BUSINESS_ACTIVITY_RESULT_TEMPLATE_USED");
            }

            var findBusinessActivityResultTemplateDetails = (await connection.QueryAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetByBusinessActivityResultTemplateId, new { BusinessActivityResultTemplateId = id }, transaction: tran)).ToList();

            foreach (var item in findBusinessActivityResultTemplateDetails)
            {
                var findOpenMapping = (await connection.QueryAsync<BusinessActivityResultTemplateDetailOpeningBalanceMapping>(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = item.Id }, transaction: tran)).ToList();
                var findClosingMapping = (await connection.QueryAsync<BusinessActivityResultTemplateDetailClosingBalanceMapping>(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryGetByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = item.Id }, transaction: tran)).ToList();

                foreach (var currentYear in findOpenMapping)
                {
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryDeleteById, new { Id = currentYear.ReportFormulaId }, transaction: tran);
                }

                foreach (var previousYear in findClosingMapping)
                {
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryDeleteById, new { Id = previousYear.ReportFormulaId }, transaction: tran);
                }

                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryDeleteByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = item.Id }, transaction: tran);
                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryDeleteByBusinessActivityResultTemplateDetailId, new { BusinessActivityResultTemplateDetailId = item.Id }, transaction: tran);
                await connection.ExecuteAsync(BusinessActivityResultTemplateDetailSqlQueries.QueryDeleteById, new { Id = item.Id }, transaction: tran);
            }

            await connection.ExecuteAsync(BusinessActivityResultTemplateSqlQueries.QueryDeleteById, new { Id = id }, transaction: tran);

            tran.Commit();
            return new TemplateApi<BusinessActivityResultTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessActivityResultTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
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

    public Task<TemplateApi<BusinessActivityResultTemplateDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<BusinessActivityResultTemplateDTO>> InsertAsync(BusinessActivityResultTemplateDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }


    public Task<TemplateApi<BusinessActivityResultTemplateDTO>> UpdateAsync(BusinessActivityResultTemplateDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<BusinessActivityResultTemplateDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }





}

