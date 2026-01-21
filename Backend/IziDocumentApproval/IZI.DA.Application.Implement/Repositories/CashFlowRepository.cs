using Dapper;
using IZI.DA.Application.Dto.Args.CashFlow.Generate;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.CashFlow;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Dto.DTOs.Formula;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Queries.Queries.CashFlow;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Constans;
using IZI.DA.Domain.Kernel.Utils;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Data;
using System.Globalization;
using System.Threading.Channels;

namespace IZI.DA.Application.Implement.Repositories;

public class CashFlowRepository : ICashFlowRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;
    private readonly IExplanationTemplateMappingRepository _explanationTemplateMappingRepository;
    private readonly ICalcServices _calcServices;

    #endregion

    #region ===[ Constructor ]=================================================================

    public CashFlowRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService, IExplanationTemplateMappingRepository explanationTemplateMappingRepository, ICalcServices calcServices)
    {
        _configuration = configuration;
        _channel = channel;
        _referenceService = referenceService;
        _auditService = auditService;
        _explanationTemplateMappingRepository = explanationTemplateMappingRepository;
        _calcServices = calcServices;
    }

    #endregion

    #region ===[ CashFlowRepository Methods ]==========================================

    public async Task<TemplateApi<CashFlowDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<CashFlow>(CashFlowSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<CashFlowDTO>()), datas.Count);
    }

    public async Task<TemplateApi<CashFlowDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<CashFlow>(CashFlowSqlQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            List<CashFlowDetail> details = (await connection.QueryAsync<CashFlowDetail>(CashFlowDetailsSqlQueries.QueryGetByCashFlowId, new { CashFlowId = data.Id })).ToList();

            data.CashFlowDetails = details;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<CashFlowDTO>());
    }

    public async Task<TemplateApi<CashFlowDTO>> InsertAsync(CashFlowDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await _auditService.SetAuditFields(model, idUserCurrent, true);

            (DateTime curStart, DateTime curEnd) = GetCurrentRange(model.Filter!);

            List<CashFlowDetail> cashFlowDetails = await CalculateCashFlowAsync(connection, tran, curStart, curEnd, model.CashFlowTemplateId!.Value, model.CompanyId);

            if (model.Id == Guid.Empty)
            {
                model.Id = Guid.NewGuid();
                model.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "CashFlow", "CF");
                model.IsDeleted = false;
                model.Status = "Manual";
                await connection.ExecuteAsync(CashFlowSqlQueries.QueryInsert, model, tran);
                await _explanationTemplateMappingRepository.CloneExplanationTemplateMapping(model.Id, idUserCurrent, fullName);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng CashFlow",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "CashFlow",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }
            else
            {
                var check = await connection.QueryFirstOrDefaultAsync<CashFlow>(CashFlowSqlQueries.QueryGetById, new { Id = model.Id }, tran);

                if (check == null)
                {
                    tran.Rollback();
                    return new TemplateApi<CashFlowDTO>(null, null, "Dữ liệu không tồn tại !", false, 0, 0, 0, 0);
                }

                await _auditService.SetAuditFields(model, idUserCurrent, false);
                await connection.ExecuteAsync(CashFlowSqlQueries.QueryUpdate, model, tran);
                await connection.ExecuteAsync(CashFlowDetailsSqlQueries.QueryDeleteByCashFlowId, new { CashFlowId = model.Id }, tran);
                await _explanationTemplateMappingRepository.CloneExplanationTemplateMapping(model.Id, idUserCurrent, fullName);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã chỉnh sửa bảng CashFlow",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Chỉnh sửa CSDL",
                    Operation = "Update",
                    Table = "CashFlow",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            int index = 1;

            foreach (var detail in cashFlowDetails)
            {
                detail.Id = Guid.NewGuid();
                detail.CashFlowId = model.Id;
                detail.CashFlowTemplateDetailId = model.CashFlowTemplateId!.Value;
                detail.Index = index;
                await _auditService.SetAuditFields(detail, idUserCurrent, true);
                await connection.ExecuteAsync(CashFlowDetailsSqlQueries.QueryInsert, detail, tran);

                index++;
            }

            tran.Commit();

            return new TemplateApi<CashFlowDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<CashFlowDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (Guid id in ids)
            {
                var existingRecord = await connection.QueryFirstOrDefaultAsync<CashFlow>(CashFlowSqlQueries.QueryGetById, new { Id = id }, transaction: tran);

                if (existingRecord == null)
                {
                    throw new Exception($"Không tồn tại bảng cân lưu chuyển tiền tệ!");
                }
                else if (existingRecord.Status == "Auto")
                {
                    throw new Exception($"Bảng lưu chuyển tiền tệ được tạo tự động, không thể xóa!");
                }

                await connection.ExecuteAsync(CashFlowSqlQueries.QueryDeleteById, new { Id = id }, tran);
                await connection.ExecuteAsync(CashFlowDetailsSqlQueries.QueryDeleteByCashFlowId, new { CashFlowId = id }, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa bảng CashFlow (Id={id})",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa dữ liệu",
                    Operation = "Delete",
                    Table = "CashFlow",
                    IsSuccess = true,
                    WithId = id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            tran.Commit();
            return new TemplateApi<CashFlowDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<CashFlowDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public Task<TemplateApi<CashFlowDTO>> UpdateAsync(CashFlowDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CashFlowDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<ArrayResultDTO>> GenerateCashFlow(GenerateCashFlowArgs args, Guid idUserCurrent, string nameUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            List<CashFlowDetail> listAccountingBalanceSheetDetail = await CalculateCashFlowAsync(connection, tran, args.StartDate!.Value, args.EndDate!.Value, args.CashFlowTemplateId, args.CompanyId);

            ArrayResultDTO arrayResultDTO = new ArrayResultDTO()
            {
                Count = listAccountingBalanceSheetDetail.Count,
                Data = listAccountingBalanceSheetDetail
            };

            tran.Commit();
            return new TemplateApi<ArrayResultDTO>(arrayResultDTO, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<ArrayResultDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<Dictionary<string, dynamic>> GetCashFlowData(DateTime fromDate, DateTime toDate, Guid idUserCurrent, Guid? departmentId = null)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var cashFlowTemplates = await connection.QueryAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetAll, transaction: tran);

            var cashFlowTemplate = cashFlowTemplates.Where(e => e.IsDefault).FirstOrDefault();

            if (cashFlowTemplate == null)
            {
                throw new Exception("Không tìm thấy mẫu bảng lưu chuyển tiền tệ.");
            }

            List<CashFlowDetail> cashFlowDetails = await CalculateCashFlowAsync(connection, tran, fromDate, toDate, cashFlowTemplate.Id, null);

            var user = await connection.QueryFirstOrDefaultAsync<User>(
                UserSqlQueries.UserById,
                new { Id = idUserCurrent },
                transaction: tran
            );

            var unit = await connection.QueryFirstOrDefaultAsync<Unit>(
                UnitSqlQueries.GetByIdUnit,
                new { Id = user.UnitId },
                transaction: tran
            );

            if (cashFlowDetails == null || !cashFlowDetails.Any())
            {
                throw new Exception("Không tìm thấy chi tiết bảng cân đối kế toán.");
            }

            var lcttData = new List<Dictionary<string, object>>();

            foreach (var detail in cashFlowDetails)
            {
                string name = string.Empty;

                if (!string.IsNullOrEmpty(detail.IndexName) && !string.IsNullOrEmpty(detail.Name))
                {
                    name = $"{detail.IndexName}. {detail.Name}";
                }
                else if (!string.IsNullOrEmpty(detail.Name))
                {
                    name = detail.Name;
                }


                decimal currentYearBalance = 0m;
                string currentYearBalanceStr = string.Empty;
                decimal previousYearBalance = 0m;
                string previousYearBalanceStr = string.Empty;

                if (detail.CurrentYearBalance.HasValue)
                {
                    currentYearBalance = detail.CurrentYearBalance.Value;

                    if (currentYearBalance < 0)
                    {
                        currentYearBalance = currentYearBalance * -1;

                        currentYearBalanceStr = $"({currentYearBalance.ToString("N0", new CultureInfo("vi-VN"))})";
                    }
                    else
                    {
                        currentYearBalanceStr = currentYearBalance.ToString("N0", new CultureInfo("vi-VN"));
                    }
                }

                if (detail.PreviousYearBalance.HasValue)
                {
                    previousYearBalance = detail.PreviousYearBalance.Value;

                    if (previousYearBalance < 0)
                    {
                        previousYearBalance = previousYearBalance * -1;

                        previousYearBalanceStr = $"({previousYearBalance.ToString("N0", new CultureInfo("vi-VN"))})";
                    }
                    else
                    {
                        previousYearBalanceStr = previousYearBalance.ToString("N0", new CultureInfo("vi-VN"));
                    }
                }


                lcttData.Add(new Dictionary<string, object>
                {
                    { "LCTT_Name",  name },
                    { "LCTT_MaSo", detail.MaSo! },
                    { "LCTT_ThuyetMinh", detail.ExplanationDetailName! },
                    { "LCTT_SoCuoiNam", currentYearBalanceStr },
                    { "LCTT_SoDauNam", previousYearBalanceStr }
                });
            }


            var exportData = new Dictionary<string, dynamic>
            {
                { "CompanyName", unit?.UnitName ?? string.Empty },
                { "CompanyAddress", string.Empty },
                { "Table_LCTT", lcttData },
                { "Day", DateTime.Now.Day },
                { "Month", DateTime.Now.Month },
                { "Year", DateTime.Now.Year },
                { "Type", "Năm " + fromDate.Year }
            };

            return exportData;
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }



    public async Task<byte[]> ExportCashFlow(Guid id, string TEMPLATE_PATH)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var cashFlow = await connection.QueryFirstOrDefaultAsync<CashFlow>(
                CashFlowSqlQueries.QueryGetById,
                new { Id = id },
                transaction: tran
            );

            if (cashFlow == null)
            {
                throw new Exception("Không tìm thấy báo cáo lưu chuyển tiền tệ.");
            }

            var unit = await connection.QueryFirstOrDefaultAsync<Unit>(
                UnitSqlQueries.GetByIdUnit,
                new { Id = cashFlow.CompanyId },
                transaction: tran
            );

            var cashFlowDetails = await connection.QueryAsync<CashFlowDetail>(
                CashFlowDetailsSqlQueries.QueryGetByCashFlowId,
                new { CashFlowId = cashFlow.Id },
                transaction: tran
            );

            if (cashFlowDetails == null || !cashFlowDetails.Any())
            {
                throw new Exception("Không tìm thấy chi tiết bảng cân đối kế toán.");
            }

            var lcttData = new List<Dictionary<string, object>>();

            foreach (var detail in cashFlowDetails)
            {
                string name = string.Empty;

                if (!string.IsNullOrEmpty(detail.IndexName) && !string.IsNullOrEmpty(detail.Name))
                {
                    name = $"{detail.IndexName}. {detail.Name}";
                }
                else if (!string.IsNullOrEmpty(detail.Name))
                {
                    name = detail.Name;
                }


                decimal currentYearBalance = 0m;
                string currentYearBalanceStr = string.Empty;
                decimal previousYearBalance = 0m;
                string previousYearBalanceStr = string.Empty;

                if (detail.CurrentYearBalance.HasValue)
                {
                    currentYearBalance = detail.CurrentYearBalance.Value;

                    if (currentYearBalance < 0)
                    {
                        currentYearBalance = currentYearBalance * -1;

                        currentYearBalanceStr = $"({currentYearBalance.ToString("N0", new CultureInfo("vi-VN"))})";
                    }
                    else
                    {
                        currentYearBalanceStr = currentYearBalance.ToString("N0", new CultureInfo("vi-VN"));
                    }
                }

                if (detail.PreviousYearBalance.HasValue)
                {
                    previousYearBalance = detail.PreviousYearBalance.Value;

                    if (previousYearBalance < 0)
                    {
                        previousYearBalance = previousYearBalance * -1;

                        previousYearBalanceStr = $"({previousYearBalance.ToString("N0", new CultureInfo("vi-VN"))})";
                    }
                    else
                    {
                        previousYearBalanceStr = previousYearBalance.ToString("N0", new CultureInfo("vi-VN"));
                    }
                }


                lcttData.Add(new Dictionary<string, object>
                {
                    { "LCTT_Name",  name },
                    { "LCTT_MaSo", detail.MaSo! },
                    { "LCTT_ThuyetMinh", detail.ExplanationDetailName! },
                    { "LCTT_SoCuoiNam", currentYearBalanceStr },
                    { "LCTT_SoDauNam", previousYearBalanceStr }
                });
            }


            var exportData = new Dictionary<string, dynamic>
            {
                { "CompanyName", unit?.UnitName ?? string.Empty },
                { "CompanyAddress", string.Empty },
                { "Table_LCTT", lcttData },
                { "Day", DateTime.Now.Day },
                { "Month", DateTime.Now.Month },
                { "Year", DateTime.Now.Year },
                { "Type", "Năm " + cashFlow.Year }
            };

            return ExcelUtil.ExportToExcelBytes(TEMPLATE_PATH, "BaoCao_LuuChuyenTienTe", exportData);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }


    private async Task<List<CashFlowDetail>> CalculateCashFlowAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, Guid cashFlowTemplateId, Guid? departmentId = null)
    {
        var cashFlowTemplateDetailCurrentYearBalances =
            (await connection.QueryAsync<CashFlowTemplateDetailCurrentYearBalanceMapping>(CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries.QueryGetAll, transaction: tran)).ToList();

        var cashFlowTemplateDetailPreviousYearBalances =
            (await connection.QueryAsync<CashFlowTemplateDetailPreviousYearBalanceMapping>(CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries.QueryGetAll, transaction: tran)).ToList();

        var reportFormulaRepository = (await connection.QueryAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetAll, transaction: tran)).ToList();

        var foundTemplate = (await connection.QueryFirstOrDefaultAsync<CashFlowTemplate>(CashFlowTemplateSqlQueries.QueryGetById, new { Id = cashFlowTemplateId }, transaction: tran));

        if (foundTemplate is null)
        {
            throw new Exception("NOT_FOUND_TEMPLATE");
        }

        var cashFlowTemplateDetails = (await connection.QueryAsync<CashFlowTemplateDetail>(CashFlowTemplateDetailSqlQueries.QueryGetByCashFlowTemplateId, new { CashFlowTemplateId = cashFlowTemplateId }, transaction: tran)).ToList();

        if (!cashFlowTemplateDetails.Any())
        {
            throw new Exception("NOT_FOUND_TEMPLATE_DETAIL");
        }

        List<CashFlowDetail> templateDetails = new List<CashFlowDetail>();

        cashFlowTemplateDetails = cashFlowTemplateDetails.OrderBy(y => y.Index).ToList();

        foreach (var cashFlowTemplateDetail in cashFlowTemplateDetails.Where(e => e.IsInternalFormula == false))
        {
            decimal currentBalance = 0;
            decimal prevBalance = 0;

            #region CurrentYearBalance
            var listReportFormulasCurrentId = new List<Guid>();

            var cashFlowTemplateDetailCurrentYearBalanceMappings =
                    cashFlowTemplateDetailCurrentYearBalances
                    .Where(x => x.CashFlowTemplateDetailId == cashFlowTemplateDetail.Id).ToList();

            listReportFormulasCurrentId.AddRange(cashFlowTemplateDetailCurrentYearBalanceMappings.Select(e => e.ReportFormulaId));

            if (listReportFormulasCurrentId.Any())
            {
                var valueOPWithOperator = new List<Operation>();
                foreach (var reportFormulasOpeningBalanceId in listReportFormulasCurrentId)
                {
                    var reportFormula = reportFormulaRepository.FirstOrDefault(x => x.Id == reportFormulasOpeningBalanceId);

                    if (reportFormula != null)
                    {
                        var _operator = reportFormula.Operator;
                        var formulaName = reportFormula.FormulaName;
                        string finaceGroupAccountNo = reportFormula.FinanceGroupAccountNo!;
                        string contraGroupAccountNo = reportFormula.ContraGroupAccountNo!;
                        decimal value = 0;
                        switch (formulaName)
                        {
                            case CONST.FORMULA.NDK:
                                value = await _calcServices.Calc_SDDKNOAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.CDK:
                                value = await _calcServices.Calc_SDDKCOAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.NPS:
                                value = await _calcServices.Calc_PSNOAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.CPS:
                                value = await _calcServices.Calc_PSCOAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.NCK:
                                value = await _calcServices.Calc_NCKAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.CCK:
                                value = await _calcServices.Calc_CCKAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.NPSDU:
                                value = await _calcServices.Calc_NPSDUAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, contraGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.CPSDU:
                                value = await _calcServices.Calc_CPSDUAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, contraGroupAccountNo, null);
                                break;
                            default:
                                value = 0;
                                break;
                        }

                        valueOPWithOperator.Add(new Operation(_operator, value));
                    }
                }

                currentBalance = valueOPWithOperator.Aggregate(0m, (acc, op) =>
                {
                    return op.Operator switch
                    {
                        "+" => acc + op.Value,
                        "-" => acc - op.Value,
                        _ => throw new InvalidOperationException($"Unsupported operator: {op.Operator}")
                    };
                });
            }

            #endregion

            #region PreviousYearBalance

            var cashFlowTemplateDetailPreviousYearBalanceMappings =
                     cashFlowTemplateDetailPreviousYearBalances
                        .Where(x =>
                            x.CashFlowTemplateDetailId == cashFlowTemplateDetail.Id);

            var listReportFormulasPreviousYearBalanceId = new List<Guid>();

            listReportFormulasPreviousYearBalanceId.AddRange(cashFlowTemplateDetailPreviousYearBalanceMappings.Select(e => e.ReportFormulaId));

            if (listReportFormulasPreviousYearBalanceId.Any())
            {
                var valueCSWithOperator = new List<Operation>();
                foreach (var reportFormulasPreviousYearBalanceId in listReportFormulasPreviousYearBalanceId)
                {
                    var reportFormula = reportFormulaRepository.FirstOrDefault(x => x.Id == reportFormulasPreviousYearBalanceId);
                    if (reportFormula != null)
                    {
                        var _operator = reportFormula.Operator;
                        var formulaName = reportFormula.FormulaName;
                        string finaceGroupAccountNo = reportFormula.FinanceGroupAccountNo!;
                        string contraGroupAccountNo = reportFormula.ContraGroupAccountNo!;
                        decimal value = 0;
                        switch (formulaName)
                        {
                            case CONST.FORMULA.NDK:
                                value = await _calcServices.Calc_SDDKNOAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.CDK:
                                value = await _calcServices.Calc_SDDKCOAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.NPS:
                                value = await _calcServices.Calc_PSNOAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.CPS:
                                value = await _calcServices.Calc_PSCOAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.NCK:
                                value = await _calcServices.Calc_NCKAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.CCK:
                                value = await _calcServices.Calc_CCKAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.NPSDU:
                                value = await _calcServices.Calc_NPSDUAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, contraGroupAccountNo, null);
                                break;
                            case CONST.FORMULA.CPSDU:
                                value = await _calcServices.Calc_CPSDUAsync(connection, tran, fromDate.Date, toDate.Date, finaceGroupAccountNo, contraGroupAccountNo, null);
                                break;
                            default:
                                value = 0;
                                break;
                        }

                        valueCSWithOperator.Add(new Operation(_operator, value));
                    }
                }

                prevBalance = valueCSWithOperator.Aggregate(0m, (acc, op) =>
                {
                    return op.Operator switch
                    {
                        "+" => acc + op.Value,
                        "-" => acc - op.Value,
                        _ => throw new InvalidOperationException($"Unsupported operator: {op.Operator}")
                    };
                });
            }

            #endregion

            var cashFlowDetail = new CashFlowDetail()
            {
                Id = Guid.NewGuid(),
                Index = cashFlowTemplateDetail.Index,
                IndexName = cashFlowTemplateDetail.IndexCode,
                Name = cashFlowTemplateDetail.Name,
                CashFlowTemplateDetailId = cashFlowTemplateDetail.Id,
                PreviousYearBalance = prevBalance,
                CurrentYearBalance = currentBalance,
                MaSo = cashFlowTemplateDetail.MaSo,
                ExplanationDetailName = cashFlowTemplateDetail.ExplanationDetailName
            };

            templateDetails.Add(cashFlowDetail);
        }


        bool updated;
        var detailDict = templateDetails.ToDictionary(x => x.CashFlowTemplateDetailId!.Value);

        do
        {
            updated = false;

            foreach (var detail in cashFlowTemplateDetails.Where(e => e.IsInternalFormula == true).OrderBy(e => e.Index))
            {
                if (!string.IsNullOrEmpty(detail.InternalFormulaCurrentYearBalances) && detail.CurrentYearBalance == null)
                {
                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(detail.InternalFormulaCurrentYearBalances);
                    var currentYearFormulas = parseData
                        .OrderBy(x => x.Index)
                        .ToList();

                    if (currentYearFormulas.All(x => detailDict.TryGetValue(x.Id ?? x.FormulaId, out var d) && d.CurrentYearBalance != null))
                    {
                        decimal result = 0;
                        foreach (var x in currentYearFormulas)
                        {
                            var source = detailDict[x.Id ?? x.FormulaId];
                            var value = source.CurrentYearBalance ?? 0;

                            result += x.Operator == "-" ? -value : value;
                        }

                        detail.CurrentYearBalance = result;
                        updated = true;
                    }
                }
                else if (!string.IsNullOrEmpty(detail.InternalFormulaPreviousYearBalances) && detail.PreviousYearBalance == null)
                {
                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(detail.InternalFormulaPreviousYearBalances);
                    var previousYearFormulas = parseData
                        .OrderBy(x => x.Index)
                        .ToList();

                    if (previousYearFormulas.All(x => detailDict.TryGetValue(x.Id ?? x.FormulaId, out var d) && d.PreviousYearBalance != null))
                    {
                        decimal result = 0;
                        foreach (var x in previousYearFormulas)
                        {
                            var source = detailDict[x.Id ?? x.FormulaId];
                            var value = source.PreviousYearBalance ?? 0;

                            result += x.Operator == "-" ? -value : value;
                        }

                        detail.PreviousYearBalance = result;
                        updated = true;
                    }
                }
                else
                {
                    if (detail.CurrentYearBalance == null)
                    {
                        detail.CurrentYearBalance = 0;
                        updated = true;
                    }

                    if (detail.PreviousYearBalance == null)
                    {
                        detail.PreviousYearBalance = 0;
                        updated = true;
                    }
                }


                var keyId = detail.Id; // key là CashFlowTemplateDetailId

                var existing = templateDetails.LastOrDefault(t => t.CashFlowTemplateDetailId == keyId);
                if (existing != null)
                {
                    // cập nhật giá trị (upsert)
                    existing.CurrentYearBalance = detail.CurrentYearBalance;
                    existing.PreviousYearBalance = detail.PreviousYearBalance;
                }
                else
                {
                    templateDetails.Add(new CashFlowDetail()
                    {
                        Id = Guid.NewGuid(),
                        Index = detail.Index,
                        IndexName = detail.IndexCode,
                        Name = detail.Name,
                        CashFlowTemplateDetailId = detail.Id,
                        CurrentYearBalance = detail.CurrentYearBalance,
                        PreviousYearBalance = detail.PreviousYearBalance,
                        MaSo = detail.MaSo,
                        ExplanationDetailName = detail.ExplanationDetailName
                    });
                }

                // SAU ĐÓ làm mới dict theo
                detailDict = templateDetails.GroupBy(x => x.CashFlowTemplateDetailId!.Value).ToDictionary(g => g.Key, g => g.Last());

            }
        } while (updated);


        return templateDetails.OrderBy(e => e.Index).ToList();
    }

    private (DateTime Start, DateTime End) GetCurrentRange(string jsonInput)
    {
        // Deserialize JSON thành đối tượng dynamic
        dynamic data = JsonConvert.DeserializeObject(jsonInput)!;

        // Lấy các giá trị từ JSON
        string type = data.Type;
        int year = data.Year != null ? (int)data.Year : 0;

        string sixMonths = data.SixMonths;
        int startMonth = data.StartMonth != null ? (int)data.StartMonth : 0;
        int endMonth = data.EndMonth != null ? (int)data.EndMonth : 0;
        string selectedQuarter = data.SelectedQuarter;

        // Parse StartDate / EndDate nếu có
        DateTime? startDate = data.StartDate != null ? DateTime.Parse(data.StartDate.ToString()) : (DateTime?)null;
        DateTime? endDate = data.EndDate != null ? DateTime.Parse(data.EndDate.ToString()) : (DateTime?)null;

        // 1. Ưu tiên StartDate & EndDate
        if (startDate.HasValue && endDate.HasValue)
        {
            if (endDate.Value < startDate.Value) throw new ArgumentException("EndDate phải >= StartDate.");
            return (startDate.Value.Date, endDate.Value.Date);
        }

        // 2. Nếu không có -> tính theo Type
        switch (type)
        {
            case FilterType.Year:
                return (new DateTime(year, 1, 1), new DateTime(year, 12, 31));

            case FilterType.SixMonths:
                if (sixMonths == HalfYear.FirstHalf)
                    return (new DateTime(year, 1, 1),
                            new DateTime(year, 6, 30));
                else
                    return (new DateTime(year, 7, 1),
                            new DateTime(year, 12, 31));

            case FilterType.Quarter:
                int q = int.Parse(selectedQuarter.Substring(1, 1)); // "Q1" -> 1
                int startM = (q - 1) * 3 + 1;
                var start = new DateTime(year, startM, 1);
                return (start, start.AddMonths(3).AddDays(-1));

            case FilterType.Month:
                return (new DateTime(year, startMonth, 1), new DateTime(year, endMonth, 1).AddMonths(1).AddDays(-1));

            default: // Day nhưng không có start/end -> lỗi
                throw new ArgumentException("Phải có StartDate và EndDate cho kiểu Day.");
        }
    }


    #endregion
    public record Operation(string Operator, decimal Value);

}

