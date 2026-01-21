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
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

public class GeneralJournalRepository : IGeneralJournalRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;

    #endregion

    #region ===[ Constructor ]=================================================================

    public GeneralJournalRepository(IConfiguration configuration, IAuditService auditService)
    {
        _configuration = configuration;
        _auditService = auditService;
    }

    #endregion

    public async Task<TemplateApi<GeneralJournalDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<GeneralJournal>(GeneralJournalSqlQueries.GetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<GeneralJournalDTO>()), datas.Count);
    }



    public async Task<TemplateApi<GeneralJournalDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        GeneralJournalDTO general = new GeneralJournalDTO();

        var data = await connection.QueryFirstOrDefaultAsync<GeneralJournal>(GeneralJournalSqlQueries.GetById, new { Id = id });

        general = data.Adapt<GeneralJournalDTO>();

        if (data != null)
        {
            var details = (await connection.QueryAsync<GeneralJournalDetailDTO>(GeneralJournalSqlQueries.GetByIdGeneralJournallDetails, new { GeneralJournalId = data.Id })).ToList();

            general.GeneralJournalDetails = details;
        }

        return new Pagination().HandleGetByIdRespond(general);
    }

    public async Task<TemplateApi<GeneralJournalDetailDTO>> GetListGeneralJournalDetails(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<GeneralJournalDetail>(GeneralJournalDetailQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<GeneralJournalDetailDTO>()), datas.Count);
    }

    public async Task<TemplateApi<GeneralJournalDetailDTO>> GetGeneralJournalDetailsById(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var data = await connection.QueryFirstOrDefaultAsync<GeneralJournalDetail>(GeneralJournalSqlQueries.GetGeneralJournallDetailsById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(data.Adapt<GeneralJournalDetailDTO>());
    }

    public async Task<TemplateApi<GeneralJournalDTO>> InsertAsync(GeneralJournalDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            GeneralJournal journal = model.Adapt<GeneralJournal>();

            await connection.ExecuteAsync(GeneralJournalSqlQueries.QueryInsert, journal, tran);

            tran.Commit();

            return new TemplateApi<GeneralJournalDTO>(null, null, "Thêm mới dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<GeneralJournalDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public Task<TemplateApi<GeneralJournalDTO>> UpdateAsync(GeneralJournalDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<GeneralJournalDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }


    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }
    public Task<TemplateApi<GeneralJournalDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<GeneralJournalDTO>> InsertAndUpdateAsync(GeneralJournalsRequestAdd model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            GeneralJournalDTO journal = new GeneralJournalDTO();

            if (model.IsEdit == true)
            {
                journal = await connection.QueryFirstOrDefaultAsync<GeneralJournalDTO>(GeneralJournalSqlQueries.GetById, new { Id = model.Id }, tran);

                if (journal == null)
                {
                    throw new Exception("Dữ liệu không tồn tại hoặc đã bị xóa!");
                }

                if (await IsDuplicateDocumentNoAsync(connection, model.DocumentNo, journal.Id, tran))
                {
                    throw new Exception("Số chứng từ đã tồn tại");
                }
                var sqls = @"
                    SELECT TOP 1 1
                    FROM Termlock
                    WHERE IsLock = 1 
                    AND @date BETWEEN FromDate AND ToDate";

                var result1 = await connection.ExecuteScalarAsync<int?>(sqls, new { date = model.DateOfPeriod }, tran);
                if (result1.HasValue)
                {
                    throw new Exception("Kỳ này đã bị khóa không thể nhập ngày trong kỳ này");
                }

                journal.DocumentNo = model.DocumentNo;
                journal.DocumentDate = model.DocumentDate;
                journal.DateOfPeriod = model.DateOfPeriod;
                journal.Vatpercent = model.Vatpercent;
                journal.KhId = model.KhId;
                journal.Description = model.Description;
                journal.GeneralJournalDetails = model.GeneralJournalDetails;

                await _auditService.SetAuditFields(journal, idUserCurrent, false);
            }
            else
            {
                journal = model.Adapt<GeneralJournalDTO>();
                journal.Id = Guid.NewGuid();

                if (await IsDuplicateDocumentNoAsync(connection, model.DocumentNo, null, tran))
                {
                    throw new Exception("Số chứng từ đã tồn tại");
                }

                await _auditService.SetAuditFields(journal, idUserCurrent, true);
            }


            if (journal == null)
            {
                throw new Exception("Dữ liệu không tồn tại hoặc đã bị xóa!");
            }
            else if (journal.Locked == true)
            {
                throw new Exception("Dữ liệu đã bị khóa, không thể sửa!");
            }
            else if (journal.GeneralJournalDetails.Count == 0)
            {
                throw new Exception("Chi tiết nhật ký chung không được để trống!");
            }

            var sql = @"
                    SELECT TOP 1 1
                    FROM Termlock
                    WHERE IsLock = 1 
                    AND @date BETWEEN FromDate AND ToDate";

            var result2 = await connection.ExecuteScalarAsync<int?>(sql, new { date = model.DateOfPeriod }, tran);
            if (result2.HasValue)
            {
                throw new Exception("Kỳ này đã bị khóa không thể nhập ngày trong kỳ này");
            }

            var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, tran);

            if (user == null)
            {
                throw new Exception("Dữ liệu người dùng đang đăng nhập không tồn tại hoặc đã bị xóa!");
            }

            decimal totalAmount = 0;

            foreach (var item in model.GeneralJournalDetails)
            {
                if (item.Amount <= 0)
                {
                    throw new Exception("Các dữ liệu ở cột Số tiền trong Chi tiết nhật ký chung phải lớn hơn 0!");
                }
                else if (item.DebitAccountId.HasValue)
                {
                    var debitAccount = await connection.QueryFirstOrDefaultAsync<FinancialAccountDTO>(FinancialAccountSqlQueries.GetFinancialAccountById, new { Id = item.DebitAccountId }, tran);

                    if (debitAccount == null)
                    {
                        throw new Exception("Tài khoản nợ không tồn tại hoặc đã bị xóa!");
                    }
                }
                else if (item.CreditAccountId.HasValue)
                {
                    var creditAccount = await connection.QueryFirstOrDefaultAsync<FinancialAccountDTO>(FinancialAccountSqlQueries.GetFinancialAccountById, new { Id = item.DebitAccountId }, tran);

                    if (creditAccount == null)
                    {
                        throw new Exception("Tài khoản có không tồn tại hoặc đã bị xóa!");
                    }
                }

                var results = await connection.ExecuteScalarAsync<int?>(sql, new { date = item.DateOfPeriod }, tran);
                if (results.HasValue)
                {
                    throw new Exception("Kỳ này đã bị khóa không thể nhập ngày trong kỳ này ở chi tiết");
                }

                totalAmount += item.Amount;
            }

            if (totalAmount == 0)
            {
                throw new Exception("Tổng tiền không được để trống hoặc bằng 0!");
            }

            journal.TotalAmount = totalAmount;


            await connection.ExecuteAsync("DELETE FROM GeneralJournalDetails WHERE GeneralJournalId = @Id", new { Id = journal.Id }, tran);

            await connection.ExecuteAsync("DELETE FROM GeneralJournals WHERE Id = @Id", new { Id = journal.Id }, tran);

            await connection.ExecuteAsync(GeneralJournalSqlQueries.QueryInsert, journal, tran);

            foreach (var item in model.GeneralJournalDetails)
            {
                item.Id = Guid.NewGuid();
                item.GeneralJournalId = journal.Id;
                item.DepartmentId = user.UnitId;

                await _auditService.SetAuditFields(item, idUserCurrent, true);

                await connection.ExecuteAsync(GeneralJournalSqlQueries.QueryInsertGeneralJournalDetails, item, tran);
            }

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng GeneralJournals",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "GeneralJournals",
                IsSuccess = true,
                WithId = journal.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            if (model.IsEdit == true)
            {
                return new TemplateApi<GeneralJournalDTO>(null, null, "Chỉnh sửa dữ liệu thành công !", true, 0, 0, 0, 0);
            }
            else
            {
                return new TemplateApi<GeneralJournalDTO>(null, null, "Thêm mới dữ liệu thành công !", true, 0, 0, 0, 0);
            }
        }
        catch (Exception ex)
        {
            return new TemplateApi<GeneralJournalDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    private async Task<bool> IsDuplicateDocumentNoAsync(IDbConnection connection, string documentNo, Guid? id = null, IDbTransaction? transaction = null)
    {
        var count = await connection.ExecuteScalarAsync<int>(
            GeneralJournalSqlQueries.QueryCheckDuplicateDocumentNo,
            new { DocumentNo = documentNo, Id = id },
            transaction
        );

        return count > 0;
    }


}

