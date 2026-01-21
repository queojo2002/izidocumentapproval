using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
namespace IZI.DA.Application.Implement.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly ITaskManagementRepository _taskManagementRepository;
        private readonly IDocumentsIncomingTextRepository _documentsIncomingTextRepository;
        private readonly IDocumentsOutgoingTextRepository _documentsOutgoingTextRepository;
        private readonly IDocumentsInternalTextRepository _documentsInternalTextRepository;
        #endregion

        #region ===[ Constructor ]=================================================================

        public NotificationRepository(IConfiguration configuration, ITaskManagementRepository taskManagementRepository, IDocumentsIncomingTextRepository documentsIncomingTextRepository, IDocumentsOutgoingTextRepository documentsOutgoingTextRepository, IDocumentsInternalTextRepository documentsInternalTextRepository)
        {
            _configuration = configuration;
            _taskManagementRepository = taskManagementRepository;
            _documentsIncomingTextRepository = documentsIncomingTextRepository;
            _documentsOutgoingTextRepository = documentsOutgoingTextRepository;
            _documentsInternalTextRepository = documentsInternalTextRepository;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<NotificationDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var notifications = (await connection.QueryAsync<Notification>(NotificationSqlQueries.AllNotification)).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            notifications.Select(u => u.Adapt<NotificationDTO>()),
            notifications.Count);
        }

        public async Task<TemplateApi<NotificationDTO>> GetAll(Guid userId, int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var notifications = (await connection.QueryAsync<NotificationDTO>(NotificationSqlQueries.GetNotificationByUserId, new { UserId = userId })).ToList();

            foreach (var notification in notifications)
            {
                if (notification.TaskManagementId.HasValue)
                {
                    var taskManagement = await _taskManagementRepository.GetByIdAsync(notification.TaskManagementId.Value);

                    if (taskManagement.Payload != null)
                    {
                        notification.TaskManagement = taskManagement.Payload;
                    }
                }
                else if (notification.DocumentIncomingTextId.HasValue)
                {
                    var documentIncomingText = await _documentsIncomingTextRepository.GetByIdAsync(notification.DocumentIncomingTextId.Value);
                    if (documentIncomingText.Payload != null)
                    {
                        notification.DocumentsIncomingText = documentIncomingText.Payload;
                    }
                }
                else if (notification.DocumentOutgoingTextId.HasValue)
                {
                    var documentOutgoingText = await _documentsOutgoingTextRepository.GetByIdAsync(notification.DocumentOutgoingTextId.Value);
                    if (documentOutgoingText.Payload != null)
                    {
                        notification.DocumentsOutgoingText = documentOutgoingText.Payload;
                    }
                }
                else if (notification.DocumentInternalTextId.HasValue)
                {
                    var documentInternalText = await _documentsInternalTextRepository.GetByIdAsync(notification.DocumentInternalTextId.Value);
                    if (documentInternalText.Payload != null)
                    {
                        notification.DocumentsInternalText = documentInternalText.Payload;
                    }
                }
                else if (notification.AppId.HasValue && notification.ItemId.HasValue)
                {
                    var app = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = notification.AppId.Value });

                    if (app != null && !string.IsNullOrEmpty(app.AppCode))
                    {
                        notification.StatusActionApp = await connection.QueryFirstOrDefaultAsync<int>($@"SELECT Status FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = notification.ItemId.Value });
                    }
                }
            }

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, notifications.Select(u => u.Adapt<NotificationDTO>()), notifications.Count);
        }

        public async Task<TemplateApi<NotificationDTO>> GetAGetNotificationByIdll(Guid userId, int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var notifications = (await connection.QueryAsync<Notification>(NotificationSqlQueries.GetNotificationByUserId, new { UserId = userId })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                notifications.Select(u => u.Adapt<NotificationDTO>()),
                notifications.Count);
        }
        public Task<TemplateApi<NotificationDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<NotificationDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var workflowTemplate = await connection.QueryFirstOrDefaultAsync<Notification>(
            NotificationSqlQueries.GetNotificationById, new { Id = id });

            var result = workflowTemplate.Adapt<NotificationDTO>();

            return new Pagination().HandleGetByIdRespond(result);
        }

        public async Task<TemplateApi<NotificationDTO>> InsertAsync(NotificationDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng Notification",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "Notification",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<NotificationDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<NotificationDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(NotificationSqlQueries.QueryRemoveListNotification, new { Ids = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng Notification",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "Notification",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();

                return new TemplateApi<NotificationDTO>(null, null, "Xóa thông báo thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<NotificationDTO>> UpdateAsync(NotificationDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var notification = model.Adapt<NotificationDTO>();

                await connection.ExecuteAsync(NotificationSqlQueries.QueryUpdateNotification, notification, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã đọc thông báo trong bảng Notification",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "Notification",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();

                return new TemplateApi<NotificationDTO>(new NotificationDTO(), null, null, true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<NotificationDTO>> RemoveListByUserId(Guid userId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(NotificationSqlQueries.QueryRemoveAllNotificationByUserId, new { UserId = userId }, tran);

                tran.Commit();

                return new TemplateApi<NotificationDTO>(null, null, "Xóa thông báo thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<NotificationDTO>> UpdateSeenAllByUserId(Guid userId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(NotificationSqlQueries.QueryUpdateSeenAllNotificationByUserId, new { UserId = userId }, tran);

                tran.Commit();

                return new TemplateApi<NotificationDTO>(new NotificationDTO(), null, null, true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
