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

namespace IZI.DA.Application.Implement.Repositories
{
    public class TermLockRepository : ITermLockRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;

        #endregion

        #region ===[ Constructor ]=================================================================

        public TermLockRepository(IConfiguration configuration, IAuditService auditService)
        {
            this._configuration = configuration;
            _auditService = auditService;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<TermLockDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var App = (await connection.QueryAsync<TermLock>(TermLockSqlQueries.GetAllTermLocks))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                App.Select(u => u.Adapt<TermLockDTO>()),
                App.Count);
        }

        public Task<TemplateApi<TermLockDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<TermLockDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<TermLockDTO>> InsertAsync(TermLockDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                model.IsDeleted = false;
                await _auditService.SetAuditFields(model, idUserCurrent, true);

                var overlapSql = @"
                        SELECT TOP 1 1
                        FROM Termlock
                        WHERE IsDeleted = 0
                        AND (FromDate <= @toDate AND ToDate >= @fromDate)";

                var isOverlap = await connection.ExecuteScalarAsync<int?>(overlapSql,
                    new { fromDate = model.FromDate, toDate = model.ToDate }, tran);

                if (isOverlap.HasValue)
                {
                    return new TemplateApi<TermLockDTO>(null, null, "Khoảng thời gian của kỳ này bị trùng với kỳ khác, vui lòng chọn lại!", false, 0, 0, 0, 0);
                }
                await connection.ExecuteAsync(TermLockSqlQueries.QueryInsertTermLock, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng TermLocks",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "TermLocks",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<TermLockDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }



        public async Task<TemplateApi<TermLockDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(TermLockSqlQueries.QueryDeleteTermLock, new { Ids = ids }, tran);

                var diaries = ids.Select(item => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng TermLocks",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "TermLocks",
                    IsSuccess = true,
                    WithId = item
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);




                tran.Commit();
                return new TemplateApi<TermLockDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<TermLockDTO>> UpdateAsync(TermLockDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await _auditService.SetAuditFields(model, idUserCurrent, false);

                var overlapSql = @"
                    SELECT TOP 1 1
                    FROM Termlock
                    WHERE IsDeleted = 0
                      AND (FromDate <= @toDate AND ToDate >= @fromDate)
                      AND Id <> @Id";

                var isOverlap = await connection.ExecuteScalarAsync<int?>(overlapSql,
                    new { fromDate = model.FromDate, toDate = model.ToDate, model.Id }, tran);

                if (isOverlap.HasValue)
                {
                    return new TemplateApi<TermLockDTO>(null, null, "Khoảng thời gian của kỳ này bị trùng với kỳ khác, vui lòng chọn lại!", false, 0, 0, 0, 0);
                }

                await connection.ExecuteAsync(TermLockSqlQueries.QueryUpdateTermLock, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng TermLocks",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "TermLocks",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<TermLockDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
