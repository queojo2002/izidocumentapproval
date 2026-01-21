using Dapper;
using IZI.DA.Application.Dto.Args;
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
using System.Text;

namespace IZI.DA.Application.Implement.Repositories;

public class GeneralJournalDetailRepository : IGeneralJournalDetailRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;

    #endregion

    #region ===[ Constructor ]=================================================================

    public GeneralJournalDetailRepository(IConfiguration configuration, IAuditService auditService)
    {
        _configuration = configuration;
        _auditService = auditService;
    }

    #endregion
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<GeneralJournalDetailDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<GeneralJournalDetail>(GeneralJournalDetailQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<GeneralJournalDetailDTO>()), datas.Count);
    }

    public Task<TemplateApi<GeneralJournalDetailDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<GeneralJournalDetailDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        var generalJournalsDetail = await connection.QueryFirstOrDefaultAsync<GeneralJournalDetail>(GeneralJournalDetailQueries.QueryGetById, new { Id = id });
        return new Pagination().HandleGetByIdRespond(generalJournalsDetail.Adapt<GeneralJournalDetailDTO>());
    }

    public async Task<TemplateApi<GeneralJournalDetailDTO>> GetByIdGeneralJournalId(Guid generalJournalId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        var generalJournalsDraftMappingDTO = await connection.QueryAsync<GeneralJournalDetail>(
            GeneralJournalDetailQueries.QueryGetListByIdGeneralJournalId, new { GeneralJournalId = generalJournalId });
        var mappedResult = generalJournalsDraftMappingDTO.Select(u => u.Adapt<GeneralJournalDetailDTO>()).ToList();
        return new Pagination().HandleGetAllRespond(0, 0,
            mappedResult.Select(u => u.Adapt<GeneralJournalDetailDTO>()),
            mappedResult.Count);
    }

    public async Task<TemplateApi<GeneralJournalDetailDTO>> InsertAsync(GeneralJournalDetailDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            model.IsDeleted = false;

            await connection.ExecuteAsync(GeneralJournalDetailQueries.QueryInsert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng GeneralJournalDetail",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "GeneralJournalDetail",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<GeneralJournalDetailDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<GeneralJournalDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<GeneralJournalDetailDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(GeneralJournalDetailQueries.QueryDeleteByGeneralJournalId, new { Ids = ids }, tran);

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng GeneralJournalDetail",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "GeneralJournalDetail",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<GeneralJournalDetailDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }
    public async Task<TemplateApi<GeneralJournalDetailDTO>> UpdateByGeneralJournalIdAsync(GeneralJournalDetailDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var exist = await connection.QueryFirstOrDefaultAsync(GeneralJournalDetailQueries.QueryGetListByIdGeneralJournalId, new { GeneralJournalId = model.GeneralJournalId }, tran);
            if (exist == null)
            {
                tran.Rollback();
                return new TemplateApi<GeneralJournalDetailDTO>(null, null, "Không tìm thấy danh mục!", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(GeneralJournalDetailQueries.QueryUpdateByGeneralJournalId, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Category",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Category",
                IsSuccess = true,
                WithId = model.Id
            };
            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<GeneralJournalDetailDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }
    public async Task<TemplateApi<GeneralJournalDetailDTO>> UpdateAsync(GeneralJournalDetailDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var exist = await connection.QueryFirstOrDefaultAsync<GeneralJournalDetail>(GeneralJournalDetailQueries.QueryGetById, new { Id = model.Id }, tran);

            if (exist == null)
            {
                tran.Rollback();
                return new TemplateApi<GeneralJournalDetailDTO>(null, null, "Không tìm thấy dữ liệu!", false, 0, 0, 0, 0);
            }

            var existDraft = await connection.QueryFirstOrDefaultAsync<GeneralJournalsDraft>(GeneralJournalsDraftQueries.QueryGetListById, new { Id = exist.GeneralJournalId }, tran);

            if (existDraft == null)
            {
                tran.Rollback();
                return new TemplateApi<GeneralJournalDetailDTO>(null, null, "Không tìm thấy sổ nhật ký cha!", false, 0, 0, 0, 0);
            }
            else if (existDraft.Status == 2)
            {
                tran.Rollback();
                return new TemplateApi<GeneralJournalDetailDTO>(null, null, "Dữ liệu này đã được gửi đi nên không thể chỉnh sửa!", false, 0, 0, 0, 0);
            }


            await connection.ExecuteAsync(GeneralJournalDetailQueries.QueryUpdate, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Category",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Category",
                IsSuccess = true,
                WithId = model.Id
            };
            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<GeneralJournalDetailDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<GeneralJournalDetailDTO>> SearchAsync(GeneralJournalDetailSearchArgs args)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var sql = new StringBuilder(@"SELECT * FROM [dbo].[GeneralJournalDetails] WHERE (IsDeleted = 0 OR IsDeleted IS NULL)");

            var parameters = new DynamicParameters();

            if (args.DepartmentId.HasValue)
            {
                sql.Append(" AND DepartmentId = @DepartmentId");
                parameters.Add("@DepartmentId", args.DepartmentId.Value);
            }

            if (args.ObjectMasterId.HasValue)
            {
                sql.Append(" AND ObjectMasterId = @ObjectMasterId");
                parameters.Add("@ObjectMasterId", args.ObjectMasterId.Value);
            }

            if (args.FromDateOfPeriod.HasValue)
            {
                sql.Append(" AND CAST(DateOfPeriod AS DATE) >= CAST(@FromDateOfPeriod AS DATE)");
                parameters.Add("@FromDateOfPeriod", args.FromDateOfPeriod.Value.Date);
            }

            if (args.ToDateOfPeriod.HasValue)
            {
                sql.Append(" AND CAST(DateOfPeriod AS DATE) <= CAST(@ToDateOfPeriod AS DATE)");
                parameters.Add("@ToDateOfPeriod", args.ToDateOfPeriod.Value.Date);
            }

            if (args.FromDocumentDate.HasValue)
            {
                sql.Append(" AND CAST(DocumentDate AS DATE) >= CAST(@FromDocumentDate AS DATE)");
                parameters.Add("@FromDocumentDate", args.FromDocumentDate.Value.Date);
            }

            if (args.ToDocumentDate.HasValue)
            {
                sql.Append(" AND CAST(DocumentDate AS DATE) <= CAST(@ToDocumentDate AS DATE)");
                parameters.Add("@ToDocumentDate", args.ToDocumentDate.Value.Date);
            }


            if (!string.IsNullOrWhiteSpace(args.DocumentNo))
            {
                sql.Append(" AND DocumentNo LIKE @DocumentNo");
                parameters.Add("@DocumentNo", $"%{args.DocumentNo!.Trim()}%");
            }

            if (!string.IsNullOrWhiteSpace(args.DebitAccounts))
            {
                List<Guid> debitAccountIds = new List<Guid>();

                var debitAccountNos = args.DebitAccounts.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

                if (debitAccountNos.Count > 0)
                {

                    foreach (var accountNo in debitAccountNos)
                    {
                        var pattern = accountNo.Contains('%') ? accountNo : accountNo + "%";

                        var matchedAccounts = await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetFinancialAccountByAccountNo, new { AccountNo = pattern }, transaction: tran);

                        if (matchedAccounts != null && matchedAccounts.Any())
                        {
                            debitAccountIds.AddRange(matchedAccounts.Select(da => da.Id));
                        }
                    }

                    if (debitAccountIds.Any())
                    {
                        sql.Append(" AND DebitAccountId IN @DebitAccounts");
                        parameters.Add("@DebitAccounts", debitAccountIds);
                    }
                }

                sql.Append(" AND DebitAccountId IN @DebitAccounts");
                parameters.Add("@DebitAccounts", debitAccountIds);
            }


            if (!string.IsNullOrWhiteSpace(args.CreditAccounts))
            {
                List<Guid> creditAccountsIds = new List<Guid>();

                var creditAccountNos = args.CreditAccounts.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

                if (creditAccountNos.Count > 0)
                {
                    foreach (var accountNo in creditAccountNos)
                    {
                        var pattern = accountNo.Contains('%') ? accountNo : accountNo + "%";

                        var matchedAccounts = await connection.QueryAsync<FinancialAccount>(FinancialAccountSqlQueries.GetFinancialAccountByAccountNo, new { AccountNo = pattern }, transaction: tran);

                        if (matchedAccounts != null && matchedAccounts.Any())
                        {
                            creditAccountsIds.AddRange(matchedAccounts.Select(da => da.Id));
                        }
                    }

                    if (creditAccountsIds.Any())
                    {
                        sql.Append(" AND CreditAccountId IN @CreditAccounts");
                        parameters.Add("@CreditAccounts", creditAccountsIds);
                    }
                }

                sql.Append(" AND CreditAccountId IN @CreditAccounts");
                parameters.Add("@CreditAccounts", creditAccountsIds);
            }

            sql.Append(" ORDER BY Created DESC ");

            var datas = (await connection.QueryAsync<GeneralJournalDetail>(sql.ToString(), parameters, transaction: tran)).ToList();

            return new Pagination().HandleGetAllRespond(args.PageNumber < 0 ? 1 : args.PageNumber, args.PageSize < 0 ? 10 : args.PageSize, datas.Select(u => u.Adapt<GeneralJournalDetailDTO>()), datas.Count);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<GeneralJournalDetailDTO>> InsertListAsync(List<GeneralJournalDetailDTO> datas, User user)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            foreach (var item in datas)
            {
                item.IsDeleted = false;

                _auditService.ApplyAuditFieldsFromUser(item, user, true);
            }

            await connection.ExecuteAsync(GeneralJournalDetailQueries.QueryInsert, datas, tran);

            tran.Commit();
            return new TemplateApi<GeneralJournalDetailDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            // roll the transaction back
            tran.Rollback();
            return new TemplateApi<GeneralJournalDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }
}

