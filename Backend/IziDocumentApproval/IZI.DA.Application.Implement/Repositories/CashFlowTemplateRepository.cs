using Dapper;
using IZI.DA.Application.Dto.Args.CashFlow;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.CashFlow;
using IZI.DA.Application.Dto.DTOs.Formula;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Queries.Queries.CashFlow;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Data;
using System.Threading.Channels;

namespace IZI.DA.Application.Implement.Repositories;

public class CashFlowTemplateRepository : ICashFlowTemplateRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;


    #endregion

    #region ===[ Constructor ]=================================================================

    public CashFlowTemplateRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _channel = channel;
        _referenceService = referenceService;
        _auditService = auditService;
    }

    #endregion


    #region ===[ CashFlowRepository Methods ]==========================================

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<CashFlowTemplateDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<CashFlowTemplateDTO>()), datas.Count);
    }

    public Task<TemplateApi<CashFlowTemplateDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<CashFlowTemplateDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            List<CashFlowTemplateDetail> details = (await connection.QueryAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetByCashFlowTemplateId, new { CashFlowTemplateId = data.Id })).ToList();

            data.CashFlowTemplateDetails = details;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<CashFlowTemplateDTO>());
    }

    public async Task<TemplateApi<CashFlowTemplateDetailDTO>> GetListCashFlowTemplateDetailByCashFlowTemplateId(Guid cashFlowTemplateId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetByCashFlowTemplateId, new { CashFlowTemplateId = cashFlowTemplateId })).ToList();

        foreach (var item in datas)
        {
            if (item.IsInternalFormula)
            {
                if (!string.IsNullOrEmpty(item.InternalFormulaCurrentYearBalances))
                {
                    List<CashFlowTemplateDetailCurrentYearBalanceMappingDTO> currentYearBalanceMappingDTOs = new List<CashFlowTemplateDetailCurrentYearBalanceMappingDTO>();

                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(item.InternalFormulaCurrentYearBalances);

                    foreach (var itemParseData in parseData!.OrderBy(x => x.Index).ToList())
                    {
                        var cashFlowTemplateDetail = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = itemParseData.Id }));

                        if (cashFlowTemplateDetail == null) continue;

                        CashFlowTemplateDetailCurrentYearBalanceMappingDTO currentYearBalanceMappingDTO = new CashFlowTemplateDetailCurrentYearBalanceMappingDTO()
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

                        currentYearBalanceMappingDTOs.Add(currentYearBalanceMappingDTO);
                    }

                    item.CashFlowTemplateDetailCurrentYearBalanceMappings = currentYearBalanceMappingDTOs.Select(u => u.Adapt<CashFlowTemplateDetailCurrentYearBalanceMapping>()).ToList();
                }

                if (!string.IsNullOrEmpty(item.InternalFormulaPreviousYearBalances))
                {
                    List<CashFlowTemplateDetailPreviousYearBalanceMappingDTO> previousYearBalanceMappingDTOs = new List<CashFlowTemplateDetailPreviousYearBalanceMappingDTO>();

                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(item.InternalFormulaPreviousYearBalances);

                    foreach (var itemParseData in parseData!.OrderBy(x => x.Index).ToList())
                    {
                        var cashFlowTemplateDetail = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = itemParseData.Id }));

                        if (cashFlowTemplateDetail == null)
                        {
                            throw new Exception("CANNOT_FIND_ITEM_PARSE_DATA");
                        }

                        CashFlowTemplateDetailPreviousYearBalanceMappingDTO previousYearBalanceMappingDTO = new CashFlowTemplateDetailPreviousYearBalanceMappingDTO()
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

                        previousYearBalanceMappingDTOs.Add(previousYearBalanceMappingDTO);
                    }

                    item.CashFlowTemplateDetailPreviousYearBalanceMappings = previousYearBalanceMappingDTOs.Select(u => u.Adapt<CashFlowTemplateDetailPreviousYearBalanceMapping>()).ToList();
                }
            }
            else
            {
                var findItemDetailCurrent = (await connection.QueryAsync<CashFlowTemplateDetailCurrentYearBalanceMapping>(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = item.Id })).ToList();

                if (findItemDetailCurrent.Count > 0)
                {
                    foreach (var itemOP in findItemDetailCurrent)
                    {
                        var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemOP.ReportFormulaId }));
                        itemOP.ReportFormula = formula;
                    }
                }

                var findItemDetailPrev = (await connection.QueryAsync<CashFlowTemplateDetailPreviousYearBalanceMapping>(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = item.Id })).ToList();

                if (findItemDetailPrev.Count > 0)
                {
                    foreach (var itemClo in findItemDetailPrev)
                    {
                        var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemClo.ReportFormulaId }));
                        itemClo.ReportFormula = formula;
                    }
                }

                item.CashFlowTemplateDetailCurrentYearBalanceMappings = findItemDetailCurrent;
                item.CashFlowTemplateDetailPreviousYearBalanceMappings = findItemDetailPrev;
            }
        }


        return new Pagination().HandleGetAllRespond(0, 0, datas.Select(u => u.Adapt<CashFlowTemplateDetailDTO>()), datas.Count);
    }

    public Task<TemplateApi<CashFlowTemplateDTO>> InsertAsync(CashFlowTemplateDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CashFlowTemplateDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CashFlowTemplateDTO>> UpdateAsync(CashFlowTemplateDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<CashFlowTemplateDetailDTO>> UpSertCashFlowTemplate(CashFlowTemplateArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var findCashFlowTemplate = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

            if (findCashFlowTemplate == null)
            {
                throw new Exception("CANNOT_FIND_BUSINESS_FLOW_TEMPLATE");
            }
            else if (findCashFlowTemplate.IsDefault)
            {
                throw new Exception("CANNOT_UPSERT_CASH_FLOW_TEMPLATE_DEFAULT");
            }
            else if (!string.IsNullOrEmpty(args.Name))
            {
                findCashFlowTemplate.Name = args.Name;

                await _auditService.SetAuditFields(findCashFlowTemplate, idUserCurrent, false);

                await connection.ExecuteAsync(CashFlowTemplateSqlQueries.QueryUpdate, findCashFlowTemplate, transaction: tran);
            }

            var details = (await connection.QueryAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetByCashFlowTemplateId, new { CashFlowTemplateId = findCashFlowTemplate.Id }, transaction: tran)).ToList();

            foreach (var item in args.CashFlowTemplateDetails)
            {
                if (item.Id == null || item.Id == Guid.Empty)
                {
                    if (item.Index == 0)
                    {
                        throw new Exception($"{item.IndexCode} - {item.Name} => INDEX IS REQUIRED");
                    }

                    var newItem = new CashFlowTemplateDetail();
                    newItem.Id = Guid.NewGuid();
                    newItem.CashFlowTemplateId = findCashFlowTemplate.Id;
                    newItem.Name = item.Name;
                    newItem.Index = item.Index;
                    newItem.IndexCode = item.IndexCode;
                    newItem.PartOf = item.PartOf;
                    newItem.IsBold = item.IsBold;
                    newItem.MaSo = item.MaSo;
                    newItem.IsInternalFormula = item.IsInternalFormula;
                    newItem.ExplanationDetailName = item.ExplanationDetailName;

                    await _auditService.SetAuditFields(newItem, idUserCurrent, true);

                    await connection.ExecuteAsync(CashFlowTemplateDetailSqlQueries.QueryInsert, newItem, transaction: tran);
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

                    await connection.ExecuteAsync(CashFlowTemplateDetailSqlQueries.QueryUpdate, findCurrentItem, transaction: tran);
                }
            }

            tran.Commit();
            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<CashFlowTemplateDetailDTO>> DeleteCashFlowTemplateDetailById(Guid id, Guid userId, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var findCashFlowTemplateDetails = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = id }, transaction: tran));

            if (findCashFlowTemplateDetails == null)
            {
                throw new Exception("CANNOT_FIND_CASH_FLOW_TEMPLATE_DETAIL");
            }

            var findCashFlowTemplate = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetById, new { Id = findCashFlowTemplateDetails.CashFlowTemplateId }, transaction: tran));

            if (findCashFlowTemplate == null)
            {
                throw new Exception("CANNOT_FIND_CASH_FLOW_TEMPLATE");
            }
            else if (findCashFlowTemplate.IsDefault)
            {
                throw new Exception("CANNOT_DELETE_CASH_FLOW_TEMPLATE_DETAIL_DEFAULT");
            }

            await connection.ExecuteAsync(CashFlowTemplateDetailSqlQueries.QueryDeleteById, new { Id = id }, transaction: tran);

            tran.Commit();

            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<CashFlowTemplateDetailDTO>> SetDefaultCashFlowTemplate(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findCashFlowTemplate = await connection.QueryFirstOrDefaultAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findCashFlowTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_CASH_FLOW_TEMPLATE");
            }
            findCashFlowTemplate.IsDefault = true;

            await _auditService.SetAuditFields(findCashFlowTemplate, idUserCurrent, false);

            await connection.ExecuteAsync(CashFlowTemplateSqlQueries.QueryUpdate, findCashFlowTemplate, transaction: tran);


            var findCashFlowTemplates = (await connection.QueryAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetAll, transaction: tran)).ToList();

            foreach (var item in findCashFlowTemplates.Where(e => e.Id != id && e.IsDefault))
            {
                item.IsDefault = false;
                await _auditService.SetAuditFields(item, idUserCurrent, false);
                await connection.ExecuteAsync(CashFlowTemplateSqlQueries.QueryUpdate, item, transaction: tran);
            }

            tran.Commit();
            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<CashFlowTemplateDetailDTO>> UpSertFormulaCurrentYear(CashFlowTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var currentItem = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

            if (currentItem == null)
            {
                throw new Exception("CASH_FLOW_DETAIL_NOT_FOUND");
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
                    newReportFormulas.FormulaId = itemLoop.FormulaId; // Id của CashFlowTemplateDetail
                    newReportFormulas.FormulaName = itemLoop.FormulaName!;

                    var findCashFlowTemplateDetail = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

                    if (findCashFlowTemplateDetail != null)
                    {
                        newReportFormulas.FormulaName = findCashFlowTemplateDetail.IndexCode!;
                    }
                    newReportList.Add(newReportFormulas);
                }

                currentItem.InternalFormulaCurrentYearBalances = JsonConvert.SerializeObject(newReportList);

                await _auditService.SetAuditFields(currentItem, idUserCurrent, false);

                await connection.ExecuteAsync(CashFlowTemplateDetailSqlQueries.QueryUpdate, currentItem, transaction: tran);

                await connection.ExecuteAsync(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryDeleteByCashFlowTemplateId, new { CashFlowTemplateDetailId = args.Id }, transaction: tran);

                await connection.ExecuteAsync(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryDeleteByCashFlowTemplateId, new { CashFlowTemplateDetailId = args.Id }, transaction: tran);
            }
            else
            {
                var findItem = (await connection.QueryAsync<CashFlowTemplateDetailCurrentYearBalanceMapping>(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = args.Id }, transaction: tran)).ToList();

                if (findItem != null && findItem.Count > 0)
                {
                    await connection.ExecuteAsync(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryDeleteByCashFlowTemplateId, new { CashFlowTemplateDetailId = args.Id }, transaction: tran);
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


                    var newMapping = new CashFlowTemplateDetailCurrentYearBalanceMapping();
                    newMapping.Id = Guid.NewGuid();
                    newMapping.CashFlowTemplateDetailId = currentItem.Id;
                    newMapping.ReportFormulaId = newItemReportFormula.Id;

                    await _auditService.SetAuditFields(newMapping, idUserCurrent, true);
                    await connection.ExecuteAsync(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryInsert, newMapping, transaction: tran);
                }
            }


            tran.Commit();
            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<CashFlowTemplateDetailDTO>> UpSertFormulaPreviousYear(CashFlowTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var currentItem = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

            if (currentItem == null)
            {
                throw new Exception("CASH_FLOW_DETAIL_NOT_FOUND");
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
                    newReportFormulas.FormulaId = itemLoop.FormulaId; // Id của CashFlowTemplateDetail
                    newReportFormulas.FormulaName = itemLoop.FormulaName!;

                    var findCashFlowTemplateDetail = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

                    if (findCashFlowTemplateDetail != null)
                    {
                        newReportFormulas.FormulaName = findCashFlowTemplateDetail.IndexCode!;
                    }
                    newReportList.Add(newReportFormulas);
                }

                currentItem.InternalFormulaPreviousYearBalances = JsonConvert.SerializeObject(newReportList);

                await _auditService.SetAuditFields(currentItem, idUserCurrent, false);

                await connection.ExecuteAsync(CashFlowTemplateDetailSqlQueries.QueryUpdate, currentItem, transaction: tran);

                await connection.ExecuteAsync(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryDeleteByCashFlowTemplateId, new { CashFlowTemplateDetailId = args.Id }, transaction: tran);

                await connection.ExecuteAsync(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryDeleteByCashFlowTemplateId, new { CashFlowTemplateDetailId = args.Id }, transaction: tran);
            }
            else
            {
                var findItem = (await connection.QueryAsync<CashFlowTemplateDetailPreviousYearBalanceMapping>(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = args.Id }, transaction: tran)).ToList();

                if (findItem != null && findItem.Count > 0)
                {
                    await connection.ExecuteAsync(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryDeleteByCashFlowTemplateId, new { CashFlowTemplateDetailId = args.Id }, transaction: tran);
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


                    var newMapping = new CashFlowTemplateDetailPreviousYearBalanceMapping();
                    newMapping.Id = Guid.NewGuid();
                    newMapping.CashFlowTemplateDetailId = currentItem.Id;
                    newMapping.ReportFormulaId = newItemReportFormula.Id;

                    await _auditService.SetAuditFields(newMapping, idUserCurrent, true);
                    await connection.ExecuteAsync(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryInsert, newMapping, transaction: tran);
                }
            }


            tran.Commit();
            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<CashFlowTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<CashFlowTemplateDetailDTO>> GetFormulaCurrentYearByCashFlowTemplateDetailId(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var findItem = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = id }));

        if (findItem == null)
        {
            throw new Exception("CASH_FLOW_DETAIL_NOT_FOUND");
        }

        if (findItem.IsInternalFormula)
        {
            if (!string.IsNullOrEmpty(findItem.InternalFormulaCurrentYearBalances) && findItem.IsInternalFormula == true)
            {
                var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(findItem.InternalFormulaCurrentYearBalances);

                findItem.CashFlowTemplateDetailCurrentYearBalanceMappings = parseData
                        .OrderBy(x => x.Index)
                        .Select(y => new CashFlowTemplateDetailCurrentYearBalanceMapping()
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
            var findItemDetailOP = (await connection.QueryAsync<CashFlowTemplateDetailCurrentYearBalanceMapping>(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = id })).ToList();

            if (findItemDetailOP.Count > 0)
            {
                foreach (var item in findItemDetailOP)
                {
                    var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = item.ReportFormulaId }));
                    item.ReportFormula = formula;
                }
            }

            findItem.CashFlowTemplateDetailCurrentYearBalanceMappings = findItemDetailOP;
        }


        return new Pagination().HandleGetByIdRespond(findItem.Adapt<CashFlowTemplateDetailDTO>());
    }

    public async Task<TemplateApi<CashFlowTemplateDetailDTO>> GetFormulaPreviousYearByCashFlowTemplateDetailId(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var findItem = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetById, new { Id = id }));

        if (findItem == null)
        {
            throw new Exception("CASH_FLOW_DETAIL_NOT_FOUND");
        }

        if (findItem.IsInternalFormula)
        {
            if (!string.IsNullOrEmpty(findItem.InternalFormulaPreviousYearBalances) && findItem.IsInternalFormula == true)
            {
                var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(findItem.InternalFormulaPreviousYearBalances);

                findItem.CashFlowTemplateDetailPreviousYearBalanceMappings = parseData
                        .OrderBy(x => x.Index)
                        .Select(y => new CashFlowTemplateDetailPreviousYearBalanceMapping()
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
            var findItemDetail = (await connection.QueryAsync<CashFlowTemplateDetailPreviousYearBalanceMapping>(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = id })).ToList();

            if (findItemDetail.Count > 0)
            {
                foreach (var item in findItemDetail)
                {
                    var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = item.ReportFormulaId }));
                    item.ReportFormula = formula;
                }
            }

            findItem.CashFlowTemplateDetailPreviousYearBalanceMappings = findItemDetail;
        }


        return new Pagination().HandleGetByIdRespond(findItem.Adapt<CashFlowTemplateDetailDTO>());
    }

    public async Task<TemplateApi<CashFlowTemplateDTO>> CloneCashFlowTemplate(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findCashFlowTemplate = await connection.QueryFirstOrDefaultAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findCashFlowTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_CASH_FLOW_TEMPLATE");
            }

            CashFlowTemplate newCashFlowTemplate = new CashFlowTemplate();
            newCashFlowTemplate.Id = Guid.NewGuid();
            newCashFlowTemplate.Name = string.Format("Clone_{0}", findCashFlowTemplate.Name);
            newCashFlowTemplate.IsDefault = false;
            await _auditService.SetAuditFields(newCashFlowTemplate, idUserCurrent, true);


            var addArrayItem = new List<CashFlowTemplateDetail>();
            var addArrayItemReportFormula = new List<ReportFormula>();
            var addArrayItemCashFlowTemplateDetailCurrentYearBalanceMapping = new List<CashFlowTemplateDetailCurrentYearBalanceMapping>();
            var addArrayItemCashFlowTemplateDetailPreviousYearBalanceMapping = new List<CashFlowTemplateDetailPreviousYearBalanceMapping>();

            var findCashFlowTemplateDetail = await connection.QueryAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetByCashFlowTemplateId, new { CashFlowTemplateId = findCashFlowTemplate.Id }, transaction: tran);
            if (findCashFlowTemplateDetail.Any())
            {
                foreach (var item in findCashFlowTemplateDetail)
                {
                    Guid cashFlowTemplateDetailId = item.Id;
                    var newItem = item;
                    newItem.Id = Guid.NewGuid();
                    newItem.CashFlowTemplateId = newCashFlowTemplate.Id;

                    await _auditService.SetAuditFields(newItem, idUserCurrent, true);



                    var cashFlowTemplateDetailCurrentYearBalance = (await connection.QueryAsync<CashFlowTemplateDetailCurrentYearBalanceMapping>(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = cashFlowTemplateDetailId }, transaction: tran)).ToList();
                    var cashFlowTemplateDetailPreviousYearBalance = (await connection.QueryAsync<CashFlowTemplateDetailPreviousYearBalanceMapping>(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = cashFlowTemplateDetailId }, transaction: tran)).ToList();


                    if (cashFlowTemplateDetailCurrentYearBalance != null &&
                        cashFlowTemplateDetailCurrentYearBalance.Any(x => x.ReportFormulaId != Guid.Empty))
                    {
                        newItem.CashFlowTemplateDetailCurrentYearBalanceMappings = cashFlowTemplateDetailCurrentYearBalance;

                        foreach (var itemCurrentYear in cashFlowTemplateDetailCurrentYearBalance)
                        {
                            var reportFormula = await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemCurrentYear.ReportFormulaId }, transaction: tran);
                            reportFormula.Id = Guid.NewGuid();

                            await _auditService.SetAuditFields(reportFormula, idUserCurrent, true);
                            addArrayItemReportFormula.Add(reportFormula);

                            var addItem = new CashFlowTemplateDetailCurrentYearBalanceMapping
                            {
                                Id = Guid.NewGuid(),
                                ReportFormulaId = reportFormula.Id,
                                CashFlowTemplateDetailId = newItem.Id
                            };

                            await _auditService.SetAuditFields(addItem, idUserCurrent, true);
                            addArrayItemCashFlowTemplateDetailCurrentYearBalanceMapping.Add(addItem);
                        }
                    }

                    if (cashFlowTemplateDetailPreviousYearBalance != null &&
                        cashFlowTemplateDetailPreviousYearBalance.Any(x => x.ReportFormulaId != Guid.Empty))
                    {
                        newItem.CashFlowTemplateDetailPreviousYearBalanceMappings = cashFlowTemplateDetailPreviousYearBalance;

                        foreach (var itemCurrentYear in cashFlowTemplateDetailPreviousYearBalance)
                        {
                            var reportFormula = await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemCurrentYear.ReportFormulaId }, transaction: tran);
                            reportFormula.Id = Guid.NewGuid();

                            await _auditService.SetAuditFields(reportFormula, idUserCurrent, true);
                            addArrayItemReportFormula.Add(reportFormula);

                            var addItem = new CashFlowTemplateDetailPreviousYearBalanceMapping
                            {
                                Id = Guid.NewGuid(),
                                ReportFormulaId = reportFormula.Id,
                                CashFlowTemplateDetailId = newItem.Id
                            };

                            await _auditService.SetAuditFields(addItem, idUserCurrent, true);
                            addArrayItemCashFlowTemplateDetailPreviousYearBalanceMapping.Add(addItem);
                        }
                    }

                    addArrayItem.Add(newItem);
                }
            }


            foreach (var item in addArrayItem)
            {
                if (!string.IsNullOrEmpty(item.InternalFormulaCurrentYearBalances))
                {
                    var newFormulaDTO = JsonConvert.DeserializeObject<List<ReportFormulaDTOV2>>(item.InternalFormulaCurrentYearBalances);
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

                    item.InternalFormulaCurrentYearBalances = JsonConvert.SerializeObject(newFormulaDTO);
                }

                if (!string.IsNullOrEmpty(item.InternalFormulaPreviousYearBalances))
                {
                    var newFormulaDTO = JsonConvert.DeserializeObject<List<ReportFormulaDTOV2>>(item.InternalFormulaPreviousYearBalances);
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

                    item.InternalFormulaPreviousYearBalances = JsonConvert.SerializeObject(newFormulaDTO);
                }
            }

            await connection.ExecuteAsync(CashFlowTemplateSqlQueries.QueryInsert, newCashFlowTemplate, tran);


            foreach (var item in addArrayItem)
                await connection.ExecuteAsync(CashFlowTemplateDetailSqlQueries.QueryInsert, item, transaction: tran);

            foreach (var item in addArrayItemReportFormula)
                await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryInsert, item, transaction: tran);

            foreach (var item in addArrayItemCashFlowTemplateDetailCurrentYearBalanceMapping)
                await connection.ExecuteAsync(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryInsert, item, transaction: tran);

            foreach (var item in addArrayItemCashFlowTemplateDetailPreviousYearBalanceMapping)
                await connection.ExecuteAsync(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryInsert, item, transaction: tran);


            tran.Commit();
            return new TemplateApi<CashFlowTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<CashFlowTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<CashFlowTemplateDTO>> DeleteCashFlowTemplate(Guid id, Guid userId, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findCashFlowTemplate = await connection.QueryFirstOrDefaultAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findCashFlowTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_CASH_FLOW_TEMPLATE");
            }
            else if (findCashFlowTemplate.IsDefault == true)
            {
                throw new Exception($"CANNOT_DELETE_CASH_FLOW_TEMPLATE_DEFAULT");
            }

            var findCashFlow = (await connection.QueryAsync<CashFlow>(CashFlowSqlQueries.QueryGetAll, transaction: tran)).ToList();
            if (findCashFlow.Any(e => e.CashFlowTemplateId == id))
            {
                throw new Exception("CANNOT_DELETE_CASH_FLOW_TEMPLATE_USED");
            }

            var findCashFlowTemplateDetails = (await connection.QueryAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetByCashFlowTemplateId, new { CashFlowTemplateId = id }, transaction: tran)).ToList();

            foreach (var item in findCashFlowTemplateDetails)
            {
                var findCurrentYearMapping = (await connection.QueryAsync<CashFlowTemplateDetailCurrentYearBalanceMapping>(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = item.Id }, transaction: tran)).ToList();
                var findPreviousYearMapping = (await connection.QueryAsync<CashFlowTemplateDetailPreviousYearBalanceMapping>(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryGetByCashFlowTemplateDetailId, new { CashFlowTemplateDetailId = item.Id }, transaction: tran)).ToList();

                foreach (var currentYear in findCurrentYearMapping)
                {
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryDeleteById, new { Id = currentYear.ReportFormulaId }, transaction: tran);
                }

                foreach (var previousYear in findPreviousYearMapping)
                {
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryDeleteById, new { Id = previousYear.ReportFormulaId }, transaction: tran);
                }

                await connection.ExecuteAsync(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryDeleteByCashFlowTemplateId, new { CashFlowTemplateDetailId = item.Id }, transaction: tran);
                await connection.ExecuteAsync(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryDeleteByCashFlowTemplateId, new { CashFlowTemplateDetailId = item.Id }, transaction: tran);
                await connection.ExecuteAsync(CashFlowTemplateDetailSqlQueries.QueryDeleteById, new { Id = item.Id }, transaction: tran);
            }

            await connection.ExecuteAsync(CashFlowTemplateSqlQueries.QueryDeleteById, new { Id = id }, transaction: tran);

            tran.Commit();
            return new TemplateApi<CashFlowTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<CashFlowTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    #endregion
}

