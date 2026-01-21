using Dapper;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Services;

public class CalcServices : ICalcServices
{
    private readonly string _connectionString;

    public CalcServices(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DBConnection")!;
    }

    // NDK: Nợ đầu kỳ
    public async Task<decimal> Calc_SDDKNOAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null)
    {
        if (string.IsNullOrWhiteSpace(financialAccountStr))
            return 0m;

        // === Tách danh sách mã tài khoản (loại bỏ khoảng trắng, rỗng) ===
        var prefixes = financialAccountStr
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .ToList();

        if (!prefixes.Any())
            return 0m;

        // === Lấy tất cả tài khoản con của từng mã (AccountNo LIKE prefix%) ===
        var accountIds = new HashSet<Guid>();

        foreach (var prefix in prefixes)
        {
            var ids = await connection.QueryAsync<Guid>(@"SELECT Id FROM FinancialAccounts WHERE IsDeleted = 0 AND AccountNo LIKE @Prefix + '%';", new { Prefix = prefix }, transaction: tran);

            foreach (var id in ids)
            {
                accountIds.Add(id);
            }
        }

        if (!accountIds.Any()) return 0m;

        // === Lấy dữ liệu mở kỳ (số dư đầu kỳ) ===
        var openingRaw = await connection.QueryAsync<(Guid AccountId, decimal Debit, decimal Credit)>(AccrualBalanceSheetSqlQueries.QueryOpeningSql, new { FromDate = fromDate.Date, DepartmentId = departmentId }, transaction: tran);

        // === Cộng tổng dư đầu kỳ (Debit - Credit) của toàn nhóm ===
        var openingNet = openingRaw.Where(x => accountIds.Contains(x.AccountId)).Sum(x => x.Debit - x.Credit);

        // === Nếu dư Nợ thì trả về giá trị dương, ngược lại = 0 ===
        var openingDebit = openingNet >= 0 ? openingNet : 0m;

        return openingDebit;
    }


    // CDK: Có đầu kỳ
    public async Task<decimal> Calc_SDDKCOAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null)
    {
        // === Tách danh sách mã tài khoản (loại bỏ khoảng trắng, rỗng) ===
        var prefixes = financialAccountStr
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .ToList();

        if (!prefixes.Any())
            return 0m;

        // === Lấy tất cả tài khoản con của từng mã (AccountNo LIKE prefix%) ===
        var accountIds = new HashSet<Guid>();

        foreach (var prefix in prefixes)
        {
            var ids = await connection.QueryAsync<Guid>(@"SELECT Id FROM FinancialAccounts WHERE IsDeleted = 0 AND AccountNo LIKE @Prefix + '%';", new { Prefix = prefix }, transaction: tran);

            foreach (var id in ids)
            {
                accountIds.Add(id);
            }
        }

        if (!accountIds.Any()) return 0m;

        // === Lấy dữ liệu mở kỳ (số dư đầu kỳ) ===
        var openingRaw = await connection.QueryAsync<(Guid AccountId, decimal Debit, decimal Credit)>(AccrualBalanceSheetSqlQueries.QueryOpeningSql, new { FromDate = fromDate.Date, DepartmentId = departmentId }, transaction: tran);

        // === Cộng tổng dư đầu kỳ (Credit - Debit) của toàn nhóm ===
        var openingNet = openingRaw.Where(x => accountIds.Contains(x.AccountId)).Sum(x => x.Credit - x.Debit);

        // === Nếu dư Có thì trả về giá trị dương, ngược lại = 0 ===
        var openingCredit = openingNet >= 0 ? openingNet : 0m;

        return openingCredit;
    }


    // NPS: Phát sinh Nợ trong kỳ
    public async Task<decimal> Calc_PSNOAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null)
    {
        var toDateEndExclusive = toDate.Date.AddDays(1);

        // === Tách danh sách mã tài khoản (loại bỏ khoảng trắng, rỗng) ===
        var prefixes = financialAccountStr
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .ToList();

        if (!prefixes.Any())
            return 0m;

        // === Lấy tất cả tài khoản con của từng mã (AccountNo LIKE prefix%) ===
        var accountIds = new HashSet<Guid>();

        foreach (var prefix in prefixes)
        {
            var ids = await connection.QueryAsync<Guid>(@"SELECT Id FROM FinancialAccounts WHERE IsDeleted = 0 AND AccountNo LIKE @Prefix + '%';", new { Prefix = prefix }, transaction: tran);

            foreach (var id in ids)
            {
                accountIds.Add(id);
            }
        }

        if (!accountIds.Any()) return 0m;

        // === Lấy phát sinh trong kỳ ===
        var periodRaw = await connection.QueryAsync<(Guid AccountId, decimal Debit, decimal Credit)>(AccrualBalanceSheetSqlQueries.QueryPeriodSql,
            new
            {
                FromDate = fromDate.Date,
                ToDateEndExclusive = toDateEndExclusive,
                DepartmentId = departmentId
            },
            transaction: tran);

        // === Cộng tổng phát sinh Nợ (Debit) của tất cả tài khoản con ===
        var totalDebit = periodRaw.Where(x => accountIds.Contains(x.AccountId)).Sum(x => x.Debit);

        return totalDebit;
    }



    // CPS: Phát sinh Có trong kỳ
    public async Task<decimal> Calc_PSCOAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null)
    {
        var toDateEndExclusive = toDate.Date.AddDays(1);

        // === Tách danh sách mã tài khoản (loại bỏ khoảng trắng, rỗng) ===
        var prefixes = financialAccountStr
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .ToList();

        if (!prefixes.Any())
            return 0m;

        // === Lấy tất cả tài khoản con của từng mã (AccountNo LIKE prefix%) ===
        var accountIds = new HashSet<Guid>();

        foreach (var prefix in prefixes)
        {
            var ids = await connection.QueryAsync<Guid>(@"SELECT Id FROM FinancialAccounts WHERE IsDeleted = 0 AND AccountNo LIKE @Prefix + '%';", new { Prefix = prefix }, transaction: tran);

            foreach (var id in ids)
            {
                accountIds.Add(id);
            }
        }

        if (!accountIds.Any()) return 0m;

        // === Lấy phát sinh trong kỳ ===
        var periodRaw = await connection.QueryAsync<(Guid AccountId, decimal Debit, decimal Credit)>(
            AccrualBalanceSheetSqlQueries.QueryPeriodSql,
            new
            {
                FromDate = fromDate.Date,
                ToDateEndExclusive = toDateEndExclusive,
                DepartmentId = departmentId
            },
            transaction: tran);

        // === Cộng tổng phát sinh Có (Credit) của tất cả tài khoản con ===
        var totalCredit = periodRaw.Where(x => accountIds.Contains(x.AccountId)).Sum(x => x.Credit);

        return totalCredit;
    }



    // NCK
    public async Task<decimal> Calc_NCKAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null)
    {
        // === Lấy số dư Nợ đầu kỳ (NDK) ===
        var ndk = await Calc_SDDKNOAsync(connection, tran, fromDate, toDate, financialAccountStr, departmentId);

        // === Lấy số dư Có đầu kỳ (CDK) ===
        var cdk = await Calc_SDDKCOAsync(connection, tran, fromDate, toDate, financialAccountStr, departmentId);

        // === Lấy phát sinh Nợ trong kỳ (NPS) ===
        var nps = await Calc_PSNOAsync(connection, tran, fromDate, toDate, financialAccountStr, departmentId);

        // === Lấy phát sinh Có trong kỳ (CPS) ===
        var cps = await Calc_PSCOAsync(connection, tran, fromDate, toDate, financialAccountStr, departmentId);

        // === Tính toán theo công thức kế toán ===
        var net = (ndk - cdk) + (nps - cps);

        return net;
    }


    // CCK
    public async Task<decimal> Calc_CCKAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null)
    {
        var ndk = await Calc_SDDKNOAsync(connection, tran, fromDate, toDate, financialAccountStr, departmentId);
        var cdk = await Calc_SDDKCOAsync(connection, tran, fromDate, toDate, financialAccountStr, departmentId);
        var nps = await Calc_PSNOAsync(connection, tran, fromDate, toDate, financialAccountStr, departmentId);
        var cps = await Calc_PSCOAsync(connection, tran, fromDate, toDate, financialAccountStr, departmentId);

        var net = (cdk - ndk) + (cps - nps);
        return net;
    }


    // Nợ phát sinh dư (NPSDU)
    public async Task<decimal> Calc_NPSDUAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, string contraGroupAccountStr, Guid? departmentId = null)
    {
        var toDateEndExclusive = toDate.Date.AddDays(1);

        // === Tách danh sách mã tài khoản chính & đối ứng ===
        var finPrefixes = financialAccountStr?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => x != "?")
            .ToList() ?? new List<string>();

        var conPrefixes = contraGroupAccountStr?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => x != "?")
            .ToList() ?? new List<string>();

        var hasFin = finPrefixes.Any();
        var hasCon = conPrefixes.Any();

        if (!hasFin && !hasCon)
            return 0m;

        // === Lấy toàn bộ Id tài khoản con ===
        var finIds = new HashSet<Guid>();
        var conIds = new HashSet<Guid>();

        if (hasFin)
        {
            foreach (var prefix in finPrefixes)
            {
                var ids = await connection.QueryAsync<Guid>(@"SELECT Id FROM FinancialAccounts WHERE IsDeleted = 0 AND AccountNo LIKE @Prefix + '%';", new { Prefix = prefix }, transaction: tran);

                foreach (var id in ids)
                {
                    finIds.Add(id);
                }

            }
        }

        if (hasCon)
        {
            foreach (var prefix in conPrefixes)
            {
                var ids = await connection.QueryAsync<Guid>(@"SELECT Id FROM FinancialAccounts WHERE IsDeleted = 0 AND AccountNo LIKE @Prefix + '%';", new { Prefix = prefix }, transaction: tran);

                foreach (var id in ids)
                {
                    conIds.Add(id);
                }

            }
        }

        // === Lấy phát sinh trong kỳ ===
        var periodRaw = await connection.QueryAsync<(Guid AccountId, decimal Debit, decimal Credit)>(
            AccrualBalanceSheetSqlQueries.QueryPeriodSql,
            new
            {
                FromDate = fromDate.Date,
                ToDateEndExclusive = toDateEndExclusive,
                DepartmentId = departmentId
            },
            transaction: tran);

        // === Tính Nợ và Có ===
        var debitSum = periodRaw
            .Where(x => hasFin && finIds.Contains(x.AccountId))
            .Sum(x => x.Debit);

        var creditSum = periodRaw
            .Where(x => hasFin && finIds.Contains(x.AccountId))
            .Sum(x => x.Credit);

        // === Nợ phát sinh dư = max(Nợ – Có, 0) ===
        var net = debitSum - creditSum;
        return net;
    }



    // Có phát sinh dư (CPSDU)
    public async Task<decimal> Calc_CPSDUAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, string contraGroupAccountStr, Guid? departmentId = null)
    {
        var toDateEndExclusive = toDate.Date.AddDays(1);

        // === Tách danh sách mã tài khoản chính & đối ứng ===
        var finPrefixes = financialAccountStr?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => x != "?")
            .ToList() ?? new List<string>();

        var conPrefixes = contraGroupAccountStr?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => x != "?")
            .ToList() ?? new List<string>();

        var hasFin = finPrefixes.Any();
        var hasCon = conPrefixes.Any();

        if (!hasFin && !hasCon)
            return 0m;

        // === Lấy toàn bộ Id tài khoản con ===
        var finIds = new HashSet<Guid>();
        var conIds = new HashSet<Guid>();

        if (hasFin)
        {
            foreach (var prefix in finPrefixes)
            {
                var ids = await connection.QueryAsync<Guid>(@"SELECT Id FROM FinancialAccounts WHERE IsDeleted = 0 AND AccountNo LIKE @Prefix + '%';", new { Prefix = prefix }, transaction: tran);

                foreach (var id in ids)
                {
                    finIds.Add(id);
                }

            }
        }

        if (hasCon)
        {
            foreach (var prefix in conPrefixes)
            {
                var ids = await connection.QueryAsync<Guid>(@"SELECT Id FROM FinancialAccounts WHERE IsDeleted = 0 AND AccountNo LIKE @Prefix + '%';", new { Prefix = prefix }, transaction: tran);

                foreach (var id in ids)
                {
                    conIds.Add(id);
                }

            }
        }

        // === Lấy phát sinh trong kỳ ===
        var periodRaw = await connection.QueryAsync<(Guid AccountId, decimal Debit, decimal Credit)>(
            AccrualBalanceSheetSqlQueries.QueryPeriodSql,
            new
            {
                FromDate = fromDate.Date,
                ToDateEndExclusive = toDateEndExclusive,
                DepartmentId = departmentId
            },
            transaction: tran);

        // === Tính Nợ và Có ===
        var creditSum = periodRaw
            .Where(x => hasFin && finIds.Contains(x.AccountId))
            .Sum(x => x.Credit);

        var debitSum = periodRaw
            .Where(x => hasFin && finIds.Contains(x.AccountId))
            .Sum(x => x.Debit);

        // === Có phát sinh dư = max(Có – Nợ, 0) ===
        var net = creditSum - debitSum;
        return net;
    }
}

