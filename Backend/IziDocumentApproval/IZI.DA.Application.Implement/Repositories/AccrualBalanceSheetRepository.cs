using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Data;
using System.Globalization;

namespace IZI.DA.Application.Implement.Repositories;

public class AccrualBalanceSheetRepository : IAccrualBalanceSheetRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;


    #endregion

    #region ===[ Constructor ]=================================================================

    public AccrualBalanceSheetRepository(IConfiguration configuration, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _referenceService = referenceService;
        _auditService = auditService;
    }

    #endregion

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AccrualBalanceSheetDTO>> GenerateAccrualBalanceSheet(DateTime fromDate, DateTime toDate, Guid? departmentId = null)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var accounts = (await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetAllFinancialAccounts, transaction: tran)).ToList();

            AccrualBalanceSheetDTO accrualBalanceSheetDTO = await CalculateAccrualBalanceSheetAsync(connection, tran, fromDate, toDate, departmentId);

            return new Pagination().HandleGetByIdRespond(accrualBalanceSheetDTO);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }


    public async Task<Dictionary<string, dynamic>> GetAccrualBalanceSheetExportData(List<string> accountNos, DateTime fromDate, DateTime toDate, Guid idUserCurrent, Guid? departmentId = null)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            AccrualBalanceSheetDTO accrualBalanceSheet = await CalculateAccrualBalanceSheetAsync(connection, tran, fromDate, toDate, departmentId);

            List<AccrualBalanceSheetDetail> accrualBalanceSheetDetails = accrualBalanceSheet.AccrualBalanceSheetDetails!.Adapt<List<AccrualBalanceSheetDetail>>();

            if (accrualBalanceSheetDetails == null || !accrualBalanceSheetDetails.Any())
            {
                throw new Exception("Không tìm thấy chi tiết bảng cân đối phát sinh.");
            }

            if (accountNos != null && accountNos.Any())
            {
                var accountNoSet = new HashSet<string>(accountNos);

                accrualBalanceSheetDetails = accrualBalanceSheetDetails.Where(x => accountNoSet.Contains(x.AccountNo)).ToList();
            }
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

            var accrualBalanceSheetDetailExportData = new List<Dictionary<string, object>>();
            var TotalOpenDebit = 0m;
            var TotalOpenCredit = 0m;
            var TotalDebitInPeriod = 0m;
            var TotalCreditInPeriod = 0m;
            var TotalEndDebit = 0m;
            var TotalEndCredit = 0m;
            foreach (var detail in accrualBalanceSheetDetails)
            {
                accrualBalanceSheetDetailExportData.Add(new Dictionary<string, object>
                {
                    { "AccountNo", detail.AccountNo! },
                    { "AccountName", detail.AccountName! },
                    { "OpenDebit", detail.OpeningDebitBalance.HasValue ? detail.OpeningDebitBalance.Value.ToString("N0", new CultureInfo("vi-VN")) : "" },
                    { "OpenCredit", detail.OpeningCreditBalance.HasValue ? detail.OpeningCreditBalance.Value.ToString("N0", new CultureInfo("vi-VN")) : ""},
                    { "DebitInPeriod", detail.DebitBalanceDuringPeriod.HasValue ? detail.DebitBalanceDuringPeriod.Value.ToString("N0", new CultureInfo("vi-VN")) : ""},
                    { "CreditInPeriod", detail.CreditBalanceDuringPeriod.HasValue ? detail.CreditBalanceDuringPeriod.Value.ToString("N0", new CultureInfo("vi-VN")) : ""},
                    { "EndDebit", detail.ClosingDebitBalance.HasValue ? detail.ClosingDebitBalance.Value.ToString("N0", new CultureInfo("vi-VN")) : "" },
                    { "EndCredit", detail.ClosingCreditBalance.HasValue ? detail.ClosingCreditBalance.Value.ToString("N0", new CultureInfo("vi-VN")) : ""},
                });
                TotalOpenDebit += detail.OpeningDebitBalance ?? 0;
                TotalOpenCredit += detail.OpeningCreditBalance ?? 0;
                TotalDebitInPeriod += detail.DebitBalanceDuringPeriod ?? 0;
                TotalCreditInPeriod += detail.CreditBalanceDuringPeriod ?? 0;
                TotalEndDebit += detail.ClosingDebitBalance ?? 0;
                TotalEndCredit += detail.ClosingCreditBalance ?? 0;
            }
            var formattedTotalOpenDebit = TotalOpenDebit.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalOpenCredit = TotalOpenCredit.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalDebitInPeriod = TotalDebitInPeriod.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalCreditInPeriod = TotalCreditInPeriod.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalEndDebit = TotalEndDebit.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalEndCredit = TotalEndCredit.ToString("N0", new CultureInfo("vi-VN"));

            var exportData = new Dictionary<string, dynamic>
            {
                { "CompanyName", unit?.UnitName ?? string.Empty },
                { "CompanyAddress", string.Empty },
                { "Table", accrualBalanceSheetDetailExportData },
                { "Day", DateTime.Now.Day },
                { "Month", DateTime.Now.Month },
                { "Year", DateTime.Now.Year },
                { "Type", "Năm " + fromDate.Year },
                { "TotalOpenDebit",formattedTotalOpenDebit },
                { "TotalOpenCredit",formattedTotalOpenCredit },
                { "TotalDebitInPeriod",formattedTotalDebitInPeriod },
                { "TotalCreditInPeriod",formattedTotalCreditInPeriod },
                { "TotalEndDebit",formattedTotalEndDebit },
                { "TotalEndCredit",formattedTotalEndCredit },
            };


            tran.Commit();
            return exportData;
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }



    public async Task<TemplateApi<AccrualBalanceSheetDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<AccrualBalanceSheet>(AccrualBalanceSheetSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(
            pageNumber,
            pageSize,
            datas.Select(u => u.Adapt<AccrualBalanceSheetDTO>()),
            datas.Count
        );
    }

    public Task<TemplateApi<AccrualBalanceSheetDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AccrualBalanceSheetDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<AccrualBalanceSheet>(AccrualBalanceSheetSqlQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            List<AccrualBalanceSheetDetail> details = (await connection.QueryAsync<AccrualBalanceSheetDetail>(AccrualBalanceSheetSqlQueries.QueryGetDetailsByAccrualBalanceSheetId, new { AccrualBalanceSheetId = id })).ToList();

            data.AccrualBalanceSheetDetails = details;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<AccrualBalanceSheetDTO>());
    }


    public async Task<TemplateApi<AccrualBalanceSheetDTO>> InsertAsync(AccrualBalanceSheetDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await _auditService.SetAuditFields(model, idUserCurrent, true);

            var accounts = (await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetAllFinancialAccounts, transaction: tran)).ToList();

            (DateTime curStart, DateTime curEnd) = GetCurrentRange(model.Filter!);

            AccrualBalanceSheetDTO accrualBalanceSheetDTO = await CalculateAccrualBalanceSheetAsync(connection, tran, curStart, curEnd, model.DepartmentId);


            model.Id = Guid.NewGuid();
            model.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "AccrualBalanceSheet", "ACRLBS");
            model.TotalOpeningDebitBalance = accrualBalanceSheetDTO.TotalOpeningDebitBalance;
            model.TotalOpeningCreditBalance = accrualBalanceSheetDTO.TotalOpeningCreditBalance;
            model.TotalDebitBalanceDuringPeriod = accrualBalanceSheetDTO.TotalDebitBalanceDuringPeriod;
            model.TotalCreditBalanceDuringPeriod = accrualBalanceSheetDTO.TotalCreditBalanceDuringPeriod;
            model.TotalClosingDebitBalance = accrualBalanceSheetDTO.TotalClosingDebitBalance;
            model.TotalClosingCreditBalance = accrualBalanceSheetDTO.TotalClosingCreditBalance;
            model.Status = "Manual";

            await connection.ExecuteAsync(AccrualBalanceSheetSqlQueries.QueryInsert, model, tran);

            foreach (var detail in accrualBalanceSheetDTO.AccrualBalanceSheetDetails!)
            {
                detail.Id = Guid.NewGuid();
                detail.AccrualBalanceSheetId = model.Id;
                await _auditService.SetAuditFields(detail, idUserCurrent, true);

                await connection.ExecuteAsync(AccrualBalanceSheetSqlQueries.QueryInsertDetails, detail, tran);
            }

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng AccrualBalanceSheet",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "AccrualBalanceSheet",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AccrualBalanceSheetDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AccrualBalanceSheetDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (Guid id in ids)
            {
                var existingRecord = await connection.QueryFirstOrDefaultAsync<AccrualBalanceSheet>(AccrualBalanceSheetSqlQueries.QueryGetById, new { Id = id }, transaction: tran);

                if (existingRecord == null)
                {
                    throw new Exception($"Không tồn tại bảng cân đối phát sinh!");
                }
                else if (existingRecord.Status == "Auto")
                {
                    throw new Exception($"Bảng cân đối phát sinh được tạo tự động, không thể xóa!");
                }

                await connection.ExecuteAsync(AccrualBalanceSheetSqlQueries.QueryDeletedById, new { Id = id }, tran);

                await connection.ExecuteAsync(AccrualBalanceSheetSqlQueries.QueryDeletedDetails, new { AccrualBalanceSheetId = id }, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa bảng AccrualBalanceSheet (Id={id})",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa dữ liệu",
                    Operation = "Delete",
                    Table = "AccrualBalanceSheet",
                    IsSuccess = true,
                    WithId = id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            tran.Commit();
            return new TemplateApi<AccrualBalanceSheetDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AccrualBalanceSheetDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<AccrualBalanceSheetDTO>> UpdateAsync(AccrualBalanceSheetDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var accrualBalanceSheet = (await connection.QueryFirstOrDefaultAsync<AccrualBalanceSheet>(AccrualBalanceSheetSqlQueries.QueryGetById, new { Id = model.Id }, transaction: tran));

            if (accrualBalanceSheet == null)
            {
                return new TemplateApi<AccrualBalanceSheetDTO>(null, null, "Không tồn tại thông tin bảng cân đối phát sinh này!", false, 0, 0, 0, 0);
            }

            var accounts = (await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetAllFinancialAccounts, transaction: tran)).ToList();

            (DateTime curStart, DateTime curEnd) = GetCurrentRange(model.Filter!);

            AccrualBalanceSheetDTO accrualBalanceSheetDTO = await CalculateAccrualBalanceSheetAsync(connection, tran, curStart, curEnd, model.DepartmentId);

            model.TotalOpeningDebitBalance = accrualBalanceSheetDTO.TotalOpeningDebitBalance;
            model.TotalOpeningCreditBalance = accrualBalanceSheetDTO.TotalOpeningCreditBalance;
            model.TotalDebitBalanceDuringPeriod = accrualBalanceSheetDTO.TotalDebitBalanceDuringPeriod;
            model.TotalCreditBalanceDuringPeriod = accrualBalanceSheetDTO.TotalCreditBalanceDuringPeriod;
            model.TotalClosingDebitBalance = accrualBalanceSheetDTO.TotalClosingDebitBalance;
            model.TotalClosingCreditBalance = accrualBalanceSheetDTO.TotalClosingCreditBalance;
            await _auditService.SetAuditFields(model, idUserCurrent, false);

            await connection.ExecuteAsync(AccrualBalanceSheetSqlQueries.QueryUpdate, model, tran);
            await connection.ExecuteAsync(AccrualBalanceSheetSqlQueries.QueryDeletedDetails, new { AccrualBalanceSheetId = model.Id }, tran);

            foreach (var detail in accrualBalanceSheetDTO.AccrualBalanceSheetDetails!)
            {
                detail.Id = Guid.NewGuid();
                detail.AccrualBalanceSheetId = model.Id;
                await _auditService.SetAuditFields(detail, idUserCurrent, true);

                await connection.ExecuteAsync(AccrualBalanceSheetSqlQueries.QueryInsertDetails, detail, tran);
            }

            tran.Commit();

            return new TemplateApi<AccrualBalanceSheetDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }
    public async Task<Dictionary<string, dynamic>> ExportAccrualBalanceSheet(Guid id, List<string> accountNos, string TEMPLATE_PATH, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var accrualBalanceSheet = await connection.QueryFirstOrDefaultAsync<AccrualBalanceSheet>(AccrualBalanceSheetSqlQueries.QueryGetById, new { Id = id }, transaction: tran);

            if (accrualBalanceSheet == null)
            {
                throw new Exception("Không tìm thấy bảng cân đối phát sinh.");
            }

            var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran);

            var unit = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetTopParentUnit, new { UnitId = user.UnitId }, transaction: tran);

            var accrualBalanceSheetDetails = await connection.QueryAsync<AccrualBalanceSheetDetail>(AccrualBalanceSheetSqlQueries.QueryGetDetailsByAccrualBalanceSheetId, new { AccrualBalanceSheetId = id }, transaction: tran);

            if (accrualBalanceSheetDetails == null || !accrualBalanceSheetDetails.Any())
            {
                throw new Exception("Không tìm thấy chi tiết bảng cân đối phát sinh.");
            }

            if (accountNos != null && accountNos.Any())
            {
                accrualBalanceSheetDetails = accrualBalanceSheetDetails.Where(i => accountNos.Contains(i.AccountNo));
            }


            var accrualBalanceSheetDetailExportData = new List<Dictionary<string, object>>();


            foreach (var detail in accrualBalanceSheetDetails)
            {
                accrualBalanceSheetDetailExportData.Add(new Dictionary<string, object>
                {
                    { "AccountNo", detail.AccountNo! },
                    { "AccountName", detail.AccountName! },
                    { "OpenDebit", detail.OpeningDebitBalance.HasValue ? detail.OpeningDebitBalance.Value.ToString("N0", new CultureInfo("vi-VN")) : "" },
                    { "OpenCredit", detail.OpeningCreditBalance.HasValue ? detail.OpeningCreditBalance.Value.ToString("N0", new CultureInfo("vi-VN")) : ""},
                    { "DebitInPeriod", detail.DebitBalanceDuringPeriod.HasValue ? detail.DebitBalanceDuringPeriod.Value.ToString("N0", new CultureInfo("vi-VN")) : ""},
                    { "CreditInPeriod", detail.CreditBalanceDuringPeriod.HasValue ? detail.CreditBalanceDuringPeriod.Value.ToString("N0", new CultureInfo("vi-VN")) : ""},
                    { "EndDebit", detail.ClosingDebitBalance.HasValue ? detail.ClosingDebitBalance.Value.ToString("N0", new CultureInfo("vi-VN")) : "" },
                    { "EndCredit", detail.ClosingCreditBalance.HasValue ? detail.ClosingCreditBalance.Value.ToString("N0", new CultureInfo("vi-VN")) : ""},
                });
            }
            var formattedTotalOpenDebit = accrualBalanceSheet.TotalOpeningDebitBalance!.Value.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalOpenCredit = accrualBalanceSheet.TotalOpeningCreditBalance!.Value.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalDebitInPeriod = accrualBalanceSheet.TotalDebitBalanceDuringPeriod!.Value.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalCreditInPeriod = accrualBalanceSheet.TotalCreditBalanceDuringPeriod!.Value.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalEndDebit = accrualBalanceSheet.TotalClosingDebitBalance!.Value.ToString("N0", new CultureInfo("vi-VN"));
            var formattedTotalEndCredit = accrualBalanceSheet.TotalClosingCreditBalance!.Value.ToString("N0", new CultureInfo("vi-VN"));

            var exportData = new Dictionary<string, dynamic>
            {
                { "CompanyName", unit?.UnitName ?? string.Empty },
                { "CompanyAddress", string.Empty },
                { "Day", DateTime.Now.Day },
                { "Month", DateTime.Now.Month },
                { "Year", DateTime.Now.Year },
                { "Type", "Năm " + accrualBalanceSheet.Year },
                { "TotalOpenDebit",formattedTotalOpenDebit },
                { "TotalOpenCredit",formattedTotalOpenCredit },
                { "TotalDebitInPeriod",formattedTotalDebitInPeriod },
                { "TotalCreditInPeriod",formattedTotalCreditInPeriod },
                { "TotalEndDebit",formattedTotalEndDebit },
                { "TotalEndCredit",formattedTotalEndCredit },
                { "Table", accrualBalanceSheetDetailExportData },
            };

            return exportData;
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    private async Task<AccrualBalanceSheetDTO> CalculateAccrualBalanceSheetAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, Guid? departmentId = null)
    {
        var accrualBalanceSheetDTO = new AccrualBalanceSheetDTO
        {
            AccrualBalanceSheetDetails = new List<AccrualBalanceSheetDetailDTO>()
        };

        var accounts = (await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetAllFinancialAccounts, transaction: tran)).ToList();

        var toDateEndExclusive = toDate.Date.AddDays(1);


        var openingRaw = await connection.QueryAsync<(Guid AccountId, decimal Debit, decimal Credit)>(AccrualBalanceSheetSqlQueries.QueryOpeningSql, new { FromDate = fromDate.Date, DepartmentId = departmentId }, transaction: tran);
        var periodRaw = await connection.QueryAsync<(Guid AccountId, decimal Debit, decimal Credit)>(AccrualBalanceSheetSqlQueries.QueryPeriodSql, new { FromDate = fromDate.Date, ToDateEndExclusive = toDateEndExclusive, DepartmentId = departmentId }, transaction: tran);

        var openingDict = openingRaw.ToDictionary(x => x.AccountId, x => x);
        var periodDict = periodRaw.ToDictionary(x => x.AccountId, x => x);

        var detailDict = new Dictionary<Guid, AccrualBalanceSheetDetailDTO>();

        decimal totalOpeningDebitBalance = 0;
        decimal totalOpeningCreditBalance = 0;
        decimal totalDebitBalanceDuringPeriod = 0;
        decimal totalCreditBalanceDuringPeriod = 0;
        decimal totalClosingDebitBalance = 0;
        decimal totalClosingCreditBalance = 0;


        foreach (var account in accounts)
        {
            openingDict.TryGetValue(account.Id, out var op);
            periodDict.TryGetValue(account.Id, out var pe);

            decimal openingNet = (op.Debit - op.Credit);
            decimal openingDebit = openingNet >= 0 ? openingNet : 0;
            decimal openingCredit = openingNet < 0 ? Math.Abs(openingNet) : 0;

            decimal periodDebit = pe.Debit;
            decimal periodCredit = pe.Credit;

            decimal closingNet = openingNet + (periodDebit - periodCredit);
            decimal closingDebit = closingNet >= 0 ? closingNet : 0;
            decimal closingCredit = closingNet < 0 ? Math.Abs(closingNet) : 0;

            totalOpeningDebitBalance += openingDebit;
            totalOpeningCreditBalance += openingCredit;
            totalDebitBalanceDuringPeriod += periodDebit;
            totalCreditBalanceDuringPeriod += periodCredit;
            totalClosingDebitBalance += closingDebit;
            totalClosingCreditBalance += closingCredit;

            detailDict[account.Id] = new AccrualBalanceSheetDetailDTO
            {
                Id = Guid.NewGuid(),
                AccrualBalanceSheetId = accrualBalanceSheetDTO.Id,
                FinanceAccountId = account.Id,
                AccountNo = account.AccountNo,
                AccountName = account.AccountName,
                Description = account.Description,

                OpeningDebitBalance = openingDebit,
                OpeningCreditBalance = openingCredit,

                DebitBalanceDuringPeriod = periodDebit,
                CreditBalanceDuringPeriod = periodCredit,

                ClosingDebitBalance = closingDebit,
                ClosingCreditBalance = closingCredit,

                IsDeleted = false,
                Created = DateTimeOffset.Now,
                Modified = DateTimeOffset.Now
            };
        }

        var childrenMap = accounts.Where(a => a.ParentFinanceAccountId.HasValue).GroupBy(a => a.ParentFinanceAccountId!.Value).ToDictionary(g => g.Key, g => g.Select(x => x.Id).ToList());

        void AggregateFromChildren(Guid parentId)
        {
            if (!childrenMap.TryGetValue(parentId, out var children))
                return;

            var parent = detailDict[parentId];

            parent.OpeningDebitBalance = 0;
            parent.OpeningCreditBalance = 0;
            parent.DebitBalanceDuringPeriod = 0;
            parent.CreditBalanceDuringPeriod = 0;
            parent.ClosingDebitBalance = 0;
            parent.ClosingCreditBalance = 0;

            foreach (var childId in children)
            {
                AggregateFromChildren(childId);

                var child = detailDict[childId];

                parent.OpeningDebitBalance += child.OpeningDebitBalance;
                parent.OpeningCreditBalance += child.OpeningCreditBalance;
                parent.DebitBalanceDuringPeriod += child.DebitBalanceDuringPeriod;
                parent.CreditBalanceDuringPeriod += child.CreditBalanceDuringPeriod;
                parent.ClosingDebitBalance += child.ClosingDebitBalance;
                parent.ClosingCreditBalance += child.ClosingCreditBalance;
            }
        }

        var parentAccountIds = accounts.Where(a => childrenMap.ContainsKey(a.Id)).Select(a => a.Id).ToList();

        foreach (var parentId in parentAccountIds)
        {
            AggregateFromChildren(parentId);
        }

        accrualBalanceSheetDTO.AccrualBalanceSheetDetails = detailDict.Values.OrderBy(x => x.AccountNo).ToList();

        accrualBalanceSheetDTO.AccrualBalanceSheetDetails = accrualBalanceSheetDTO.AccrualBalanceSheetDetails!.OrderBy(x => x.AccountNo).ToList();
        accrualBalanceSheetDTO.TotalOpeningDebitBalance = totalOpeningDebitBalance;
        accrualBalanceSheetDTO.TotalOpeningCreditBalance = totalOpeningCreditBalance;
        accrualBalanceSheetDTO.TotalDebitBalanceDuringPeriod = totalDebitBalanceDuringPeriod;
        accrualBalanceSheetDTO.TotalCreditBalanceDuringPeriod = totalCreditBalanceDuringPeriod;
        accrualBalanceSheetDTO.TotalClosingDebitBalance = totalClosingDebitBalance;
        accrualBalanceSheetDTO.TotalClosingCreditBalance = totalClosingCreditBalance;

        return accrualBalanceSheetDTO;
    }



    public static string GenerateDescriptionFromJson(string jsonInput)
    {
        // Deserialize JSON thành đối tượng dynamic
        dynamic data = JsonConvert.DeserializeObject(jsonInput)!;

        // Lấy các giá trị từ JSON
        string type = data.Type;
        int year = data.Year;
        string sixMonths = data.SixMonths;
        int startMonth = data.StartMonth;
        int endMonth = data.EndMonth;
        string selectedQuarter = data.SelectedQuarter;
        string startDate = data.StartDate;
        string endDate = data.EndDate;

        // Xử lý logic dựa trên Type
        switch (type)
        {
            case "Year":
                return $"Năm {year}";

            case "SixMonths":
                string result = string.Empty;
                if (string.Equals(sixMonths, "FirstHalf"))
                {
                    result = $"6 tháng đầu năm {year}";
                }
                else if (string.Equals(sixMonths, "SecondHalf"))
                {
                    result = $"6 tháng cuối năm {year}";
                }

                return result;
            case "Month":
                return $"Tháng {startMonth} đến {endMonth} năm {year}";

            case "Quarter":
                return $"Quý {selectedQuarter} năm {year}";

            case "Day":
                DateTime start = DateTime.Parse(startDate);
                DateTime end = DateTime.Parse(endDate);
                return $"Từ ngày {start.ToString("dd/MM/yyyy")} đến ngày {end.ToString("dd/MM/yyyy")}";

            default:
                throw new Exception("Loại dữ liệu không hợp lệ.");
        }
    }

    public (DateTime Start, DateTime End) GetCurrentRange(string jsonInput)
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

    private static (DateTime Start, DateTime End) GetPreviousRange(GenerateAccrualBalanceSheetArgs r, DateTime curStart, DateTime curEnd)
    {
        // Khoảng thời gian trước đó có cùng độ dài
        var lengthDays = (curEnd - curStart).Days + 1;
        DateTime prevEnd = curStart.AddDays(-1);
        DateTime prevStart = prevEnd.AddDays(-lengthDays + 1);
        return (prevStart, prevEnd);
    }


}

