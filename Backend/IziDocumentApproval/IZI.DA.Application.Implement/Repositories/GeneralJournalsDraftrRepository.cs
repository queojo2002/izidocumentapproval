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

namespace IZI.DA.Application.Implement.Repositories
{
    public class GeneralJournalsDraftrRepository : IGeneralJournalsDraftrRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;
        #endregion

        #region ===[ Constructor ]=================================================================

        public GeneralJournalsDraftrRepository(IConfiguration configuration, IAuditService auditService)
        {
            _configuration = configuration;
            _auditService = auditService;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralJournalsDraftDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var field = (await connection.QueryAsync<GeneralJournalsDraft>(GeneralJournalsDraftQueries.QueryGetAll))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                field.Select(u => u.Adapt<GeneralJournalsDraftDTO>()),
                field.Count);
        }

        public Task<TemplateApi<GeneralJournalsDraftDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<FinancialAccountsDTO>> GetAllFinancialAccountsAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnectionIZI"));
            connection.Open();

            var field = (await connection.QueryAsync<FinancialAccounts>(GeneralJournalsDraftQueries.QueryGetListFinancialAccounts))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                field.Select(u => u.Adapt<FinancialAccountsDTO>()),
                field.Count);
        }
        public async Task<TemplateApi<GeneralJournalTypeDTO>> GetAllGeneralJournalTypeAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnectionIZI"));
            connection.Open();

            var field = (await connection.QueryAsync<GeneralJournalType>(GeneralJournalsDraftQueries.QueryGetListGeneralJournalType))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                field.Select(u => u.Adapt<GeneralJournalTypeDTO>()),
                field.Count);
        }
        public async Task<TemplateApi<GeneralJournalsDraftDTO>> GetByByIdTableNew(Guid idTableNew)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var generalJournalsDraftMappingDTO = await connection.QueryFirstOrDefaultAsync<GeneralJournalsDraft>(
                GeneralJournalsDraftQueries.QueryGetListByIdTableNew, new { IdTableNew = idTableNew });
            return new Pagination().HandleGetByIdRespond(generalJournalsDraftMappingDTO.Adapt<GeneralJournalsDraftDTO>());
        }
        public async Task<TemplateApi<ObjectMasterDTO>> GetAllObjectMasterAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnectionIZI"));
            connection.Open();

            var field = (await connection.QueryAsync<ObjectMaster>(GeneralJournalsDraftQueries.QueryGetListObjectMaster))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                field.Select(u => u.Adapt<ObjectMasterDTO>()),
                field.Count);
        }
        public async Task<TemplateApi<KHMasterDataDTO>> GetAllKHMasterDatasAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnectionIZI"));
            connection.Open();

            var field = (await connection.QueryAsync<KHMasterData>(GeneralJournalsDraftQueries.QueryGetListKHMasterDatas))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                field.Select(u => u.Adapt<KHMasterDataDTO>()),
                field.Count);
        }

        public async Task<TemplateApi<GeneralJournalsDraftDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            var data = await connection.QueryFirstOrDefaultAsync<GeneralJournalsDraft>(GeneralJournalsDraftQueries.QueryGetListById, new { Id = id });

            GeneralJournalsDraftDTO general = new GeneralJournalsDraftDTO();
            general = data.Adapt<GeneralJournalsDraftDTO>();

            if (data != null)
            {
                var details = (await connection.QueryAsync<GeneralJournalDraftDetailsDTO>(GeneralJournalDraftDetailsQueries.QueryGetListByIdGeneralJournalId, new { GeneralJournalId = data.Id })).ToList();

                general.GeneralJournalDraftrDetails = details;
            }

            return new Pagination().HandleGetByIdRespond(general);
        }

        public async Task<TemplateApi<GeneralJournalsDraftDTO>> InsertAsync(GeneralJournalsDraftDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(GeneralJournalsDraftQueries.QueryInsert, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng Field",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "Field",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Cấu hình ánh xạ dữ liệu sổ nhật ký chưa đầy đủ trường dữ liệu!", false, 0, 0, 0, 0);
            }
        }

        public async Task<TemplateApi<GeneralJournalsDraftDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(GeneralJournalsDraftQueries.QueryDelete, new { Ids = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng GeneralJournalsDraft",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "GeneralJournalsDraft",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<GeneralJournalsDraftDTO>> UpdateAsync(GeneralJournalsDraftDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var exist = await connection.QueryFirstOrDefaultAsync<GeneralJournalsDraft>(GeneralJournalsDraftQueries.QueryGetListById, new { Id = model.Id }, tran);

                if (exist == null)
                {
                    tran.Rollback();
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Không tìm thấy sổ nhật ký!", false, 0, 0, 0, 0);
                }
                else if (exist.Status == 2)
                {
                    tran.Rollback();
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu này đã được gửi đi nên không thể chỉnh sửa!", false, 0, 0, 0, 0);
                }

                await connection.ExecuteAsync(GeneralJournalsDraftQueries.QueryUpdate, model, tran);
                await connection.ExecuteAsync(GeneralJournalsDraftQueries.QueryUpdateDetails, new { Id = model.Id, KhId = model.KhId }, tran);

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
                return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<GeneralJournalsDraftDTO>> UpdateByTableNewAsync(GeneralJournalsDraftDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var exist = await connection.QueryFirstOrDefaultAsync(GeneralJournalsDraftQueries.QueryGetListByIdTableNew, new { IdTableNew = model.IdTableNew }, tran);
                if (exist == null)
                {
                    tran.Rollback();
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Không tìm thấy danh mục!", false, 0, 0, 0, 0);
                }

                await connection.ExecuteAsync(GeneralJournalsDraftQueries.QueryUpdateByIdTableNew, model, tran);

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
                return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<GeneralJournalsDraftDTO>> InsertMappingData(Guid idGeneralJournalsDraft, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var generalJournal = await connection.QueryFirstOrDefaultAsync<GeneralJournalDTO>(GeneralJournalsDraftQueries.QueryGetListById, new { Id = idGeneralJournalsDraft }, tran);

                if (generalJournal == null)
                {
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Không tìm thấy dữ liệu!", false, 0, 0, 0, 0);
                }
                else if (generalJournal.DepartmentId == null)
                {
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu không có phòng ban, vui lòng kiểm tra lại!", false, 0, 0, 0, 0);
                }
                else if (string.IsNullOrEmpty(generalJournal.DocumentNo))
                {
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu không có số chứng từ, vui lòng kiểm tra lại!", false, 0, 0, 0, 0);
                }
                else if (generalJournal.TotalAmount <= 0)
                {
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu không có tổng tiền hoặc tổng tiền bằng 0, vui lòng kiểm tra lại!", false, 0, 0, 0, 0);
                }
                else if (!generalJournal.Vatpercent.HasValue)
                {
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu không có phần trăm VAT, vui lòng kiểm tra lại!", false, 0, 0, 0, 0);
                }
                else if (generalJournal.KhId == null || generalJournal.KhId.Value == Guid.Empty)
                {
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu không có mã dữ lệu, vui lòng kiểm tra lại!", false, 0, 0, 0, 0);
                }

                generalJournal.IsDeleted = false;



                decimal totalAmount = 0;

                var generalJournalsDetail = (await connection.QueryAsync<GeneralJournalDraftDetails>(GeneralJournalDraftDetailsQueries.QueryGetListByIdGeneralJournalId, new { GeneralJournalId = idGeneralJournalsDraft }, tran)).ToList();

                foreach (var item in generalJournalsDetail)
                {
                    item.IsDeleted = false;
                    item.KhId = generalJournal.KhId;
                    item.DepartmentId = generalJournal.DepartmentId;

                    if (!item.DebitAccountId.HasValue)
                    {
                        return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu chi tiết nhật ký chung không có tài khoản nợ, vui lòng kiểm tra lại!", false, 0, 0, 0, 0);
                    }
                    else if (!item.CreditAccountId.HasValue)
                    {
                        return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu chi tiết nhật ký chung Dữ liệu không có tài khoản có, vui lòng kiểm tra lại!", false, 0, 0, 0, 0);
                    }
                    else if (string.IsNullOrEmpty(item.DocumentNo))
                    {
                        return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu chi tiết nhật ký chung Dữ liệu không có số chứng từ, vui lòng kiểm tra lại!", false, 0, 0, 0, 0);
                    }
                    else if (item.Amount <= 0)
                    {
                        return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Dữ liệu chi tiết nhật ký chung Dữ liệu không có tổng tiền hoặc tổng tiền bằng 0, vui lòng kiểm tra lại!", false, 0, 0, 0, 0);
                    }

                    await _auditService.SetAuditFields(item, idUserCurrent, true);

                    await connection.ExecuteAsync(GeneralJournalDetailQueries.QueryInsert, item, tran);

                    totalAmount += item.Amount;
                }

                generalJournal.TotalAmount = totalAmount;

                await _auditService.SetAuditFields(generalJournal, idUserCurrent, false);

                await connection.ExecuteAsync(GeneralJournalSqlQueries.QueryInsert, generalJournal, tran);

                await connection.ExecuteAsync(GeneralJournalsDraftQueries.QueryUpdateByStatusById, new { Id = idGeneralJournalsDraft }, tran);

                tran.Commit();

                return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Xác nhận xử lý dữ liệu nhật ký chung thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<GeneralJournalsDraftDTO>> InsertAndUpdateAsync(GeneralJournalsDraftRequestAdd model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                GeneralJournalsDraftDTO journal = new GeneralJournalsDraftDTO();

                if (model.IsEdit == true)
                {
                    journal = await connection.QueryFirstOrDefaultAsync<GeneralJournalsDraftDTO>(GeneralJournalsDraftQueries.QueryGetListById, new { Id = model.Id }, tran);

                    if (journal == null)
                    {
                        throw new Exception("Dữ liệu không tồn tại hoặc đã bị xóa!");
                    }

                    if (await IsDuplicateDocumentNoAsync(connection, model.DocumentNo, journal.Id, tran))
                    {
                        throw new Exception("Số chứng từ đã tồn tại");
                    }

                    var result1 = await connection.ExecuteScalarAsync<int?>(@"SELECT TOP 1 1 FROM Termlock WHERE IsLock = 1 AND @date BETWEEN FromDate AND ToDate", new { date = model.DateOfPeriod }, tran);

                    if (result1.HasValue)
                    {
                        throw new Exception("Kỳ này đã bị khóa không thể nhập ngày trong kỳ này");
                    }

                    journal.DocumentNo = model.DocumentNo;
                    journal.DocumentDate = model.DocumentDate;
                    journal.DateOfPeriod = model.DateOfPeriod;
                    journal.VATPercent = model.Vatpercent;
                    journal.KhId = model.KhId;
                    journal.Description = model.Description;
                    journal.GeneralJournalDraftrDetails = model.GeneralJournalDraftrDetails;

                    await _auditService.SetAuditFields(journal, idUserCurrent, false);
                }
                else
                {
                    journal = model.Adapt<GeneralJournalsDraftDTO>();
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
                else if (journal.GeneralJournalDraftrDetails.Count == 0)
                {
                    throw new Exception("Chi tiết nhật ký chung không được để trống!");
                }

                var sql = @"SELECT TOP 1 1 FROM Termlock WHERE IsLock = 1 AND @date BETWEEN FromDate AND ToDate";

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

                foreach (var item in model.GeneralJournalDraftrDetails)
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


                await connection.ExecuteAsync("DELETE FROM GeneralJournalDraftDetails WHERE GeneralJournalId = @Id", new { Id = journal.Id }, tran);

                await connection.ExecuteAsync("DELETE FROM GeneralJournalsDraft WHERE Id = @Id", new { Id = journal.Id }, tran);

                await connection.ExecuteAsync(GeneralJournalsDraftQueries.QueryInsert, journal, tran);

                foreach (var item in model.GeneralJournalDraftrDetails)
                {
                    item.Id = Guid.NewGuid();
                    item.GeneralJournalId = journal.Id;
                    item.DepartmentId = user.UnitId;

                    await _auditService.SetAuditFields(item, idUserCurrent, true);

                    await connection.ExecuteAsync(GeneralJournalDraftDetailsQueries.QueryInsert, item, tran);
                }

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng GeneralJournalsDraft",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "GeneralJournalsDraft",
                    IsSuccess = true,
                    WithId = journal.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();

                if (model.IsEdit == true)
                {
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Chỉnh sửa dữ liệu thành công !", true, 0, 0, 0, 0);
                }
                else
                {
                    return new TemplateApi<GeneralJournalsDraftDTO>(null, null, "Thêm mới dữ liệu thành công !", true, 0, 0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                return new TemplateApi<GeneralJournalsDraftDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }
        private async Task<bool> IsDuplicateDocumentNoAsync(IDbConnection connection, string documentNo, Guid? id = null, IDbTransaction? transaction = null)
        {
            var count = await connection.ExecuteScalarAsync<int>(
                GeneralJournalsDraftQueries.QueryCheckDuplicateDocumentNo,
                new { DocumentNo = documentNo, Id = id },
                transaction
            );

            return count > 0;
        }
    }
}
