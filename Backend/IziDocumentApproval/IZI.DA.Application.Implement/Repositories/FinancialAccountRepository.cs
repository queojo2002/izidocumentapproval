using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

public class FinancialAccountRepository : IFinancialAccountRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;
    private readonly List<(string Sql, string Message)> _usageChecks;
    #endregion

    #region ===[ Constructor ]=================================================================

    public FinancialAccountRepository(IConfiguration configuration, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _referenceService = referenceService;
        _auditService = auditService;
        _usageChecks = new List<(string Sql, string Message)>
            {
                (
                    "SELECT COUNT(1) FROM GeneralJournalDetails WHERE DebitAccountId = @Id OR CreditAccountId = @Id",
                    "Tài khoản này đang được sử dụng trong Chứng từ kế toán."
                ),
                (
                    "SELECT COUNT(1) FROM GeneralJournals WHERE DebitAccountId = @Id OR CreditAccountId = @Id",
                    "Tài khoản này đang được sử dụng trong Chứng từ kế toán nháp."
                ),
                (
                    "SELECT COUNT(1) FROM AccrualBalanceSheetDetails WHERE FinanceAccountId = @Id",
                    "Tài khoản này đang được sử dụng trong Báo cáo cân đối phát sinh."
                ),
                (
                    @"SELECT COUNT(1) 
                      FROM AccountingBalanceSheetTemplateDetails 
                      WHERE InternalFormulaClosingBalances LIKE '%' + CAST(@Id AS VARCHAR(36)) + '%'
                         OR InternalFormulaOpeningBalances LIKE '%' + CAST(@Id AS VARCHAR(36)) + '%'",
                    "Tài khoản này đang được sử dụng trong Mẫu báo cáo cân đối kế toán."
                ),
                (
                    @"SELECT COUNT(1) 
                      FROM CashFlowTemplateDetails 
                      WHERE InternalFormulaCurrentYearBalances LIKE '%' + CAST(@Id AS VARCHAR(36)) + '%'
                         OR InternalFormulaPreviousYearBalances LIKE '%' + CAST(@Id AS VARCHAR(36)) + '%'",
                    "Tài khoản này đang được sử dụng trong Mẫu báo cáo lưu chuyển tiền tệ."
                )
            };
    }

    #endregion


    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }


    public async Task<TemplateApi<FinancialAccountDTO>> GetAllFinancialAccountByIdParent(Guid idFinancialAccountParent, int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var units = (await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetFinancialAccountByParent,
            new { ParentFinanceAccountId = idFinancialAccountParent })).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, units.Select(u => u.Adapt<FinancialAccountDTO>()),
            units.Count);
    }

    public async Task<TemplateApi<FinancialAccountDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var FinancialAccounts = (await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetAllFinancialAccounts)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, FinancialAccounts.Select(u => u.Adapt<FinancialAccountDTO>()),
            FinancialAccounts.Count);
    }

    public async Task<TemplateApi<FinancialAccountDTO>> GetListFinancialAccountleaf(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var FinancialAccounts = (await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetListFinancialAccountleaf)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, FinancialAccounts.Select(u => u.Adapt<FinancialAccountDTO>()),
            FinancialAccounts.Count);
    }

    public Task<TemplateApi<FinancialAccountDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<FinancialAccountDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        var data = await connection.QueryFirstOrDefaultAsync<FinancialAccount>(FinancialAccountSqlQueries.GetById, new { Id = id });
        return new Pagination().HandleGetByIdRespond(data.Adapt<FinancialAccountDTO>());
    }


    public async Task<TemplateApi<FinancialAccountDTO>> UpdateAsync(FinancialAccountDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (!model.ParentFinanceAccountId.HasValue || model.ParentFinanceAccountId == Guid.Empty)
            {
                model.ParentFinanceAccountId = Guid.Empty;
            }

            var checkExist = await connection.QueryFirstOrDefaultAsync<FinancialAccountDTO>(FinancialAccountSqlQueries.GetFinancialAccountById, new { Id = model.Id }, tran);

            if (checkExist == null)
            {
                throw new Exception("Dữ liệu không tồn tại hoặc đã bị xóa");
            }


            List<Guid> accountIdsDeleted = new List<Guid>();

            if (model.Children != null)
            {
                foreach (var itemChildren in model.Children)
                {
                    if (itemChildren.Id == Guid.Empty) // Thêm mới con
                    {
                        itemChildren.Id = Guid.NewGuid();
                        itemChildren.ParentFinanceAccountId = model.Id;
                        await _auditService.SetAuditFields(itemChildren, idUserCurrent, true);
                        await connection.ExecuteAsync(FinancialAccountSqlQueries.InsertFinancialAccount, itemChildren, tran);
                        accountIdsDeleted.Add(itemChildren.Id);
                    }
                    else // Cập nhật con
                    {
                        foreach (var (sql, message) in _usageChecks)
                        {
                            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = itemChildren.Id }, tran);
                            if (count > 0)
                            {
                                throw new Exception(message);
                            }
                        }

                        accountIdsDeleted.Add(itemChildren.Id);
                        itemChildren.ParentFinanceAccountId = model.Id;
                        await _auditService.SetAuditFields(itemChildren, idUserCurrent, false);
                        await connection.ExecuteAsync(FinancialAccountSqlQueries.UpdateFinancialAccount, itemChildren, tran);
                    }
                }
            }

            var checkDeleted = (await connection.QueryAsync<FinancialAccountDTO>(FinancialAccountSqlQueries.GetAllFinancialAccountsByParent, new { Ids = accountIdsDeleted, ParentFinanceAccountId = model.Id }, tran)).ToList();

            foreach (var item in checkDeleted)
            {
                foreach (var (sql, message) in _usageChecks)
                {
                    var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = item.Id }, tran);
                    if (count > 0)
                    {
                        throw new Exception(message);
                    }
                }
            }

            bool checkUpdateParent = false;
            foreach (var (sql, message) in _usageChecks)
            {
                var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = model.Id }, tran);
                if (count > 0)
                {
                    checkUpdateParent = true;
                }
            }

            if (checkUpdateParent == false)
            {
                await connection.ExecuteAsync(FinancialAccountSqlQueries.UpdateFinancialAccount, model, tran);
            }

            await connection.ExecuteAsync(FinancialAccountSqlQueries.SoftDeleteFinancialAccountsByParent, new { Ids = accountIdsDeleted, ParentFinanceAccountId = model.Id }, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng FinancialAccount",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "FinancialAccount",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<FinancialAccountDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<FinancialAccountDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<FinancialAccountDTO>> InsertAsync(FinancialAccountDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (!model.ParentFinanceAccountId.HasValue || model.ParentFinanceAccountId == Guid.Empty)
            {
                model.ParentFinanceAccountId = Guid.Empty;
            }

            var allFinancialAccounts = (await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetAllFinancialAccounts, null, tran)).ToList();

            foreach (var itemChildren in allFinancialAccounts)
            {
                if (itemChildren.AccountNo.Trim().ToLower() == model.AccountNo.Trim().ToLower())
                {
                    return new TemplateApi<FinancialAccountDTO>(
                        null,
                        null,
                        "Số tài khoản: " + model.AccountNo + " đã tồn tại trong hệ thống!",
                        false,
                        0, 0, 0, 0
                    );
                }
            }

            await connection.ExecuteAsync(FinancialAccountSqlQueries.InsertFinancialAccount, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng FinancialAccount",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "FinancialAccount",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<FinancialAccountDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<FinancialAccountDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var financialAccountsParentAndChild = (await connection.QueryAsync<Guid>(FinancialAccountSqlQueries.QueryFinancialAccountParentAndChill, new { ID = ids }, tran)).ToList();

            foreach (var item in financialAccountsParentAndChild)
            {
                foreach (var (sql, message) in _usageChecks)
                {
                    var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = item }, tran);
                    if (count > 0)
                    {
                        throw new Exception(message);
                    }
                }
            }

            await connection.ExecuteAsync(FinancialAccountSqlQueries.SoftDeleteFinancialAccount, new { Ids = financialAccountsParentAndChild }, tran);

            var diaries = financialAccountsParentAndChild.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng FinancialAccount",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "FinancialAccount",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<FinancialAccountDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<FinancialAccountDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<FinancialAccountDTO>> GetOrCreateAccountAsync(string accountNo, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var existing = await connection.QueryFirstOrDefaultAsync<FinancialAccount>(FinancialAccountSqlQueries.GetFinancialAccountByAccountNoExact, new { AccountNo = accountNo.Trim() }, transaction: tran);

            if (existing != null) return new Pagination().HandleGetByIdRespond(existing.Adapt<FinancialAccountDTO>());

            string parentNo = accountNo;
            Guid? parentId = null;

            while (parentNo.Length > 1)
            {
                parentNo = parentNo.Substring(0, parentNo.Length - 1);

                var parent = await connection.QueryFirstOrDefaultAsync<FinancialAccount>(FinancialAccountSqlQueries.GetFinancialAccountByAccountNoExact, new { AccountNo = parentNo }, transaction: tran);

                if (parent != null)
                {
                    parentId = parent.Id;
                    break;
                }
            }

            var newAccount = new FinancialAccount
            {
                Id = Guid.NewGuid(),
                ParentFinanceAccountId = parentId,
                AccountNo = accountNo,
                AccountName = $"TK {accountNo}",
                Description = null,
                IsDeleted = false
            };

            await _auditService.SetAuditFields(newAccount, idUserCurrent, true);
            await connection.ExecuteAsync(FinancialAccountSqlQueries.InsertFinancialAccount, newAccount, tran);

            tran.Commit();

            return new Pagination().HandleGetByIdRespond(newAccount.Adapt<FinancialAccountDTO>());
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<FinancialAccountDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }
}




