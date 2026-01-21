using Dapper;
using IZI.DA.Application.Dto.Args.BusinessActivityResults.Generate;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.BusinessActivityResults;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Dto.DTOs.Formula;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Queries.Queries.BusinessActivityResult;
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
using static IZI.DA.Application.Implement.Repositories.CashFlowRepository;

namespace IZI.DA.Application.Implement.Repositories;

public class BusinessActivityResultRepository : IBusinessActivityResultRepository
{
    private readonly IConfiguration _configuration;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;
    private readonly IExplanationTemplateMappingRepository _explanationTemplateMappingRepository;
    private readonly ICalcServices _calcServices;

    public BusinessActivityResultRepository(IConfiguration configuration, IReferenceNumberService referenceService, IAuditService auditService, IExplanationTemplateMappingRepository explanationTemplateMappingRepository, ICalcServices calcServices)
    {
        _configuration = configuration;
        _referenceService = referenceService;
        _auditService = auditService;
        _explanationTemplateMappingRepository = explanationTemplateMappingRepository;
        _calcServices = calcServices;
    }
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }


    public async Task<Dictionary<string, dynamic>> GetBusinessActivityResultData(DateTime fromDate, DateTime toDate, Guid idUserCurrent, Guid? departmentId = null)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var businessActivityResultTemplates = await connection.QueryAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetAll, transaction: tran);

            var businessActivityResultTemplate = businessActivityResultTemplates.Where(e => e.IsDefault).FirstOrDefault();

            if (businessActivityResultTemplate == null)
            {
                throw new Exception("Không tìm thấy mẫu bảng kết quả kinh doanh.");
            }

            List<BusinessActivityResultDetail> businessActivityResultDetails = await CalculateBusinessActivityResultAsync(connection, tran, fromDate, toDate, businessActivityResultTemplate.Id, null);


            var user = await connection.QueryFirstOrDefaultAsync<User>(
                UserSqlQueries.UserById,
                new { Id = idUserCurrent },
                transaction: tran
            );

            var unit = await connection.QueryFirstOrDefaultAsync<Unit>(
                 UnitSqlQueries.GetTopParentUnit,
                 new { UnitId = user.UnitId },
                 transaction: tran
             );

            if (businessActivityResultDetails == null || !businessActivityResultDetails.Any())
            {
                throw new Exception("Không tìm thấy chi tiết báo cáo kết quả kinh doanh.");
            }

            var kqkdData = new List<Dictionary<string, object>>();

            foreach (var detail in businessActivityResultDetails)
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

                if (detail.OpeningBalance.HasValue)
                {
                    currentYearBalance = detail.OpeningBalance.Value;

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

                if (detail.ClosingBalances.HasValue)
                {
                    previousYearBalance = detail.ClosingBalances.Value;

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


                kqkdData.Add(new Dictionary<string, object>
                {
                    { "KQKD_Name",  name },
                    { "KQKD_MaSo", detail.MaSo! },
                    { "KQKD_ThuyetMinh", detail.ExplanationDetailName! },
                    { "KQKD_SoCuoiNam", currentYearBalanceStr },
                    { "KQKD_SoDauNam", previousYearBalanceStr }
                });
            }


            var exportData = new Dictionary<string, dynamic>
            {
                { "CompanyName", unit?.UnitName ?? string.Empty },
                { "CompanyAddress", string.Empty },
                { "Table_KQKD", kqkdData },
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


    public async Task<byte[]> ExportBusinessActivityResult(Guid id, string TEMPLATE_PATH)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var businessActivityResult = await connection.QueryFirstOrDefaultAsync<BusinessActivityResult>(
                BusinessActivityResultSqlQueries.QueryGetById,
                new { Id = id },
                transaction: tran
            );

            if (businessActivityResult == null)
            {
                throw new Exception("Không tìm thấy báo cáo kết quả kinh doanh.");
            }

            var unit = await connection.QueryFirstOrDefaultAsync<Unit>(
                UnitSqlQueries.GetByIdUnit,
                new { Id = businessActivityResult.CompanyId },
                transaction: tran
            );

            var businessActivityResultDetails = await connection.QueryAsync<BusinessActivityResultDetail>(
                BusinessActivityResultDetailsSqlQueries.QueryGetByBusinessActivityResultId,
                new { BusinessActivityResultId = businessActivityResult.Id },
                transaction: tran
            );

            if (businessActivityResultDetails == null || !businessActivityResultDetails.Any())
            {
                throw new Exception("Không tìm thấy chi tiết báo cáo kết quả kinh doanh.");
            }

            var kqkdData = new List<Dictionary<string, object>>();

            foreach (var detail in businessActivityResultDetails)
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

                if (detail.OpeningBalance.HasValue)
                {
                    currentYearBalance = detail.OpeningBalance.Value;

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

                if (detail.ClosingBalances.HasValue)
                {
                    previousYearBalance = detail.ClosingBalances.Value;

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


                kqkdData.Add(new Dictionary<string, object>
                {
                    { "KQKD_Name",  name },
                    { "KQKD_MaSo", detail.MaSo! },
                    { "KQKD_ThuyetMinh", detail.ExplanationDetailName! },
                    { "KQKD_SoCuoiNam", currentYearBalanceStr },
                    { "KQKD_SoDauNam", previousYearBalanceStr }
                });
            }


            var exportData = new Dictionary<string, dynamic>
            {
                { "CompanyName", unit?.UnitName ?? string.Empty },
                { "CompanyAddress", string.Empty },
                { "Table_KQKD", kqkdData },
                { "Day", DateTime.Now.Day },
                { "Month", DateTime.Now.Month },
                { "Year", DateTime.Now.Year },
                { "Type", "Năm " + businessActivityResult.Year }
            };

            return ExcelUtil.ExportToExcelBytes(TEMPLATE_PATH, "BaoCao_KetQuaKinhDoanh", exportData);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<ArrayResultDTO>> GenerateBusinessActivityResult(GenerateBusinessActivityResultArgs args, Guid idUserCurrent, string nameUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            List<BusinessActivityResultDetail> listAccountingBalanceSheetDetail = await CalculateBusinessActivityResultAsync(connection, tran, args.StartDate!.Value, args.EndDate!.Value, args.BusinessActivityResultTemplateId, args.CompanyId);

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

    public async Task<TemplateApi<BusinessActivityResultDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<BusinessActivityResult>(BusinessActivityResultSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<BusinessActivityResultDTO>()), datas.Count);
    }

    public Task<TemplateApi<BusinessActivityResultDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessActivityResultDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<BusinessActivityResult>(BusinessActivityResultSqlQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            List<BusinessActivityResultDetail> details = (await connection.QueryAsync<BusinessActivityResultDetail>(BusinessActivityResultDetailsSqlQueries.QueryGetByBusinessActivityResultId, new { BusinessActivityResultId = data.Id })).ToList();

            data.BusinessActivityResultDetails = details;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<BusinessActivityResultDTO>());
    }

    public async Task<TemplateApi<BusinessActivityResultDTO>> InsertAsync(BusinessActivityResultDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await _auditService.SetAuditFields(model, idUserCurrent, true);

            (DateTime curStart, DateTime curEnd) = GetCurrentRange(model.Filter!);

            List<BusinessActivityResultDetail> details = await CalculateBusinessActivityResultAsync(connection, tran, curStart, curEnd, model.BusinessActivityResultTemplateId!.Value, model.CompanyId);

            if (model.Id == Guid.Empty)
            {
                model.Id = Guid.NewGuid();
                model.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "BusinessActivityResult", "BAR");
                model.IsDeleted = false;
                model.Status = "Manual";
                await connection.ExecuteAsync(BusinessActivityResultSqlQueries.QueryInsert, model, tran);
                await _explanationTemplateMappingRepository.CloneExplanationTemplateMapping(model.Id, idUserCurrent, fullName);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng BusinessActivityResult",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "BusinessActivityResult",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }
            else
            {
                var check = await connection.QueryFirstOrDefaultAsync<BusinessActivityResult>(BusinessActivityResultSqlQueries.QueryGetById, new { Id = model.Id }, tran);

                if (check == null)
                {
                    tran.Rollback();
                    return new TemplateApi<BusinessActivityResultDTO>(null, null, "Dữ liệu không tồn tại !", false, 0, 0, 0, 0);
                }

                await _auditService.SetAuditFields(model, idUserCurrent, false);
                await connection.ExecuteAsync(BusinessActivityResultSqlQueries.QueryUpdate, model, tran);
                await connection.ExecuteAsync(BusinessActivityResultDetailsSqlQueries.QueryDeleteByBusinessActivityResultId, new { BusinessActivityResultId = model.Id }, tran);
                await _explanationTemplateMappingRepository.CloneExplanationTemplateMapping(model.Id, idUserCurrent, fullName);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã chỉnh sửa bảng BusinessActivityResult",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Chỉnh sửa CSDL",
                    Operation = "Update",
                    Table = "BusinessActivityResult",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            int index = 1;

            foreach (var detail in details)
            {
                detail.Id = Guid.NewGuid();
                detail.BusinessActivityResultId = model.Id;
                detail.BusinessActivityResultTemplateDetailId = model.BusinessActivityResultTemplateId!.Value;
                detail.Index = index;
                await _auditService.SetAuditFields(detail, idUserCurrent, true);
                await connection.ExecuteAsync(BusinessActivityResultDetailsSqlQueries.QueryInsert, detail, tran);

                index++;
            }

            tran.Commit();

            return new TemplateApi<BusinessActivityResultDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<BusinessActivityResultDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (Guid id in ids)
            {
                var existingRecord = await connection.QueryFirstOrDefaultAsync<BusinessActivityResult>(BusinessActivityResultSqlQueries.QueryGetById, new { Id = id }, transaction: tran);

                if (existingRecord == null)
                {
                    throw new Exception($"Không tồn tại kế quả kinh doanh!");
                }
                else if (existingRecord.Status == "Auto")
                {
                    throw new Exception($"Kế hoạch kinh quả được tạo tự động, không thể xóa!");
                }

                await connection.ExecuteAsync(BusinessActivityResultSqlQueries.QueryDeleteById, new { Id = id }, tran);
                await connection.ExecuteAsync(BusinessActivityResultDetailsSqlQueries.QueryDeleteByBusinessActivityResultId, new { BusinessActivityResultId = id }, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa bảng BusinessActivityResult (Id={id})",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa dữ liệu",
                    Operation = "Delete",
                    Table = "BusinessActivityResult",
                    IsSuccess = true,
                    WithId = id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            tran.Commit();
            return new TemplateApi<BusinessActivityResultDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessActivityResultDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public Task<TemplateApi<BusinessActivityResultDTO>> UpdateAsync(BusinessActivityResultDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }


    private async Task<List<BusinessActivityResultDetail>> CalculateBusinessActivityResultAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, Guid businessActivityResultTemplateId, Guid? departmentId = null)
    {
        var previousFromDate = fromDate.AddYears(-1);
        var previousToDate = toDate.AddDays(1).AddYears(-1);

        var businessActivityResultTemplateDetailOpeningBalances =
            (await connection.QueryAsync<BusinessActivityResultTemplateDetailOpeningBalanceMapping>(BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries.QueryGetAll, transaction: tran)).ToList();

        var businessActivityResultTemplateDetailClosingBalances =
            (await connection.QueryAsync<BusinessActivityResultTemplateDetailClosingBalanceMapping>(BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries.QueryGetAll, transaction: tran)).ToList();

        var allFinanceAccounts = (await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetAllFinancialAccounts, transaction: tran)).ToList();

        var generalJournalDetails = (await connection.QueryAsync<GeneralJournalDetail>(GeneralJournalDetailQueries.QueryGetAll, transaction: tran)).ToList();

        var allGeneralJournalDetails = generalJournalDetails.FindAll(x => x.DateOfPeriod.Date >= fromDate.Date && x.DateOfPeriod.Date < toDate.AddDays(1).Date);

        var previousAllGeneralJournalDetails = generalJournalDetails.FindAll(x => x.DateOfPeriod.Date >= previousFromDate && x.DateOfPeriod.Date < previousToDate);

        var reportFormulaRepository = (await connection.QueryAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetAll, transaction: tran)).ToList();

        var foundTemplate = (await connection.QueryFirstOrDefaultAsync<BusinessActivityResultTemplate>(BusinessActivityResultTemplateSqlQueries.QueryGetById, new { Id = businessActivityResultTemplateId }, transaction: tran));

        if (foundTemplate is null)
        {
            throw new Exception("NOT_FOUND_TEMPLATE");
        }

        var businessActivityResultTemplateDetails = (await connection.QueryAsync<BusinessActivityResultTemplateDetail>(BusinessActivityResultTemplateDetailSqlQueries.QueryGetByBusinessActivityResultTemplateId, new { BusinessActivityResultTemplateId = businessActivityResultTemplateId }, transaction: tran)).ToList();

        if (!businessActivityResultTemplateDetails.Any())
        {
            throw new Exception("NOT_FOUND_TEMPLATE_DETAIL");
        }

        List<BusinessActivityResultDetail> templateDetails = new List<BusinessActivityResultDetail>();

        businessActivityResultTemplateDetails = businessActivityResultTemplateDetails.OrderBy(y => y.Index).ToList();

        foreach (var businessActivityResultTemplateDetail in businessActivityResultTemplateDetails.Where(e => e.IsInternalFormula == false))
        {
            decimal currentBalance = 0;
            decimal prevBalance = 0;

            #region OpeningBalance
            var listReportFormulasOpeningBalanceId = new List<Guid>();

            var businessActivityResultTemplateDetailOpeningBalanceMappings =
                    businessActivityResultTemplateDetailOpeningBalances
                    .Where(x => x.BusinessActivityResultTemplateDetailId == businessActivityResultTemplateDetail.Id).ToList();

            listReportFormulasOpeningBalanceId.AddRange(businessActivityResultTemplateDetailOpeningBalanceMappings.Select(e => e.ReportFormulaId));

            if (listReportFormulasOpeningBalanceId.Any())
            {
                var valueOPWithOperator = new List<Operation>();
                foreach (var reportFormulasOpeningBalanceId in listReportFormulasOpeningBalanceId)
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

            #region ClosingBalance

            var businessActivityResultTemplateDetailClosingBalanceMappings =
                     businessActivityResultTemplateDetailClosingBalances
                        .Where(x =>
                            x.BusinessActivityResultTemplateDetailId == businessActivityResultTemplateDetail.Id);

            var listReportFormulasClosingBalanceId = new List<Guid>();

            listReportFormulasClosingBalanceId.AddRange(businessActivityResultTemplateDetailClosingBalanceMappings.Select(e => e.ReportFormulaId));

            if (listReportFormulasClosingBalanceId.Any())
            {
                var valueCSWithOperator = new List<Operation>();
                foreach (var reportFormulasClosingBalanceId in listReportFormulasClosingBalanceId)
                {
                    var reportFormula = reportFormulaRepository.FirstOrDefault(x => x.Id == reportFormulasClosingBalanceId);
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

            var businessActivityResultDetail = new BusinessActivityResultDetail()
            {
                Id = Guid.NewGuid(),
                Index = businessActivityResultTemplateDetail.Index,
                IndexName = businessActivityResultTemplateDetail.IndexCode,
                Name = businessActivityResultTemplateDetail.Name,
                BusinessActivityResultTemplateDetailId = businessActivityResultTemplateDetail.Id,
                OpeningBalance = currentBalance,
                ClosingBalances = prevBalance,
                MaSo = businessActivityResultTemplateDetail.MaSo,
                ExplanationDetailName = businessActivityResultTemplateDetail.ExplanationDetailName
            };

            templateDetails.Add(businessActivityResultDetail);
        }


        bool updated;
        var detailDict = templateDetails.ToDictionary(x => x.BusinessActivityResultTemplateDetailId!.Value);

        do
        {
            updated = false;

            foreach (var detail in businessActivityResultTemplateDetails.Where(e => e.IsInternalFormula == true).OrderBy(e => e.Index))
            {
                if (!string.IsNullOrEmpty(detail.InternalFormulaOpeningBalances) && detail.OpeningBalance == null)
                {
                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(detail.InternalFormulaOpeningBalances);
                    var currentYearFormulas = parseData.OrderBy(x => x.Index).ToList();

                    if (currentYearFormulas.All(x => detailDict.TryGetValue(x.Id ?? x.FormulaId, out var d) && d.OpeningBalance != null))
                    {
                        decimal result = 0;
                        foreach (var x in currentYearFormulas)
                        {
                            var source = detailDict[x.Id ?? x.FormulaId];
                            var value = source.OpeningBalance ?? 0;

                            result += x.Operator == "-" ? -value : value;
                        }

                        detail.OpeningBalance = result;
                        updated = true;
                    }
                }
                else if (!string.IsNullOrEmpty(detail.InternalFormulaClosingBalances) && detail.ClosingBalances == null)
                {
                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(detail.InternalFormulaClosingBalances);
                    var previousYearFormulas = parseData
                        .OrderBy(x => x.Index)
                        .ToList();

                    if (previousYearFormulas.All(x => detailDict.TryGetValue(x.Id ?? x.FormulaId, out var d) && d.ClosingBalances != null))
                    {
                        decimal result = 0;
                        foreach (var x in previousYearFormulas)
                        {
                            var source = detailDict[x.Id ?? x.FormulaId];
                            var value = source.ClosingBalances ?? 0;

                            result += x.Operator == "-" ? -value : value;
                        }

                        detail.ClosingBalances = result;
                        updated = true;
                    }
                }
                else
                {
                    if (detail.OpeningBalance == null)
                    {
                        detail.OpeningBalance = 0;
                        updated = true;
                    }

                    if (detail.ClosingBalances == null)
                    {
                        detail.ClosingBalances = 0;
                        updated = true;
                    }
                }


                var keyId = detail.Id; // key là BusinessActivityResultTemplateDetailId

                var existing = templateDetails.LastOrDefault(t => t.BusinessActivityResultTemplateDetailId == keyId);
                if (existing != null)
                {
                    existing.OpeningBalance = detail.OpeningBalance;
                    existing.ClosingBalances = detail.ClosingBalances;
                }
                else
                {
                    templateDetails.Add(new BusinessActivityResultDetail()
                    {
                        Id = Guid.NewGuid(),
                        Index = detail.Index,
                        IndexName = detail.IndexCode,
                        Name = detail.Name,
                        BusinessActivityResultTemplateDetailId = detail.Id,
                        OpeningBalance = detail.OpeningBalance,
                        ClosingBalances = detail.ClosingBalances,
                        MaSo = detail.MaSo,
                        ExplanationDetailName = detail.ExplanationDetailName
                    });
                }

                detailDict = templateDetails.GroupBy(x => x.BusinessActivityResultTemplateDetailId!.Value).ToDictionary(g => g.Key, g => g.Last());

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

}

