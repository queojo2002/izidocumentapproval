using Dapper;
using DPD.HR.Application.Queries.Queries;
using DPD.HumanResources.Interface.Interfaces;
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
    public class AppForwardingRepository : IAppForwardingRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;
        private readonly IWorkFlowRepository _workFlowRepository;

        #endregion

        #region ===[ Constructor ]=================================================================

        public AppForwardingRepository(IConfiguration configuration, IAuditService auditService, IWorkFlowRepository workFlowRepository)
        {
            this._configuration = configuration;
            this._auditService = auditService;
            this._workFlowRepository = workFlowRepository;

        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<AppForwardingDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<AppForwarding>(AppForwardingQueries.QueryGetAll)).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<AppForwardingDTO>()), datas.Count);
        }
        public async Task<TemplateApi<AppForwarding>> GetAllByAppIdAsync(int pageNumber, int pageSize, Guid appId, Guid idTableNew)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<AppForwarding>(AppForwardingQueries.QueryGetByAppId, new { AppId = appId, IdTableNew = idTableNew })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<AppForwarding>()), datas.Count);
        }

        public Task<TemplateApi<AppForwardingDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Guid>> GetAllListUserAllowAsync(Guid userId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<AppForwarding>(AppForwardingQueries.QueryGetByToUserId, new { ToUserId = userId })).ToList();

            return datas.Select(e => e.ToUserId).Distinct().ToList();
        }

        public Task<TemplateApi<AppForwardingDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<AppForwardingDTO>> InsertAsync(AppForwardingDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                var workflowIntance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = model.IdTableNew }, tran);
                if (workflowIntance == null)
                {
                    return new TemplateApi<AppForwardingDTO>(null, null, "Không thể thêm người theo dõi vì đây là bản nháp!", false, 0, 0, 0, 0);
                }
                model.Id = Guid.NewGuid();
                if (model == null || model.ToUserId == null)
                    return new TemplateApi<AppForwardingDTO>(null, null, "Vui lòng chọn người theo dõi!", false, 0, 0, 0, 0);
                var isCheckUser = await connection.ExecuteScalarAsync<int>(AppForwardingQueries.QueryCheckUser, new { IdTableNew = model.IdTableNew, UserId = idUserCurrent }, tran);
                if (isCheckUser > 0)
                    throw new Exception("Người này không tồn tại trong danh sách người theo dõi nên không được thêm mới. Vui lòng kiểm tra lại!");
                foreach (var item in model.ToUserId)
                {
                    var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = item }, tran);

                    if (model.FromUserId == item)
                    {
                        throw new Exception("Người tạo và người theo dõi không được trùng nhau!");
                    }
                    var isDuplicate = await connection.ExecuteScalarAsync<int>(AppForwardingQueries.QueryIsDuplicate, new { AppId = model.AppId, FromUserId = model.FromUserId, ToUserId = item }, tran);

                    if (isDuplicate > 0)
                        throw new Exception("Hai người này đã được thêm vào trước đó. Vui lòng kiểm tra lại!");
                    var isDuplicateReceiver = await connection.ExecuteScalarAsync<int>(AppForwardingQueries.QueryCheckUserHasReceivedAppBefore, new { AppId = model.AppId, UserId = item }, tran);

                    if (isDuplicateReceiver > 0)
                        throw new Exception($@"Người dùng {user.FullName} đã được thêm vào người theo dõi rồi!");
                    var newForward = new AppForwarding
                    {
                        Id = Guid.NewGuid(),
                        AppId = model.AppId,
                        FromUserId = idUserCurrent,
                        ToUserId = item,
                        Created = DateTimeOffset.Now,
                        CreatedById = model.CreatedById,
                        CreatedBy = model.CreatedBy,
                        CreatedByFullName = model.CreatedByFullName,
                        Type = model.Type,
                        IdTableNew = model.IdTableNew
                    };

                    await connection.ExecuteAsync(AppForwardingQueries.QueryInsert, newForward, tran);
                    var log = new AppForWardingLogDTO()
                    {
                        Id = Guid.NewGuid(),
                        Action = $@"{fullName} đã thêm {user.FullName} vào danh sách người theo dõi.",
                        ItemId = model.IdTableNew,
                        CreatedAt = DateTime.Now,
                        UserId = idUserCurrent,
                        UserName = fullName,
                    };
                    await connection.ExecuteAsync(AppForWardingLogQueries.InsertLog, log, tran);
                }

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng AppForwarding",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "AppForwarding",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<AppForwardingDTO>(null, null, "Thêm mới thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<AppForwardingDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }

        public async Task<TemplateApi<AppForwardingDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {

                foreach (var i in ids)
                {
                    var appForWarding = await connection.QueryFirstOrDefaultAsync<AppForwarding>(AppForwardingQueries.QueryGetById, new { Id = i }, transaction: tran);
                    var userDelete = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = appForWarding.ToUserId }, transaction: tran);
                    var log = new AppForWardingLogDTO()
                    {
                        Id = Guid.NewGuid(),
                        Action = $@"{fullName} đã xóa {userDelete.FullName} ra khỏi danh sách người theo dõi.",
                        ItemId = appForWarding.IdTableNew,
                        CreatedAt = DateTime.Now,
                        UserId = idUserCurrent,
                        UserName = fullName,
                    };
                    await connection.ExecuteAsync(AppForWardingLogQueries.InsertLog, log, tran);
                    await connection.ExecuteAsync(AppForwardingQueries.QueryDelete, new { Id = ids }, tran);
                }


                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng AppForwarding",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "AppForwarding",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<AppForwardingDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public Task<TemplateApi<AppForwardingDTO>> UpdateAsync(AppForwardingDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }
    }
}
