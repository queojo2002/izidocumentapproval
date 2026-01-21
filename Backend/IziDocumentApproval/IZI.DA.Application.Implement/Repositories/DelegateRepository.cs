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
using Delegate = IZI.DA.Domain.Core.Entities.Delegate;

namespace IZI.DA.Application.Implement.Repositories
{
    public class DelegateRepository : IDelegateRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;

        #endregion

        #region ===[ Constructor ]=================================================================

        public DelegateRepository(IConfiguration configuration, IAuditService auditService)
        {
            _configuration = configuration;
            _auditService = auditService;
        }

        #endregion

        #region ===[ Exists ]======================================================================

        public async Task<bool> ExistsAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DBConnection"));

            var count = await connection.ExecuteScalarAsync<int>(
                DelegateSqlQueries.QueryGetById,
                new { Id = id });

            return count > 0;
        }

        #endregion

        #region ===[ Get ]==========================================================================

        public async Task<TemplateApi<DelegateDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DBConnection"));

            var data = (await connection.QueryAsync<Delegate>(
                DelegateSqlQueries.QueryGetAll))
                .ToList();

            return new Pagination().HandleGetAllRespond(
                pageNumber,
                pageSize,
                data.Select(x => x.Adapt<DelegateDTO>()),
                data.Count);
        }
        public Task<TemplateApi<DelegateDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Lấy các ủy quyền đang hiệu lực
        /// </summary>
        public async Task<TemplateApi<DelegateDTO>> GetListDelegateByUserId(Guid userId)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DBConnection"));


            var data = (await connection.QueryAsync<Delegate>(
                DelegateSqlQueries.QueryGetByFromUser,
                new { FromUserId = userId }))
                .ToList();

            return new Pagination().HandleGetAllRespond(0, 0,
                data.Select(u => u.Adapt<DelegateDTO>()),
                data.Count);
        }

        public async Task<TemplateApi<DelegateDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DBConnection"));

            var entity = await connection.QueryFirstOrDefaultAsync<Delegate>(
                DelegateSqlQueries.QueryGetById,
                new { Id = id });

            if (entity == null)
                return new TemplateApi<DelegateDTO>(
                    null, null, "Không tìm thấy dữ liệu", false, 0, 0, 0, 0);

            return new TemplateApi<DelegateDTO>(
                entity.Adapt<DelegateDTO>(), null, null, true, 0, 0, 0, 0);
        }

        #endregion

        #region ===[ Insert ]=======================================================================

        public async Task<TemplateApi<DelegateDTO>> InsertAsync(
            DelegateDTO model,
            Guid idUserCurrent,
            string fullName)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DBConnection"));

            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                model.Created = DateTimeOffset.Now;
                model.CreatedById = idUserCurrent;
                model.CreatedByFullName = fullName;

                await _auditService.SetAuditFields(model, idUserCurrent, true);

                await connection.ExecuteAsync(
                    DelegateSqlQueries.QueryInsert,
                    model,
                    tran);

                var diary = new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới ủy quyền",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "UserDelegation",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(
                    DiarySqlQueries.QuerySaveDiary,
                    diary,
                    tran);

                tran.Commit();
                return new TemplateApi<DelegateDTO>(
                    null, null, "Thêm mới thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<DelegateDTO>(
                    null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }

        #endregion

        #region ===[ Update ]=======================================================================

        public async Task<TemplateApi<DelegateDTO>> UpdateAsync(
            DelegateDTO model,
            Guid idUserCurrent,
            string fullName)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DBConnection"));

            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var entity = await connection.QueryFirstOrDefaultAsync<Delegate>(
                    DelegateSqlQueries.QueryGetById,
                    new { Id = model.Id },
                    tran);

                if (entity == null)
                    throw new Exception("CANNOT_FIND_DELEGATE");

                model.Modified = DateTimeOffset.Now;
                model.ModifiedById = idUserCurrent;
                model.ModifiedByFullName = fullName;

                await _auditService.SetAuditFields(model, idUserCurrent, false);

                await connection.ExecuteAsync(
                    DelegateSqlQueries.QueryUpdate,
                    model,
                    tran);

                tran.Commit();
                return new TemplateApi<DelegateDTO>(
                    null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<DelegateDTO>(
                    null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }

        #endregion

        #region ===[ Delete ]=======================================================================

        public async Task<TemplateApi<DelegateDTO>> RemoveListAsync(
            List<Guid> ids,
            Guid idUserCurrent,
            string fullName)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DBConnection"));

            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(
                    DelegateSqlQueries.QueryDeleteByIds,
                    new { Ids = ids },
                    tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa ủy quyền",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "UserDelegation",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(
                    DiarySqlQueries.QuerySaveDiary,
                    diaries,
                    tran);

                tran.Commit();
                return new TemplateApi<DelegateDTO>(
                    null, null, "Xóa thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<DelegateDTO>(
                    null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }

        #endregion
    }
}
