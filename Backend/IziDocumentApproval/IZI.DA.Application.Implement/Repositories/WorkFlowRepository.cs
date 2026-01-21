using Dapper;
using DPD.HR.Application.Queries.Queries;
using DPD.HumanResources.Interface.Interfaces;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Dto.DTOs.Task;
using IZI.DA.Application.Implement.Hubs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Constans;
using Mapster;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Dynamic;
using System.Text.Json;
using System.Threading.Channels;

namespace DPD.HR.Application.Implement.Repositories;

public class WorkFlowRepository : IWorkFlowRepository
{

    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;
    private readonly IEmailTemplateRepository _emailTemplateRepository;
    private readonly string HOST_URL = string.Empty;
    private readonly string VAN_BAN_DEN_URL = string.Empty;
    private readonly string VAN_BAN_DI_URL = string.Empty;
    private readonly string VAN_BAN_NOI_BO_URL = string.Empty;



    public WorkFlowRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService, IEmailTemplateRepository emailTemplateRepository, IHubContext<NotificationHub> hubContext)
    {
        _configuration = configuration;
        _channel = channel;
        _hubContext = hubContext;
        _referenceService = referenceService;
        _auditService = auditService;
        _emailTemplateRepository = emailTemplateRepository;
        HOST_URL = _configuration["Host"]!;
        VAN_BAN_DEN_URL = _configuration["VAN_BAN_DEN"]!;
        VAN_BAN_DI_URL = _configuration["VAN_BAN_DI"]!;
        VAN_BAN_NOI_BO_URL = _configuration["VAN_BAN_NOI_BO"]!;
    }

    public async Task<TemplateApi<ValidApproversDTO>> GetValidApproversAsync(Guid itemId, Guid appId, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var instance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId }, tran);

            if (instance == null || instance.CurrentStepId == Guid.Empty)
            {
                var workflowApp = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = appId }, tran);

                if (workflowApp == null)
                {
                    throw new Exception("Ứng dụng không tồn tại quy trình!");
                }

                var template = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = workflowApp.TemplateId }, tran);

                if (template == null)
                {
                    throw new Exception("Mẫu quy trình không tồn tại!");
                }
                if (template.Freedom)
                {
                    return new Pagination().HandleGetByIdRespond(
                    new ValidApproversDTO());
                }

                var step = (await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = template.Id }, tran));

                if (step == null)
                {
                    throw new Exception("Quy trình chưa có bước nào!");
                }

                List<User> listUser = new List<User>();

                switch (step.Status)
                {
                    case StatusConst.WORKFLOWSTEP.ALL_USER:
                        listUser = (await connection.QueryAsync<User>(UserSqlQueries.AllUser, transaction: tran)).ToList();
                        break;
                    case StatusConst.WORKFLOWSTEP.UNIT:
                        listUser = (await connection.QueryAsync<User>(UserSqlQueries.GetListUserByIdUnit, new { DepartmentId = step.UnitAssignId }, transaction: tran)).ToList();
                        break;
                    case StatusConst.WORKFLOWSTEP.ROLE:
                        listUser = (await connection.QueryAsync<User>(UserSqlQueries.GetListUserByRoleId, new { IdRole = step.RoleAssignId }, transaction: tran)).ToList();
                        break;
                    case StatusConst.WORKFLOWSTEP.USER:
                        var user = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = step.UserAssignId }, transaction: tran));

                        if (user != null)
                        {
                            listUser.Add(user);
                        }
                        break;
                    case StatusConst.WORKFLOWSTEP.UNIT_AND_ROLE:
                        listUser = (await connection.QueryAsync<User>(UserSqlQueries.GetListUserByRoleIdAndUserId, new { IdRole = step.RoleAssignId, DepartmentId = step.UnitAssignId }, transaction: tran)).ToList();
                        break;
                    default:
                        throw new Exception($"Trạng thái bước không hợp lệ");
                }

                return new Pagination().HandleGetByIdRespond(
                    new ValidApproversDTO()
                    {
                        WorkflowStep = step.Adapt<WorkflowStepDTO>(),
                        Users = listUser.Select(u => u.Adapt<UserDTO>()).ToList(),
                        IsLastStep = false,
                        TypeApprover = step.Status
                    });
            }

            var currentStep = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByIdWorkflowStep, new { Id = instance.CurrentStepId }, transaction: tran);

            if (currentStep == null)
            {
                throw new Exception("Bước hiện tại của dữ liệu này không tồn tại!");
            }

            var nextStep = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateIdAndStepOrder, new { TemplateId = instance.TemplateId, StepOrder = currentStep.StepOrder + 1 }, transaction: tran);

            if (nextStep == null)
            {
                return new Pagination().HandleGetByIdRespond(
                    new ValidApproversDTO()
                    {
                        WorkflowStep = currentStep.Adapt<WorkflowStepDTO>(),
                        Users = new List<UserDTO>(),
                        IsLastStep = true,
                        TypeApprover = 0
                    });
            }

            List<User> validUsers = new();

            switch (nextStep.Status)
            {
                case StatusConst.WORKFLOWSTEP.ALL_USER:
                    validUsers = (await connection.QueryAsync<User>(UserSqlQueries.AllUser, transaction: tran)).ToList();
                    break;
                case StatusConst.WORKFLOWSTEP.UNIT:
                    validUsers = (await connection.QueryAsync<User>(UserSqlQueries.GetListUserByIdUnit, new { DepartmentId = nextStep.UnitAssignId }, transaction: tran)).ToList();
                    break;
                case StatusConst.WORKFLOWSTEP.ROLE:
                    validUsers = (await connection.QueryAsync<User>(UserSqlQueries.GetListUserByRoleId, new { IdRole = nextStep.RoleAssignId }, transaction: tran)).ToList();
                    break;
                case StatusConst.WORKFLOWSTEP.USER:
                    var user = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = nextStep.UserAssignId }, transaction: tran));

                    if (user != null)
                    {
                        validUsers.Add(user);
                    }
                    break;
                case StatusConst.WORKFLOWSTEP.UNIT_AND_ROLE:
                    validUsers = (await connection.QueryAsync<User>(UserSqlQueries.GetListUserByRoleIdAndUserId, new { IdRole = nextStep.RoleAssignId, DepartmentId = nextStep.UnitAssignId }, transaction: tran)).ToList();
                    break;
                default:
                    throw new Exception($"Trạng thái bước không hợp lệ");
            }

            return new Pagination().HandleGetByIdRespond(
                     new ValidApproversDTO()
                     {
                         WorkflowStep = nextStep.Adapt<WorkflowStepDTO>(),
                         Users = validUsers.Select(u => u.Adapt<UserDTO>()).ToList(),
                         IsLastStep = false,
                         TypeApprover = nextStep.Status
                     });

        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<ValidApproversDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<WorkflowInstancesDTO>> InsertStepWorkFlowOfApp(IDbConnection connection, IDbTransaction tran, Guid appId, Guid itemId, Guid idUserCurrent, Guid templateId, Guid userIdApprove, string message)
    {
        try
        {
            var workflowIntance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId }, tran);

            if (workflowIntance != null)
            {
                throw new Exception("Dòng dữ liệu này đã tồn tại trong quy trình!");
            }

            var template = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = templateId }, tran);

            if (template == null)
            {
                throw new Exception("Quy trình không tồn tại!");
            }

            WorkflowStep? firstStep = null;



            var user = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userIdApprove }, transaction: tran));

            if (user == null)
            {
                throw new Exception("Không tìm thấy người duyệt được chọn. Vui lòng kiểm tra lại!");
            }

            if (!template.Freedom)
            {
                firstStep = (await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = template.Id }, tran));

                if (firstStep == null)
                {
                    throw new Exception($"Không tồn tại bước đầu tiên trong quy trình.");
                }

                var nextUserListUnit = (await connection.QueryAsync<Unit>(UserSqlQueries.GetUserUnitByUserId, new { UserId = userIdApprove }, transaction: tran));

                if (firstStep.Status == StatusConst.WORKFLOWSTEP.UNIT && !nextUserListUnit.Any(e => e.Id == firstStep.UnitAssignId))
                {
                    throw new Exception($"Người duyệt {user.FullName} không thuộc đơn vị được phân công phê duyệt ở bước này.");
                }
                else if (firstStep.Status == StatusConst.WORKFLOWSTEP.ROLE)
                {
                    var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = user.Id }, tran)).ToList();

                    if (!roles.Any(e => e.Id == firstStep.RoleAssignId))
                    {
                        throw new Exception($"Người duyệt {user.FullName} không có vai trò phù hợp để phê duyệt ở bước này.");
                    }
                }
                else if (firstStep.Status == StatusConst.WORKFLOWSTEP.USER && user.Id != firstStep.UserAssignId)
                {
                    throw new Exception($"Người duyệt {user.FullName} không nằm trong danh sách người được chỉ định cho bước phê duyệt này.");
                }
                else if (firstStep.Status == StatusConst.WORKFLOWSTEP.UNIT_AND_ROLE)
                {
                    var listUser = (await connection.QueryAsync<User>(UserSqlQueries.GetListUserByRoleIdAndUserId, new { IdRole = firstStep.RoleAssignId, DepartmentId = firstStep.UnitAssignId }, transaction: tran)).ToList();

                    if (!listUser.Any(e => e.Id == user.Id))
                    {
                        throw new Exception($"Người duyệt {user.FullName} không nằm trong danh sách người được chỉ định cho bước phê duyệt này.");
                    }
                }
            }



            var userCurrent = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran));

            var nextUser = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userIdApprove }, transaction: tran));

            if (nextUser == null || userCurrent == null)
            {
                throw new Exception("Không tìm thấy người duyệt hoặc người tạo được chọn. Vui lòng kiểm tra lại!");
            }


            WorkflowInstances workflowInstance = new WorkflowInstances()
            {
                Id = Guid.NewGuid(),
                CurrentStepId = template.Freedom ? Guid.Empty : firstStep.Id,
                TemplateId = templateId,
                ItemId = itemId,
                UserId = user.Id,
                AppId = appId,
                InstancesName = template.Freedom ? $"Chờ {user.FullName} phê duyệt" : firstStep.StepName,
                InstancesCode = null,
                Message = message,
                Round = 1,
                IsCompleted = false,
                IsTerminated = false,
                IsRequestToChange = false,
                IsAssignment = false,
                ApprovalDate = template.Freedom ? null : (firstStep.DueDays.HasValue ? DateTime.Now.AddDays(firstStep.DueDays.Value) : null)
            };

            _auditService.ApplyAuditFieldsFromUser(workflowInstance, userCurrent, true);

            await connection.ExecuteAsync(WorkflowInstancesSqlQueries.QueryInsert, workflowInstance, tran);

            WorkflowHistory workflowHistory = new WorkflowHistory()
            {
                Id = Guid.NewGuid(),
                WorkFlowInstanceId = workflowInstance.Id,
                CurrentStepId = Guid.Empty,
                UserAssignmentId = null,
                UserId = userCurrent.Id,
                AppId = workflowInstance.AppId,
                Action = "Bắt đầu quy trình",
                Note = "Từ " + userCurrent.FullName + " gửi đến " + nextUser.FullName,
                Message = message,
                Round = workflowInstance.Round,
                IsCompleted = workflowInstance.IsCompleted,
                IsTerminated = workflowInstance.IsTerminated,
                IsRequestToChange = workflowInstance.IsRequestToChange,
                IsAssignment = workflowInstance.IsAssignment,
            };

            _auditService.ApplyAuditFieldsFromUser(workflowHistory, userCurrent, true);

            await connection.ExecuteAsync(WorkflowHistorySqlQueries.QueryInsert, workflowHistory, tran);

            var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appId }, tran);

            if (app == null)
            {
                throw new Exception("Ứng dụng không tồn tại!");
            }

            var sourceName = app.AppName!;

            var queryBaseUrl = await connection.ExecuteScalarAsync<string>(@"SELECT m.Url FROM MenuApp ma JOIN Menus m ON ma.MenuId = m.Id WHERE ma.AppId = @AppId", new { AppId = app.Id }, tran);

            if (string.IsNullOrWhiteSpace(queryBaseUrl))
            {
                throw new Exception($"Không tìm thấy URL của ứng dụng {app.AppName} trong MenuApp!");
            }

            var baseUrl = $"{HOST_URL}/admin/app/{queryBaseUrl}";

            var dataDynamic = await connection.QueryFirstOrDefaultAsync<dynamic>($@"SELECT [ReferenceCode], [Title] FROM [{app.AppCode}] WHERE [Id] = @Id", new { Id = itemId }, tran);

            if (dataDynamic == null)
            {
                throw new Exception($"Không tìm thấy dữ liệu phiếu trong bảng {app.AppCode}!");
            }

            var referenceCode = dataDynamic.ReferenceCode ?? "N/A";

            var title = dataDynamic.Title ?? sourceName;


            var emailRecipients = new List<(string Email, string Subject, string Body)>();

            var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                templateCode: StatusConst.App.TEMPLATE_CODE_APPROVAL,
                receiverName: nextUser.FullName,
                senderName: userCurrent.FullName,
                itemCode: referenceCode,
                itemTitle: title,
                message: message,
                linkToSystem: baseUrl,
                appName: app.AppName);


            emailRecipients.Add((nextUser.Email, emailTemplate.Payload.Subject, emailTemplate.Payload.BodyHTML));

            foreach (var (Email, Subject, Body) in emailRecipients)
            {
                await _channel.Writer.WriteAsync(new EmailMessage
                {
                    To = Email,
                    Subject = Subject,
                    Body = Body
                });
            }

            await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
            {
                Id = Guid.NewGuid(),
                AppId = app.Id,
                ItemId = workflowInstance.ItemId,
                WorkflowInstanceId = workflowInstance.Id,
                UserId = nextUser.Id,
                SenderId = userCurrent.Id,
                Title = $"[{app.AppName}] - {title} - {referenceCode} - Cần phê duyệt",
                MainContent = $"Bạn có một phiếu {sourceName} (Mã: {referenceCode}) cần phê duyệt.",
                Url = baseUrl.Replace($"{HOST_URL}/", ""),
                IsRead = false,
                Status = StatusConst.App.ACTION_ITEM_SEEN_DETAIL,
                CreatedDate = DateTime.Now
            }, transaction: tran);

            await _hubContext.Clients.User(nextUser.Id.ToString()).SendAsync("NewNotification");

            await connection.QueryAsync(AppLogSqlQueries.QueryInsert, new AppLogDTO
            {
                Id = Guid.NewGuid(),
                AppId = app.Id,
                ItemId = itemId,
                ParentItemId = null,
                ReferenceCode = referenceCode,
                ParentReferenceCode = null,
                UserId = idUserCurrent,
                UserName = userCurrent.FullName,
                Action = StatusConst.AppLog.WORKFLOW,
                Description = $"{userCurrent.FullName} đã tạo mới và gửi phiếu có tiêu đề: ({title}) đến {nextUser.FullName} để phê duyệt.",
                UpdatedAt = DateTime.Now,
                CreatedAt = DateTime.Now,
            }, transaction: tran);


            Guid rootTaskId = Guid.Empty;

            rootTaskId = await CompleteTasksByTypeAsync(connection, tran, workflowInstance.ItemId, StatusConst.Task.TASKTYPE_TASKDRAFT, userCurrent);

            if (rootTaskId == Guid.Empty)
            {
                rootTaskId = await CreateRootTaskAsync(connection, tran, appId, itemId, title, referenceCode, userCurrent);

                Guid rootTaskInWorkFlow = await CreateWorkflowContainerTaskAsync(connection, tran, app.Id, itemId, rootTaskId, app.AppName ?? string.Empty, userCurrent);

                await CreateApprovalTaskAsync(connection, tran, itemId, rootTaskInWorkFlow, workflowInstance, firstStep, app, title, referenceCode, user, userCurrent, StatusConst.Task.TASKTYPE_TASKINWORKFLOW);
            }
            else
            {
                await CreateApprovalTaskAsync(connection, tran, itemId, rootTaskId, workflowInstance, firstStep, app, title, referenceCode, user, userCurrent, StatusConst.Task.TASKTYPE_TASKINWORKFLOW);
            }

            return new TemplateApi<WorkflowInstancesDTO>(null, null, "Thêm mới dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<TemplateApi<WorkflowInstancesDTO>> ResubmitWorkflowAsync(IDbConnection connection, IDbTransaction tran, Guid appId, Guid itemId, Guid idUserCurrent, Guid templateId, Guid userIdApprove, string message)
    {
        try
        {
            var workflowIntance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId }, tran);

            if (workflowIntance == null)
            {
                throw new Exception("Dòng dữ liệu này chưa tồn tại trong quy trình!");
            }
            else if (workflowIntance.IsRequestToChange == false)
            {
                throw new Exception("Dữ liệu này phải ở trạng thái đang yêu cầu thay đổi mới được chỉnh sửa trạng thái!");
            }

            var template = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = workflowIntance.TemplateId }, tran);

            if (template == null)
            {
                throw new Exception("Quy trình không tồn tại!");
            }

            WorkflowStep? firstStep = null;

            var nextUser = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userIdApprove }, transaction: tran));

            if (nextUser == null)
            {
                throw new Exception("Không tìm thấy người duyệt được chọn. Vui lòng kiểm tra lại!");
            }

            bool isFree = template.Freedom == true;

            if (!isFree)
            {
                firstStep = (await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = template.Id }, tran));

                if (firstStep == null)
                {
                    throw new Exception("Quy trình chưa có bước nào!");
                }

                var nextUserListUnit = (await connection.QueryAsync<Unit>(UserSqlQueries.GetUserUnitByUserId, new { UserId = userIdApprove }, transaction: tran));


                if (firstStep.Status == StatusConst.WORKFLOWSTEP.UNIT && !nextUserListUnit.Any(e => e.Id == firstStep.UnitAssignId))
                {
                    throw new Exception($"Người duyệt {nextUser.FullName} không thuộc đơn vị được phân công phê duyệt ở bước này.");
                }
                else if (firstStep.Status == StatusConst.WORKFLOWSTEP.ROLE)
                {
                    var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = nextUser.Id }, tran)).ToList();

                    if (!roles.Any(e => e.Id == firstStep.RoleAssignId))
                    {
                        throw new Exception($"Người duyệt {nextUser.FullName} không có vai trò phù hợp để phê duyệt ở bước này.");
                    }
                }
                else if (firstStep.Status == StatusConst.WORKFLOWSTEP.USER && nextUser.Id != firstStep.UserAssignId)
                {
                    throw new Exception($"Người duyệt {nextUser.FullName} không nằm trong danh sách người được chỉ định cho bước phê duyệt này.");
                }
                else if (firstStep.Status == StatusConst.WORKFLOWSTEP.UNIT_AND_ROLE)
                {
                    var listUser = (await connection.QueryAsync<User>(UserSqlQueries.GetListUserByRoleIdAndUserId, new { IdRole = firstStep.RoleAssignId, DepartmentId = firstStep.UnitAssignId }, transaction: tran)).ToList();

                    if (!listUser.Any(e => e.Id == nextUser.Id))
                    {
                        throw new Exception($"Người duyệt {nextUser.FullName} không nằm trong danh sách người được chỉ định cho bước phê duyệt này.");
                    }
                }
            }

            var userCurrent = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran));

            if (userCurrent == null)
            {
                throw new Exception("Phiên đăng nhập không hợp lệ. Vui lòng kiểm tra lại!");
            }

            WorkflowInstances workflowInstance = new WorkflowInstances()
            {
                Id = workflowIntance.Id,
                CurrentStepId = template.Freedom ? Guid.Empty : firstStep.Id,
                TemplateId = workflowIntance.TemplateId,
                ItemId = itemId,
                UserId = nextUser.Id,
                AppId = workflowIntance.AppId,
                InstancesName = template.Freedom ? $"Chờ {nextUser.FullName} phê duyệt" : firstStep.StepName,
                InstancesCode = null,
                Message = message,
                Round = workflowIntance.Round,
                IsCompleted = false,
                IsTerminated = false,
                IsRequestToChange = false,
                IsAssignment = false,
                ApprovalDate = template.Freedom ? null : firstStep.DueDays.HasValue ? DateTime.Now.AddDays(firstStep.DueDays.Value) : null
            };

            await _auditService.SetAuditFields(workflowInstance, idUserCurrent, true);

            await connection.ExecuteAsync(WorkflowInstancesSqlQueries.QueryUpdate, workflowInstance, tran);

            WorkflowHistory workflowHistory = new WorkflowHistory()
            {
                Id = Guid.NewGuid(),
                WorkFlowInstanceId = workflowInstance.Id,
                CurrentStepId = workflowInstance.CurrentStepId,
                UserAssignmentId = null,
                UserId = nextUser.Id,
                AppId = workflowInstance.AppId,
                Action = template.Freedom ? $"Gửi {nextUser.FullName} duyệt" : firstStep.StepName,
                Note = userCurrent.FullName + " đã thực hiện chỉnh sửa dữ liệu và gửi dữ liệu đi cho " + nextUser.FullName,
                Message = message,
                Round = workflowInstance.Round,
                IsCompleted = workflowInstance.IsCompleted,
                IsTerminated = workflowInstance.IsTerminated,
                IsRequestToChange = workflowInstance.IsRequestToChange,
                IsAssignment = workflowInstance.IsAssignment,
            };
            await _auditService.SetAuditFields(workflowHistory, idUserCurrent, true);

            await connection.ExecuteAsync(WorkflowHistorySqlQueries.QueryInsert, workflowHistory, tran);

            var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appId }, tran);

            if (app == null)
            {
                throw new Exception("Ứng dụng không tồn tại!");
            }

            var sourceName = app.AppName!;

            var queryBaseUrl = await connection.ExecuteScalarAsync<string>(@"SELECT m.Url FROM MenuApp ma JOIN Menus m ON ma.MenuId = m.Id WHERE ma.AppId = @AppId", new { AppId = app.Id }, tran);

            if (string.IsNullOrWhiteSpace(queryBaseUrl))
            {
                throw new Exception($"Không tìm thấy URL của ứng dụng {app.AppName} trong MenuApp!");
            }

            var baseUrl = $"{HOST_URL}/admin/app/{queryBaseUrl}";

            var dataDynamic = await connection.QueryFirstOrDefaultAsync<dynamic>($@"SELECT [ReferenceCode], [Title] FROM [{app.AppCode}] WHERE [Id] = @Id", new { Id = itemId }, tran);

            if (dataDynamic == null)
            {
                throw new Exception($"Không tìm thấy dữ liệu phiếu trong bảng {app.AppCode}!");
            }

            var referenceCode = dataDynamic.ReferenceCode ?? "N/A";

            var title = dataDynamic.Title ?? sourceName;

            var emailRecipients = new List<(string Email, string Subject, string Body)>();


            var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                templateCode: StatusConst.App.TEMPLATE_CODE_APPROVAL,
                receiverName: nextUser.FullName,
                senderName: userCurrent.FullName,
                itemCode: referenceCode,
                itemTitle: title,
                message: message,
                linkToSystem: baseUrl,
                appName: app.AppName);


            emailRecipients.Add((nextUser.Email, emailTemplate.Payload.Subject, emailTemplate.Payload.BodyHTML));


            foreach (var (Email, Subject, Body) in emailRecipients)
            {
                await _channel.Writer.WriteAsync(new EmailMessage
                {
                    To = Email,
                    Subject = Subject,
                    Body = Body
                });
            }

            await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
            {
                Id = Guid.NewGuid(),
                AppId = app.Id,
                ItemId = workflowInstance.ItemId,
                WorkflowInstanceId = workflowInstance.Id,
                UserId = nextUser.Id,
                SenderId = userCurrent.Id,
                Title = $"[{app.AppName}] - {title} - {referenceCode} - Cần phê duyệt",
                MainContent = $"Bạn có một phiếu {sourceName} (Mã: {referenceCode}) cần phê duyệt.",
                Url = baseUrl.Replace($"{HOST_URL}/", ""),
                IsRead = false,
                Status = StatusConst.App.ACTION_ITEM_SEEN_DETAIL,
                CreatedDate = DateTime.Now
            }, transaction: tran);

            await _hubContext.Clients.User(nextUser.Id.ToString()).SendAsync("NewNotification");

            await connection.QueryAsync(AppLogSqlQueries.QueryInsert, new AppLogDTO
            {
                Id = Guid.NewGuid(),
                AppId = app.Id,
                ItemId = itemId,
                ParentItemId = null,
                ReferenceCode = referenceCode,
                ParentReferenceCode = null,
                UserId = idUserCurrent,
                UserName = userCurrent.FullName,
                Action = StatusConst.AppLog.WORKFLOW,
                Description = $"{userCurrent.FullName} đã gửi duyệt lại phiếu ({title}) sau khi chỉnh sửa theo yêu cầu.",
                UpdatedAt = DateTime.Now,
                CreatedAt = DateTime.Now,
            }, transaction: tran);


            var getParentTaskId = (await connection.QueryFirstOrDefaultAsync<Guid?>(TaskManagementSqlQueries.QueryGetParentTaskIdByTaskTypeAndItemId, new { TaskType = StatusConst.Task.TASKTYPE_ROOTTASKWORKFLOW, ItemId = itemId }, transaction: tran));

            if (getParentTaskId.HasValue)
            {
                Guid parentTaskId = getParentTaskId.Value;

                await CreateApprovalTaskAsync(connection, tran, itemId, parentTaskId, workflowInstance, isFree ? null : firstStep, app, title, referenceCode, nextUser, userCurrent, StatusConst.Task.TASKTYPE_TASKINWORKFLOW);
            }

            return new TemplateApi<WorkflowInstancesDTO>(null, null, "Gửi duyệt lại dữ liệu quy trình thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<TemplateApi<WorkflowTemplateDTO>> UpdateStepWorkFlow(Guid appId, Guid itemId, Guid? userIdApprove, bool isTerminated, bool isRequestToChange, bool isAssignment, string message, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var instance = (await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId }, transaction: tran));


            var count = await connection.ExecuteScalarAsync<int>(DelegateSqlQueries.QueryGetDelegationOk, new
            {
                FromUserId = instance.UserId!.Value,
                ToUserId = idUserCurrent,
                AppId = appId
            }, tran);

            var user = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran));

            if (user == null)
            {
                throw new Exception("Người dùng không tồn tại trong hệ thống!");
            }

            var template = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = instance.TemplateId }, tran);

            if (template == null)
                throw new Exception("Không tìm thấy cấu hình quy trình!");

            bool isFree = template.Freedom == true;

            if (instance == null)
            {
                throw new Exception("Không tồn tại dữ liệu!");
            }
            else if (instance.IsTerminated == true || instance.IsCompleted == true)
            {
                throw new Exception("Dữ liệu này đã hoàn thành nên không thể thao tác!");
            }
            else if (instance.IsRequestToChange == true)
            {
                throw new Exception("Dữ liệu này đang được yêu cầu chỉnh sửa!");
            }
            else if (instance.UserId != idUserCurrent && count <= 0)
            {
                throw new Exception("Bạn không có quyền thao tác trên dữ liệu này!");
            }

            IEnumerable<WorkflowStep> steps = new List<WorkflowStep>();

            WorkflowStep? currentStep = null;

            if (!isFree)
            {
                steps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = instance.TemplateId }, tran));

                if (!template.Freedom && (steps == null || !steps.Any()))
                {
                    throw new Exception("Quy trình của phiếu này hiện tại chưa có bước nào!");
                }
                else if (steps.LastOrDefault() == null)
                {
                    throw new Exception("Quy trình của phiếu này hiện tại chưa có bước nào!");
                }

                currentStep = steps.Where(e => e.Id == instance.CurrentStepId).FirstOrDefault();

                if (currentStep == null)
                {
                    throw new Exception("Bước hiện tại của dữ liệu này không tồn tại!");
                }
            }


            var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appId }, tran);

            if (app == null)
            {
                throw new Exception("Ứng dụng không tồn tại!");
            }

            var sourceName = app.AppName!;

            var queryBaseUrl = await connection.ExecuteScalarAsync<string>(@"SELECT m.Url FROM MenuApp ma JOIN Menus m ON ma.MenuId = m.Id WHERE ma.AppId = @AppId", new { AppId = app.Id }, tran);

            if (string.IsNullOrWhiteSpace(queryBaseUrl))
            {
                throw new Exception($"Không tìm thấy URL của ứng dụng {app.AppName} trong MenuApp!");
            }

            var baseUrl = $"{HOST_URL}/admin/app/{queryBaseUrl}";

            var dataDynamic = await connection.QueryFirstOrDefaultAsync<dynamic>($@"SELECT [ReferenceCode], [Title] FROM [{app.AppCode}] WHERE [Id] = @Id", new { Id = itemId }, tran);

            if (dataDynamic == null)
            {
                throw new Exception($"Không tìm thấy dữ liệu phiếu trong bảng {app.AppCode}!");
            }

            var referenceCode = dataDynamic.ReferenceCode ?? "N/A";

            var title = dataDynamic.Title ?? sourceName;


            WorkflowHistory workflowHistory = new WorkflowHistory()
            {
                Id = Guid.NewGuid(),
                CurrentStepId = isFree ? Guid.Empty : currentStep.Id,
                WorkFlowInstanceId = instance.Id,
                UserAssignmentId = null,
                AppId = instance.AppId,
                Note = null,
                Message = message,
                UserId = idUserCurrent,
                Round = instance.Round
            };

            var emailRecipients = new List<(Guid ReceiverId, Guid SenderId, string Email, string Subject, string Body, string NotificationBody)>();

            var userCurrent = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran));

            if (userCurrent == null)
            {
                throw new Exception("Phiên đăng nhập không hợp lệ. Vui lòng kiểm tra lại!");
            }

            Guid parentTaskId = Guid.Empty;

            parentTaskId = await CompleteTasksByTypeAsync(connection, tran, instance.ItemId, StatusConst.Task.TASKTYPE_TASKDRAFT, userCurrent);

            if (parentTaskId == Guid.Empty)
            {
                parentTaskId = await CompleteTasksByTypeAsync(connection, tran, instance.ItemId, StatusConst.Task.TASKTYPE_TASKINWORKFLOW, userCurrent);
            }

            var creator = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = instance.CreatedById }, tran);

            if (creator == null)
            {
                throw new Exception("Không tìm thấy người tạo phiếu này. Vui lòng kiểm tra lại!");
            }

            AppLogDTO appLog = new AppLogDTO
            {
                Id = Guid.NewGuid(),
                AppId = app.Id,
                ItemId = itemId,
                ParentItemId = null,
                ReferenceCode = referenceCode,
                ParentReferenceCode = null,
                UserId = idUserCurrent,
                UserName = userCurrent.FullName,
                UpdatedAt = DateTime.Now,
                CreatedAt = DateTime.Now,
                Action = StatusConst.AppLog.WORKFLOW
            };


            if (isTerminated == true)
            {
                instance.CurrentStepId = Guid.Empty;
                instance.UserId = Guid.Empty;
                instance.IsCompleted = false;
                instance.IsTerminated = true;
                instance.IsRequestToChange = false;
                instance.IsAssignment = false;
                instance.Message = message;
                instance.InstancesName = "Từ chối phê duyệt";

                workflowHistory.CurrentStepId = isFree ? Guid.Empty : currentStep.Id;
                workflowHistory.Action = isFree ? userCurrent.FullName + " - Từ chối phê duyệt" : currentStep.StepName + " - Từ chối phê duyệt";
                workflowHistory.Note = userCurrent.FullName + " đã từ chối phê duyệt";
                workflowHistory.IsCompleted = false;
                workflowHistory.IsTerminated = true;
                workflowHistory.IsRequestToChange = false;
                workflowHistory.IsAssignment = false;
                workflowHistory.IsSendForward = false;

                var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                templateCode: StatusConst.App.TEMPLATE_CODE_TERMINATED,
                receiverName: creator.FullName,
                senderName: userCurrent.FullName,
                itemCode: referenceCode,
                itemTitle: title,
                message: message,
                linkToSystem: baseUrl,
                appName: app.AppName);


                emailRecipients.Add((
                    creator.Id,
                    userCurrent.Id,
                    creator.Email,
                    emailTemplate.Payload.Subject,
                    emailTemplate.Payload.BodyHTML,
                    $"Phiếu {sourceName} (Mã: {referenceCode}) của bạn đã bị từ chối. Lý do: {message}"));

                appLog.Description = $"{userCurrent.FullName} đã từ chối phiếu có tiêu đề: ({title}) được gửi bởi {creator.FullName}. Lý do: {message}";

            }
            else if (isRequestToChange == true)
            {
                instance.CurrentStepId = Guid.Empty;
                instance.IsCompleted = false;
                instance.IsTerminated = false;
                instance.IsRequestToChange = true;
                instance.IsAssignment = false;
                instance.Message = message;
                instance.UserId = instance.CreatedById;
                instance.Round += 1;
                instance.InstancesName = "Yêu cầu chỉnh sửa";

                workflowHistory.CurrentStepId = isFree ? Guid.Empty : currentStep.Id;
                workflowHistory.Action = isFree ? userCurrent.FullName + " - Yêu cầu chỉnh sửa" : currentStep.StepName + " - Yêu cầu chỉnh sửa";
                workflowHistory.Note = userCurrent.FullName + " đã yêu cầu chỉnh sửa";
                workflowHistory.IsCompleted = false;
                workflowHistory.IsTerminated = false;
                workflowHistory.IsRequestToChange = true;
                workflowHistory.IsAssignment = false;
                workflowHistory.IsSendForward = false;

                var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                    templateCode: StatusConst.App.TEMPLATE_CODE_REQUESTCHANGE,
                    receiverName: creator.FullName,
                    senderName: userCurrent.FullName,
                    itemCode: referenceCode,
                    itemTitle: title,
                    message: message,
                    linkToSystem: baseUrl,
                    appName: app.AppName);

                emailRecipients.Add((
                    creator.Id,
                    userCurrent.Id,
                    creator.Email,
                    emailTemplate.Payload.Subject,
                    emailTemplate.Payload.BodyHTML,
                    $"Phiếu {sourceName} (Mã: {referenceCode}) được yêu cầu chỉnh sửa bởi {userCurrent.FullName}."));

                appLog.Description = $"{userCurrent.FullName} đã yêu cầu {creator.FullName} chỉnh sửa lại phiếu có tiêu đề: ({title}). Lý do: {message}";
            }
            else if (!isFree && currentStep.Id == steps.LastOrDefault()!.Id || isFree && userCurrent.Id == instance.CreatedById)
            {
                instance.CurrentStepId = Guid.Empty;
                instance.UserId = Guid.Empty;
                instance.IsCompleted = true;
                instance.IsTerminated = false;
                instance.IsRequestToChange = false;
                instance.IsAssignment = false;
                instance.Message = message;
                instance.InstancesName = "Hoàn tất";

                workflowHistory.CurrentStepId = isFree ? Guid.Empty : steps.LastOrDefault()!.Id;
                workflowHistory.Action = isFree ? userCurrent.FullName + " - Hoàn tất" : steps.LastOrDefault()!.StepName + " - Hoàn tất";
                workflowHistory.Note = userCurrent.FullName + " đã hoàn tất phiếu";
                workflowHistory.IsCompleted = true;
                workflowHistory.IsTerminated = false;
                workflowHistory.IsRequestToChange = false;
                workflowHistory.IsAssignment = false;
                workflowHistory.IsSendForward = false;

                var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                    templateCode: StatusConst.App.TEMPLATE_CODE_COMPLETED,
                    receiverName: creator.FullName,
                    senderName: userCurrent.FullName,
                    itemCode: referenceCode,
                    itemTitle: title,
                    message: message,
                    linkToSystem: baseUrl,
                    appName: app.AppName);

                emailRecipients.Add((
                    creator.Id,
                    userCurrent.Id,
                    creator.Email,
                    emailTemplate.Payload.Subject,
                    emailTemplate.Payload.BodyHTML,
                    $"Phiếu {sourceName} (Mã: {referenceCode}) của bạn đã hoàn tất quy trình phê duyệt."));

                appLog.Description = $"{userCurrent.FullName} đã hoàn tất phê duyệt phiếu có tiêu đề: ({title}). Quy trình kết thúc.";
            }
            else
            {
                if (!userIdApprove.HasValue)
                {
                    throw new Exception("Vui lòng chọn người duyệt!");
                }

                var nextUser = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userIdApprove.Value }, transaction: tran));

                if (nextUser == null)
                {
                    throw new Exception("Người duyệt tiếp theo không tồn tại trong hệ thống!");
                }

                var nextUserListUnit = (await connection.QueryAsync<Unit>(UserSqlQueries.GetUserUnitByUserId, new { UserId = userIdApprove.Value }, transaction: tran));

                WorkflowStep nextStep = new WorkflowStep();

                if (!isFree)
                {
                    var nextStepTemp = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateIdAndStepOrder, new { TemplateId = instance.TemplateId, StepOrder = currentStep.StepOrder + 1 }, transaction: tran);

                    if (nextStepTemp == null)
                    {
                        throw new Exception("Có lỗi trong lúc duyệt quy trình!");
                    }

                    nextStep = nextStepTemp;

                    if (nextStep == null)
                    {
                        throw new Exception("Có lỗi trong lúc duyệt quy trình!");
                    }
                    else if (nextStep.Status == StatusConst.WORKFLOWSTEP.UNIT && !nextUserListUnit.Any(u => u.Id == nextStep.UnitAssignId))
                    {
                        throw new Exception($"Người duyệt {nextUser.FullName} không thuộc đơn vị được phân công phê duyệt ở bước này.");
                    }
                    else if (nextStep.Status == StatusConst.WORKFLOWSTEP.ROLE)
                    {
                        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = nextUser.Id }, tran)).ToList();

                        if (!roles.Any(e => e.Id == nextStep.RoleAssignId))
                        {
                            throw new Exception($"Người duyệt {nextUser.FullName} không có vai trò phù hợp để phê duyệt ở bước này.");
                        }
                    }
                    else if (nextStep.Status == StatusConst.WORKFLOWSTEP.USER && nextUser.Id != nextStep.UserAssignId)
                    {
                        throw new Exception($"Người duyệt {nextUser.FullName} không nằm trong danh sách người được chỉ định cho bước phê duyệt này.");
                    }
                }

                instance.IsCompleted = false;
                instance.IsTerminated = false;
                instance.IsRequestToChange = false;
                instance.IsAssignment = false;
                instance.UserId = nextUser.Id;
                instance.CurrentStepId = isFree ? Guid.Empty : nextStep.Id;
                instance.InstancesName = isFree ? nextUser.FullName + " duyệt" : nextStep.StepName;

                workflowHistory.CurrentStepId = isFree ? Guid.Empty : currentStep.Id;
                workflowHistory.Action = isFree ? "Từ: " + userCurrent.FullName + " -> Đến: " + nextUser.FullName : "Từ bước: " + currentStep.StepName + " -> Đến bước: " + nextStep.StepName;
                workflowHistory.Note = userCurrent.FullName + " thực hiện chuyển tiếp bước đến " + nextUser.FullName;
                workflowHistory.IsCompleted = false;
                workflowHistory.IsTerminated = false;
                workflowHistory.IsRequestToChange = false;
                workflowHistory.IsAssignment = false;
                workflowHistory.IsSendForward = false;
                workflowHistory.UserId = idUserCurrent;

                // Email người duyệt kế
                var emailTemplate1 = await _emailTemplateRepository.GetByTemplateCodeAsync(
                    templateCode: StatusConst.App.TEMPLATE_CODE_APPROVAL,
                    receiverName: nextUser.FullName,
                    senderName: userCurrent.FullName,
                    itemCode: referenceCode,
                    itemTitle: title,
                    message: message,
                    linkToSystem: baseUrl,
                    appName: app.AppName,
                    nextApprover: nextUser.FullName);

                emailRecipients.Add((
                    nextUser.Id,
                    userCurrent.Id,
                    nextUser.Email,
                    emailTemplate1.Payload.Subject,
                    emailTemplate1.Payload.BodyHTML,
                    $"Bạn có một phiếu {sourceName} (Mã: {referenceCode}) cần phê duyệt."));

                appLog.Description = isFree ? $"{userCurrent.FullName} đã chuyển tiếp phiếu có tiêu đề: ({title}) từ [{userCurrent.FullName}] đến [{nextUser.FullName}]."
                    : $"{userCurrent.FullName} đã chuyển tiếp phiếu có tiêu đề: ({title}) từ bước [{currentStep.StepName}] đến [{nextStep.StepName}] cho {nextUser.FullName}.";


                // Email người tạo phiếu
                var emailTemplate2 = await _emailTemplateRepository.GetByTemplateCodeAsync(
                    templateCode: StatusConst.App.TEMPLATE_CODE_FORWARD,
                    receiverName: creator.FullName,
                    senderName: userCurrent.FullName,
                    itemCode: referenceCode,
                    itemTitle: title,
                    message: message,
                    linkToSystem: baseUrl,
                    appName: app.AppName,
                    nextApprover: nextUser.FullName);

                emailRecipients.Add((
                    creator.Id,
                    userCurrent.Id,
                    creator.Email,
                    emailTemplate2.Payload.Subject,
                    emailTemplate2.Payload.BodyHTML,
                    $"Phiếu {sourceName} (Mã: {referenceCode}) đã được chuyển tiếp cho {nextUser.FullName} để phê duyệt."));

                if (instance.IsCompleted != true)
                {
                    await CreateApprovalTaskAsync(connection, tran, itemId, parentTaskId, instance, isFree ? null : nextStep, app, title, referenceCode, nextUser, user, StatusConst.Task.TASKTYPE_TASKINWORKFLOW);
                }
            }


            _auditService.ApplyAuditFieldsFromUser(instance, userCurrent, false);
            await connection.ExecuteAsync(WorkflowInstancesSqlQueries.QueryUpdate, instance, tran);

            _auditService.ApplyAuditFieldsFromUser(workflowHistory, userCurrent, true);
            await connection.ExecuteAsync(WorkflowHistorySqlQueries.QueryInsert, workflowHistory, tran);


            foreach (var (ReceiverId, SenderId, Email, Subject, Body, NotificationBody) in emailRecipients)
            {
                if (string.IsNullOrWhiteSpace(Email))
                    continue;

                await _channel.Writer.WriteAsync(new EmailMessage
                {
                    To = Email,
                    Subject = Subject,
                    Body = Body
                });

                await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
                {
                    Id = Guid.NewGuid(),
                    AppId = app.Id,
                    ItemId = instance.ItemId,
                    WorkflowInstanceId = instance.Id,
                    UserId = ReceiverId,
                    SenderId = SenderId,
                    Title = Subject,
                    MainContent = NotificationBody,
                    Url = baseUrl.Replace($"{HOST_URL}/", ""),
                    IsRead = false,
                    Status = StatusConst.App.ACTION_ITEM_SEEN_DETAIL,
                    CreatedDate = DateTime.Now
                }, transaction: tran);

                await _hubContext.Clients.User(ReceiverId.ToString()).SendAsync("NewNotification");
            }

            await connection.ExecuteAsync(AppLogSqlQueries.QueryInsert, appLog, transaction: tran);

            if (instance.IsCompleted == true)
            {

                Guid rootTaskId = await CompleteTasksByTypeAsync(connection, tran, itemId, StatusConst.Task.TASKTYPE_ROOTTASKWORKFLOW, userCurrent);

                var row = await connection.QueryFirstOrDefaultAsync($"SELECT * FROM [{app.AppCode}] WHERE Id = @Id ORDER BY CreatedAt DESC", new { Id = instance.ItemId }, transaction: tran);

                Dictionary<string, object>? result = row != null ? new Dictionary<string, object>((IDictionary<string, object>)row) : null;

                await GenerateLinkedDataAsync(connection, tran, result, app.Adapt<AppDTO>(), creator.Id, creator.FullName!, itemId, referenceCode, rootTaskId);

                await connection.ExecuteAsync(GeneralJournalsDraftQueries.QueryUpdateByStatus, new { IdTableNew = instance.ItemId }, tran);

            }

            tran.Commit();

            return new TemplateApi<WorkflowTemplateDTO>(null, null, "Phê duyệt thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<WorkflowTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<WorkflowInstancesDTO>> SendWorkflowOpinionAsync(Guid appId, Guid itemId, string message, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var instance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(
                WorkflowInstancesSqlQueries.QueryGetByItemId,
                new { ItemId = itemId },
                tran
            );

            var template = await connection.QueryFirstAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = instance.TemplateId }, tran);

            var workflowForward = await connection.QueryFirstOrDefaultAsync<WorkflowForward>(
                @"SELECT TOP 1 *
              FROM WorkflowForward
              WHERE WorkFlowInstanceId = @WorkflowInstanceId
                AND ForwardUserId = @UserId
                AND OpinionStatus = 'Waiting'",
                new
                {
                    WorkflowInstanceId = instance.Id,
                    UserId = idUserCurrent
                },
                tran
            );
            if (workflowForward == null)
                throw new Exception("Bạn không có quyền gửi ý kiến!");
            if (workflowForward != null && workflowForward.OpinionStatus != "Waiting")
                throw new Exception("Bạn đã gửi ý kiến trước đó!");

            // 2️⃣ Lấy workflow instance
            IEnumerable<WorkflowStep> steps = new List<WorkflowStep>();
            WorkflowStep? currentStep = null;
            if (!template.Freedom)
            {
                steps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = instance.TemplateId }, tran));
                currentStep = steps.Where(e => e.Id == instance.CurrentStepId).FirstOrDefault();
            }

            if (instance == null)
                throw new Exception("Workflow không tồn tại!");

            // 3️⃣ Update WorkflowForward
            workflowForward.Opinion = message;
            workflowForward.OpinionStatus = "Commented";
            workflowForward.CommentedDate = DateTimeOffset.Now;

            await connection.ExecuteAsync(
                WorkflowForwardSqlQueries.QueryUpdateOpinion,
                workflowForward,
                tran
            );

            // 4️⃣ Lấy user gửi & user nhận
            var userCurrent = await connection.QueryFirstAsync<User>(
                UserSqlQueries.UserById,
                new { Id = idUserCurrent },
                tran
            );

            var assignUser = await connection.QueryFirstOrDefaultAsync<User>(
                UserSqlQueries.UserById,
                new { Id = instance.UserId },
                tran
            );

            // 5️⃣ Ghi lịch sử
            WorkflowHistory history = new WorkflowHistory
            {
                Id = Guid.NewGuid(),
                WorkFlowInstanceId = instance.Id,
                CurrentStepId = template.Freedom ? Guid.Empty : currentStep.Id,
                UserAssignmentId = null,
                UserId = idUserCurrent,
                AppId = instance.AppId,
                Action = "Gửi ý kiến",
                Note = userCurrent.FullName + " gửi ý kiến.",
                Message = message,
                Round = instance.Round,
                IsCompleted = false,
                IsTerminated = false,
                IsRequestToChange = false,
                IsAssignment = false,
                IsSendForward = true

            };


            await _auditService.SetAuditFields(history, idUserCurrent, true);
            await connection.ExecuteAsync(
                WorkflowHistorySqlQueries.QueryInsert,
                history,
                tran
            );

            // 6️⃣ Gửi notification cho người chuyển tiếp
            //if (assignUser != null)
            //{
            //    await connection.ExecuteAsync(
            //        NotificationSqlQueries.QueryInsertNotification,
            //        new NotificationDTO
            //        {
            //            Id = Guid.NewGuid(),
            //            AppId = instance.AppId ?? ,
            //            AppDataId = instance.Id,
            //            UserId = assignUser.Id,
            //            SenderId = idUserCurrent,
            //            Title = "Có ý kiến mới",
            //            MainContent = $"{userCurrent.FullName} đã gửi ý kiến cho phiếu của bạn.",
            //            Url = "",
            //            IsRead = false,
            //            CreatedDate = DateTime.Now
            //        },
            //        tran
            //    );

            //    await _hubContext.Clients
            //        .User(assignUser.Id.ToString())
            //        .SendAsync("NewNotification");
            //}

            tran.Commit();
            return new TemplateApi<WorkflowInstancesDTO>(null, null, "Gửi ý kiến thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<WorkflowInstancesDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<WorkflowInstancesDTO>> WorkflowForward(Guid appId, Guid itemId, Guid? userIdApprove, string message, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var instance = (await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId }, transaction: tran));

            var count = await connection.ExecuteScalarAsync<int>(DelegateSqlQueries.QueryGetDelegationOk, new
            {
                FromUserId = instance.UserId.Value,
                ToUserId = idUserCurrent,
                AppId = appId
            }, tran);
            var template = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = instance.TemplateId }, tran);

            if (template == null)
            {
                throw new Exception("Quy trình không tồn tại!");
            }
            if (instance == null)
            {
                throw new Exception("Không tồn tại dữ liệu!");
            }
            else if (instance.IsTerminated == true || instance.IsCompleted == true)
            {
                throw new Exception("Dữ liệu này đã hoàn thành nên không thể thao tác!");
            }
            else if (instance.IsRequestToChange == true)
            {
                throw new Exception("Dữ liệu này đang được yêu cầu chỉnh sửa!");
            }
            else if (instance.UserId != idUserCurrent && count <= 0)
            {
                throw new Exception("Bạn không có quyền thao tác trên dữ liệu này!");
            }
            IEnumerable<WorkflowStep> steps = new List<WorkflowStep>();
            WorkflowStep? currentStep = null;
            if (!template.Freedom)
            {
                steps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = instance.TemplateId }, tran));

                if (steps == null || steps.Count() == 0)
                {
                    throw new Exception("Quy trình của phiếu này hiện tại chưa có bước nào!");
                }
                else if (steps.LastOrDefault() == null)
                {
                    throw new Exception("Quy trình của phiếu này hiện tại chưa có bước nào!");
                }
                currentStep = steps.Where(e => e.Id == instance.CurrentStepId).FirstOrDefault();

                if (currentStep == null)
                {
                    throw new Exception("Bước hiện tại của dữ liệu này không tồn tại!");
                }
            }




            var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appId }, tran);

            if (app == null)
            {
                throw new Exception("Ứng dụng không tồn tại!");
            }

            var sourceName = app.AppName!;

            var queryBaseUrl = await connection.ExecuteScalarAsync<string>(@"SELECT m.Url FROM MenuApp ma JOIN Menus m ON ma.MenuId = m.Id WHERE ma.AppId = @AppId", new { AppId = app.Id }, tran);

            if (string.IsNullOrWhiteSpace(queryBaseUrl))
            {
                throw new Exception($"Không tìm thấy URL của ứng dụng {app.AppName} trong MenuApp!");
            }

            var baseUrl = $"{HOST_URL}/admin/app/{queryBaseUrl}";

            var dataDynamic = await connection.QueryFirstOrDefaultAsync<dynamic>($@"SELECT [ReferenceCode], [Title] FROM [{app.AppCode}] WHERE [Id] = @Id", new { Id = itemId }, tran);

            if (dataDynamic == null)
            {
                throw new Exception($"Không tìm thấy dữ liệu phiếu trong bảng {app.AppCode}!");
            }

            var referenceCode = dataDynamic.ReferenceCode ?? "N/A";

            var title = dataDynamic.Title ?? sourceName;
            var userCurrent = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran));

            if (userCurrent == null)
            {
                throw new Exception("Phiên đăng nhập không hợp lệ. Vui lòng kiểm tra lại!");
            }

            WorkflowHistory workflowHistory = new WorkflowHistory()
            {
                Id = Guid.NewGuid(),
                CurrentStepId = template.Freedom ? Guid.Empty : currentStep.Id,
                WorkFlowInstanceId = instance.Id,
                UserAssignmentId = null,
                AppId = instance.AppId,
                Note = null,
                Message = message,
                UserId = idUserCurrent,
                Round = instance.Round
            };
            AppLogDTO appLog = new AppLogDTO
            {
                Id = Guid.NewGuid(),
                AppId = app.Id,
                ItemId = itemId,
                ParentItemId = null,
                ReferenceCode = referenceCode,
                ParentReferenceCode = null,
                UserId = idUserCurrent,
                UserName = userCurrent.FullName,
                UpdatedAt = DateTime.Now,
                CreatedAt = DateTime.Now,
                Action = StatusConst.AppLog.WORKFLOW
            };

            var emailRecipients = new List<(Guid ReceiverId, Guid SenderId, string Email, string Subject, string Body, string NotificationBody)>();

            var delegateUser = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userIdApprove.Value }, transaction: tran));

            if (delegateUser == null)
            {
                throw new Exception("Người được chuyển tiếp không tồn tại trong hệ thống!");
            }

            workflowHistory.CurrentStepId = template.Freedom ? Guid.Empty : currentStep.Id;
            workflowHistory.Action = template.Freedom ? userCurrent.FullName + " - Chuyển tiếp" : currentStep.StepName + " - Chuyển tiếp";
            workflowHistory.Note = userCurrent.FullName + " đã chuyển tiếp cho " + delegateUser.FullName;
            workflowHistory.IsCompleted = false;
            workflowHistory.IsTerminated = false;
            workflowHistory.IsRequestToChange = false;
            workflowHistory.IsAssignment = true;
            workflowHistory.IsSendForward = false;
            workflowHistory.UserAssignmentId = userIdApprove;

            if (!template.Freedom)
            {
                var getWorkflowForward = await connection.QueryFirstOrDefaultAsync<WorkflowForward>(
                    WorkflowForwardSqlQueries.QueryGetWorkflowForwardUserOk,
                    new
                    {
                        WorkflowInstanceId = instance.Id,
                        UserId = userIdApprove,
                        WorkflowStepId = currentStep.Id
                    },
                    tran
                );

                if (getWorkflowForward != null)
                    throw new Exception("Người này đã được chuyển tiếp!");
                if (userIdApprove == userCurrent.Id)
                    throw new Exception("Người chuyển tiếp không được trùng với người được chọn!");
            }


            WorkflowForward workflowForward = new WorkflowForward()
            {
                Id = Guid.NewGuid(),
                WorkflowStepId = template.Freedom ? Guid.Empty : currentStep.Id,
                WorkFlowInstanceId = instance.Id,
                ForwardUserId = userIdApprove ?? Guid.Empty,
                RequestUserId = instance.UserId ?? Guid.Empty,
                Opinion = null,
                OpinionStatus = "Waiting",
                CreatedDate = DateTimeOffset.Now
            };

            await connection.ExecuteAsync(WorkflowForwardSqlQueries.QueryInsert, workflowForward, tran);
            _auditService.ApplyAuditFieldsFromUser(workflowHistory, userCurrent, true);
            await connection.ExecuteAsync(WorkflowHistorySqlQueries.QueryInsert, workflowHistory, tran);


            var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                templateCode: StatusConst.App.TEMPLATE_CODE_ASSIGNMENT,
                receiverName: delegateUser.FullName,
                senderName: userCurrent.FullName,
                itemCode: referenceCode,
                itemTitle: title,
                message: message,
                linkToSystem: baseUrl,
                appName: app.AppName);

            emailRecipients.Add((
                delegateUser.Id,
                userCurrent.Id,
                delegateUser.Email,
                emailTemplate.Payload.Subject,
                emailTemplate.Payload.BodyHTML,
                $"Bạn được chuyển tiếp lấy ý kiến phiếu {sourceName} (Mã: {referenceCode})."));

            appLog.Description = $"{userCurrent.FullName} đã chuyển tiếp phiếu có tiêu đề: ({title}) cho {delegateUser.FullName}.";

            foreach (var (ReceiverId, SenderId, Email, Subject, Body, NotificationBody) in emailRecipients)
            {
                if (string.IsNullOrWhiteSpace(Email))
                    continue;

                await _channel.Writer.WriteAsync(new EmailMessage
                {
                    To = Email,
                    Subject = Subject,
                    Body = Body
                });

                await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
                {
                    Id = Guid.NewGuid(),
                    AppId = app.Id,
                    ItemId = instance.ItemId,
                    WorkflowInstanceId = instance.Id,
                    UserId = ReceiverId,
                    SenderId = SenderId,
                    Title = $"[{app.AppName}] - {title} - {referenceCode} - Cần lấy ý kiến",
                    MainContent = NotificationBody,
                    Url = baseUrl.Replace($"{HOST_URL}/", ""),
                    IsRead = false,
                    Status = StatusConst.App.ACTION_ITEM_SEEN_DETAIL,
                    CreatedDate = DateTime.Now
                }, transaction: tran);

                await _hubContext.Clients.User(ReceiverId.ToString()).SendAsync("NewNotification");
            }

            await connection.ExecuteAsync(AppLogSqlQueries.QueryInsert, appLog, transaction: tran);

            tran.Commit();
            return new TemplateApi<WorkflowInstancesDTO>(null, null, "Gửi ý kiến thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<WorkflowInstancesDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }
    public async Task<TemplateApi<WorkflowStepForwardDTO>> GetOpinionsByInstanceAndStepAsync(Guid workflowInstanceId, Guid currentStepId, int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        try
        {
            // Lấy instance
            var instance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(
                WorkflowInstancesSqlQueries.QueryGetById,
                new { Id = workflowInstanceId }
            );

            if (instance == null)
                throw new Exception("Workflow instance không tồn tại!");

            var template = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(
            WorkflowTemplateSqlQueries.QueryGetById,
            new { Id = instance.TemplateId }
        );

            if (template == null)
                throw new Exception("Không tìm thấy cấu hình quy trình!");


            int? currentStepOrder = null;

            //if (!instance.IsCompleted && !instance.IsRequestToChange)
            //{
            //    var currentStep = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(
            //        WorkflowStepSqlQueries.QueryGetByIdWorkflowStep,
            //        new { Id = currentStepId }
            //    );

            //    if (currentStep == null)
            //        throw new Exception("Workflow step không tồn tại!");

            //    currentStepOrder = currentStep.StepOrder;
            //}



            // Lấy ý kiến các bước <= step hiện tại
            var raw = await connection.QueryAsync<dynamic>(template.Freedom ? WorkflowForwardSqlQueries.QueryGetByIntances : WorkflowForwardSqlQueries.QueryGetByForwardByStep,
                new
                {
                    WorkflowInstanceId = workflowInstanceId,
                    CurrentStepOrder = currentStepOrder
                }
            );

            // Group theo step
            var result = raw
                .GroupBy(x => new
                {
                    WorkflowStepId = (Guid?)x.WorkflowStepId,
                    WorkflowStepName = (string)x.WorkflowStepName,
                    StepOrder = x.StepOrder == null ? 0 : (int)x.StepOrder
                })
                .Select(g => new WorkflowStepForwardDTO
                {
                    WorkflowStepId = g.Key.WorkflowStepId,
                    WorkflowStepName = g.Key.WorkflowStepName,
                    StepOrder = g.Key.StepOrder,
                    Opinions = g.Select(o => new WorkflowOpinionDTO
                    {
                        Id = (Guid)o.OpinionId,
                        ForwardUserId = (Guid)o.ForwardUserId,
                        RequestUserId = (Guid)o.RequestUserId,
                        ForwardUserName = (string)o.ForwardUserName,
                        Opinion = (string?)o.Opinion,
                        OpinionStatus = (string)o.OpinionStatus,
                        CreatedDate = (DateTimeOffset?)o.CreatedDate,
                        CommentedDate = (DateTimeOffset?)o.CommentedDate
                    }).ToList()
                })
                .OrderBy(x => x.StepOrder)
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, result.Select(u => u.Adapt<WorkflowStepForwardDTO>()), result.Count);
        }
        catch (Exception ex)
        {
            return new TemplateApi<WorkflowStepForwardDTO>(
                null,
                null,
                ex.Message,
                false,
                0, 0, 0, 0
            );
        }
    }

    public async Task<List<dynamic>> FilterAndSortItemData(IDbConnection connection, IEnumerable<dynamic> datas, Guid idUserCurrent, bool isAdminOrUserRequest, int typeGet = StatusConst.App.TYPE_GET_TODO)
    {
        var workflowInstances = (await connection.QueryAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemIds, new { ItemIds = datas.Select(e => e.Id).ToList() })).ToList();

        var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent });

        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent })).ToList();

        return await AssignValueToIListItem(datas, workflowInstances, isAdminOrUserRequest, user, roles, typeGet);
    }


    private async Task<List<dynamic>> AssignValueToIListItem(IEnumerable<dynamic> data, IReadOnlyCollection<WorkflowInstances> workflowInstances, bool isAdminOrUserRequest, User user, IReadOnlyCollection<Role> roles, int typeGet)
    {
        var filteredData = new List<dynamic>();

        foreach (var item in data)
        {
            if (typeGet == StatusConst.App.TYPE_GET_TODO)
            {
                var result = await SetValueToItem(item, workflowInstances, isAdminOrUserRequest, user, roles);

                if (result is not null)
                {
                    filteredData.Add(result);
                }
            }
            else if (typeGet == StatusConst.App.TYPE_GET_DONE)
            {
                var result = await SetValueToItemDone(item, workflowInstances, isAdminOrUserRequest, user, roles);

                if (result is not null)
                {
                    filteredData.Add(result);
                }
            }

        }

        return filteredData;
    }


    private async Task<dynamic?> SetValueToItem(dynamic item, IReadOnlyCollection<WorkflowInstances> workflowInstances, bool isAdminOrUserRequest, User user, IEnumerable<Role> roles)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var id = GetIdValue(item);

        var itemWorkflowInstance = workflowInstances.FirstOrDefault(e => e.ItemId == id);

        if (itemWorkflowInstance is null)
        {
            return null;
        }

        var workflowSteps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = itemWorkflowInstance.TemplateId })).ToList();

        var itemWorkflowSteps = workflowSteps.Where(e => e.TemplateId == itemWorkflowInstance.TemplateId).OrderBy(e => e.StepOrder).ToList();

        if (item is ExpandoObject expando)
        {
            var dict = (IDictionary<string, object>)expando;
            dict["workflowInstances"] = itemWorkflowInstance;
        }


        // Nếu phiếu đó đã hoàn thành hoặc bị từ chối thì return null
        if (itemWorkflowInstance.IsCompleted || itemWorkflowInstance.IsTerminated)
        {
            return null;
        }


        // Nếu là người tạo, và item đó chưa gửi duyệt => return item
        if (itemWorkflowInstance.CreatedById == user.Id && !itemWorkflowInstance.UserId.HasValue)
        {
            return item;
        }

        if (itemWorkflowInstance.UserId == user.Id)
        {
            return item;
        }

        if (itemWorkflowInstance.UserId.HasValue)
        {
            var isDelegated = await IsDelegatedAsync(
                itemWorkflowInstance.UserId.Value,
                user.Id,
                itemWorkflowInstance.AppId ?? Guid.Empty,
                connection
            );

            if (isDelegated)
            {
                return item;
            }
        }

        if (itemWorkflowInstance.CurrentStepId != Guid.Empty)
        {
            var canGiveOpinion = await IsForwardAsync(
                itemWorkflowInstance.Id,
                itemWorkflowInstance.CurrentStepId,
                user.Id,
                connection
            );

            if (canGiveOpinion)
                return item;
        }

        return null;
    }


    private async Task<dynamic?> SetValueToItemDone(dynamic item, IReadOnlyCollection<WorkflowInstances> workflowInstances, bool isAdminOrUserRequest, User user, IEnumerable<Role> roles)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var id = GetIdValue(item);

        var itemWorkflowInstance = workflowInstances.FirstOrDefault(e => e.ItemId == id);

        if (itemWorkflowInstance is null)
        {
            return null;
        }

        var workflowSteps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = itemWorkflowInstance.TemplateId })).ToList();

        var itemWorkflowSteps = workflowSteps.Where(e => e.TemplateId == itemWorkflowInstance.TemplateId).OrderBy(e => e.StepOrder).ToList();

        if (item is ExpandoObject expando)
        {
            var dict = (IDictionary<string, object>)expando;
            dict["workflowInstances"] = itemWorkflowInstance;
        }

        if (itemWorkflowInstance.CreatedById == user.Id)
        {
            return item;
        }

        // nếu phiếu này đang được chờ người đó duyệt -> thì không lấy
        if (itemWorkflowInstance.UserId == user.Id)
        {
            return null;
        }

        if (itemWorkflowInstance.UserId.HasValue)
        {
            var isDelegated = await IsDelegatedAsync(
                itemWorkflowInstance.UserId.Value,
                user.Id,
                itemWorkflowInstance.AppId ?? Guid.Empty,
                connection
            );

            if (isDelegated)
            {
                return null; // đang chờ duyệt → không phải DONE
            }
        }

        if (itemWorkflowInstance.CurrentStepId != Guid.Empty)
        {
            var canGiveOpinion = await IsForwardAsync(
                itemWorkflowInstance.Id,
                itemWorkflowInstance.CurrentStepId,
                user.Id,
                connection
            );

            if (canGiveOpinion)
                return item;
        }

        var workflowHistories = (await connection.QueryAsync<WorkflowHistory>(WorkflowHistorySqlQueries.QueryGetAllByIdWorkFlowInstance, new { WorkFlowInstanceId = itemWorkflowInstance.Id })).ToList();

        if (workflowHistories.Any(e => e.UserId == user.Id) || workflowHistories.Any(e => e.UserAssignmentId.HasValue && e.UserAssignmentId.Value == user.Id))
        {
            return item;
        }

        return null;
    }


    private static Guid GetIdValue(dynamic item)
    {
        try
        {
            if (item is IDictionary<string, object> dict)
            {
                object idVal;
                if (dict.TryGetValue("Id", out idVal) || dict.TryGetValue("id", out idVal))
                {
                    return Guid.Parse(idVal.ToString());
                }
            }
            else
            {
                // Trường hợp dynamic object khác (ExpandoObject...)
                var val = item.Id ?? item.id;
                return Guid.Parse(val.ToString());
            }
        }
        catch
        {
            throw new Exception("Cannot find or parse Id property as Guid.");
        }

        throw new Exception("Id property not found.");
    }

    private int GetStatusValue(dynamic item)
    {
        if (item is ExpandoObject expando && ((IDictionary<string, object>)expando).TryGetValue("Status", out var value) && value is int status)
        {
            return status;
        }
        return 0; // Trạng thái mặc định
    }

    private Guid? GetCreatedByValue(dynamic item)
    {
        if (item is ExpandoObject expando && ((IDictionary<string, object>)expando).TryGetValue("CreatedBy", out var value) && value is Guid createdBy)
        {
            return createdBy;
        }
        return null;
    }

    private Guid? GetCreatedByIdValue(dynamic item)
    {
        if (item is ExpandoObject expando && ((IDictionary<string, object>)expando).TryGetValue("CreatedById", out var value) && value is Guid createdBy)
        {
            return createdBy;
        }
        return null;
    }
    private async Task<bool> IsDelegatedAsync(Guid fromUserId, Guid toUserId, Guid appId, IDbConnection connection)
    {
        var sql = @"SELECT COUNT(1) FROM Delegate WHERE FromUserId = @FromUserId AND ToUserId = @ToUserId AND AppId = @AppId AND  GETDATE() >= FromDate
  AND GETDATE() < DATEADD(DAY, 1, CAST(ToDate AS DATE))";

        var count = await connection.ExecuteScalarAsync<int>(sql, new
        {
            FromUserId = fromUserId,
            ToUserId = toUserId,
            AppId = appId
        });

        return count > 0;
    }



    private async Task<bool> IsForwardAsync(
    Guid workflowInstanceId,
    Guid workflowStepId,
    Guid userId,
    IDbConnection connection
)
    {
        try
        {
            var result = await connection.QueryFirstOrDefaultAsync<WorkflowForward>(
            WorkflowForwardSqlQueries.QueryGetWorkflowForwardUserOk,
            new
            {
                WorkflowInstanceId = workflowInstanceId,
                WorkflowStepId = workflowStepId,
                UserId = userId
            }
        );

            return result != null;
        }
        catch (Exception ex)
        {
            // log ex.Message
            throw;
        }
    }



    public async Task<TemplateApi<WorkflowInstancesDTO>> GetWorkflowInstancesByTemplateId(Guid templateId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByTemplateId, new { TemplateId = templateId });

        return new Pagination().HandleGetByIdRespond(data.Adapt<WorkflowInstancesDTO>());
    }

    public async Task<TemplateApi<WorkflowInstancesDTO>> GetWorkflowInstancesById(Guid itemId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId });

        return new Pagination().HandleGetByIdRespond(data.Adapt<WorkflowInstancesDTO>());
    }



    private async Task<TemplateApi<InsertDataDTO>> GenerateLinkedDataAsync(IDbConnection connection, IDbTransaction tran, Dictionary<string, object> formData, AppDTO app, Guid idUserCurrent, string nameUserCurrent, Guid itemIdParent, string referenceCodeParent, Guid rootTaskId)
    {
        try
        {
            var userCurrent = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, tran);

            if (userCurrent == null)
                throw new Exception("Không tìm thấy người hiện tại.");

            var appDataLinkConfigs = await connection.QueryAsync<AppDataLinkConfig>(AppDataLinkConfigQueries.QueryGetBySourceAppId, new { SourceAppId = app.Id }, tran);

            if (appDataLinkConfigs.Count() == 0)
            {
                return new TemplateApi<InsertDataDTO>(null, null, "Thêm dữ liệu cho các ứng dụng liên kết thành công !", true, 0, 0, 0, 0);
            }

            var today = DateTime.Now.ToString("ddMMyy");

            foreach (var appDataLinkConfig in appDataLinkConfigs)
            {
                var appDataLinkMappings = await connection.QueryAsync<AppDataLinkMapping>(AppDataLinkMappingQueries.QueryGetByAppDataLinkConfigId, new { AppDataLinkConfigId = appDataLinkConfig.Id }, tran);

                var appTarget = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appDataLinkConfig.TargetAppId }, tran);

                if (appTarget == null)
                {
                    throw new Exception("Có ứng dụng đích không tồn tại !");
                }

                var targetData = new Dictionary<string, object>();

                string tableName = appTarget.AppCode!;

                bool flagInsert = false;

                var appFieldTargets = await connection.QueryAsync<AppField>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = appTarget.Id }, tran);

                if (appFieldTargets.Count() == 0)
                {
                    throw new Exception(@$"Vui lòng cấu hình trường dữ liệu cho ứng dụng: ({appTarget.AppName})");
                }

                //foreach (var appField in appFieldTargets)
                //{
                //    var appFieldTarget = await connection.QueryFirstOrDefaultAsync<AppField>(AppDataLinkMappingQueries.QueryGetByAppFieldTargetId, new { AppFieldTargetId = appField.Id }, tran);

                //    if (appField.IsRequired && appFieldTarget == null)
                //    {
                //        throw new Exception($@"Cấu hình sinh dữ liệu ở ứng dụng: ({appTarget.AppName}) đang có lỗi. Các trường dữ liệu bắt buộc cần phải được ánh xạ đầy đủ.");
                //    }
                //}


                foreach (var appDataLinkMapping in appDataLinkMappings)
                {
                    var appFieldSource = await connection.QueryFirstOrDefaultAsync<AppField>(AppFieldSqlQueries.QueryGetByIdAppField, new { Id = appDataLinkMapping.AppFieldSourceId }, tran);

                    var appFieldTarget = await connection.QueryFirstOrDefaultAsync<AppField>(AppFieldSqlQueries.QueryGetByIdAppField, new { Id = appDataLinkMapping.AppFieldTargetId }, tran);

                    if (appFieldSource == null || appFieldTarget == null)
                    {
                        throw new Exception(@$"Có lỗi khi thêm dữ liệu vào các ứng dụng liên kết, cụ thể là ứng dụng: ({appTarget.AppName})");
                    }

                    if (formData.TryGetValue(appFieldSource.Key!, out var value))
                    {
                        targetData[appFieldTarget.Key!] = value;

                        flagInsert = true;
                    }
                }

                if (flagInsert == true)
                {
                    Guid itemId = Guid.NewGuid();
                    targetData["Id"] = itemId;
                    targetData["CreatedAt"] = DateTime.Now;
                    targetData["UpdatedAt"] = DateTime.Now;
                    targetData["CreatedBy"] = idUserCurrent;
                    targetData["Status"] = 0;
                    targetData["Attachment"] = null;
                    targetData["OriginalFileName"] = null;

                    var referenceCode = await _referenceService.GenerateAsync(connection, tran, appTarget.AppCode!, appTarget.Prefix!);

                    string title = $"Phiếu tự sinh từ ứng dụng: {app.AppName} ({referenceCodeParent})";
                    targetData["ReferenceCode"] = referenceCode;
                    targetData["Title"] = title;


                    var columnKeys = targetData.Keys.Where(k => k != "appId").ToList();

                    var columns = string.Join(", ", columnKeys.Select(k => $"[{k}]"));

                    var parameters = string.Join(", ", columnKeys.Select(k => $"@{k}"));

                    var commandText = $@"INSERT INTO [{tableName}] ({columns}) VALUES ({parameters});";

                    await connection.ExecuteAsync(commandText, targetData, transaction: tran);
                    await GenerateGeneralJournalDraftByAppIdAsync(connection, tran, targetData, appTarget.Adapt<AppDTO>(), idUserCurrent, nameUserCurrent!);
                    await connection.QueryAsync(AppLogSqlQueries.QueryInsert, new AppLogDTO
                    {
                        Id = Guid.NewGuid(),
                        AppId = appTarget.Id,
                        ParentAppId = app.Id,
                        ItemId = itemId,
                        ParentItemId = itemIdParent,
                        ReferenceCode = referenceCode,
                        ParentReferenceCode = referenceCodeParent,
                        UserId = idUserCurrent,
                        UserName = nameUserCurrent,
                        UpdatedAt = DateTime.Now,
                        CreatedAt = DateTime.Now,
                        Action = StatusConst.AppLog.ADD_NEW,
                        Description = $"{nameUserCurrent} đã tạo bản ghi nháp cho phiếu có tiêu đề ({targetData["Title"].ToString()}) từ ứng dụng ({app.AppName})."
                    }, transaction: tran);


                    Guid rootTaskInWorkFlow = await CreateWorkflowContainerTaskAsync(connection, tran, appTarget.Id, itemId, rootTaskId, appTarget.AppName ?? string.Empty, userCurrent);

                    await CreateApprovalTaskAsync(connection, tran, itemId, rootTaskInWorkFlow, null, null, appTarget, title, referenceCode, userCurrent, userCurrent, StatusConst.Task.TASKTYPE_TASKDRAFT);


                    var queryBaseUrl = await connection.ExecuteScalarAsync<string>(@"SELECT m.Url FROM MenuApp ma JOIN Menus m ON ma.MenuId = m.Id WHERE ma.AppId = @AppId", new { AppId = appTarget.Id }, tran);

                    if (string.IsNullOrWhiteSpace(queryBaseUrl))
                    {
                        throw new Exception($"Không tìm thấy URL của ứng dụng {appTarget.AppName} trong MenuApp!");
                    }

                    var baseUrl = $"{HOST_URL}/admin/app/{queryBaseUrl}";

                    await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
                    {
                        Id = Guid.NewGuid(),
                        AppId = appTarget.Id,
                        ItemId = itemId,
                        WorkflowInstanceId = null,
                        UserId = userCurrent.Id,
                        SenderId = userCurrent.Id,
                        Title = $"Bạn có một phiếu {appTarget.AppName} (Mã: {referenceCode}) cần bạn gửi phê duyệt.",
                        MainContent = $"[{appTarget.AppName}] - {title} - Ở bản nháp cần bạn gửi duyệt",
                        Url = baseUrl.Replace($"{HOST_URL}/", ""),
                        IsRead = false,
                        Status = StatusConst.App.ACTION_ITEM_UPDATE,
                        CreatedDate = DateTime.Now
                    }, transaction: tran);

                    await _hubContext.Clients.User(userCurrent.Id.ToString()).SendAsync("NewNotification");

                }
            }

            return new TemplateApi<InsertDataDTO>(null, null, "Thêm dữ liệu cho các ứng dụng liên kết thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            throw;
        }
    }
    private async Task<TemplateApi<InsertDataDTO>> GenerateGeneralJournalDraftByAppIdAsync(IDbConnection connection, IDbTransaction tran, Dictionary<string, object> formData, AppDTO app, Guid idUserCurrent, string nameUserCurrent)
    {
        try
        {

            var generalJournalsDraftMapping = (await connection.QueryAsync<GeneralJournalsDraftMapping>(
                    GeneralJournalsDraftMappingQueries.QueryGetGeneralJournalsDraftMappingByAppId, new { AppId = app.Id }, tran)).ToList();
            List<object> detailList = new();
            var detailField = generalJournalsDraftMapping.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Details" && x.AppId == app.Id);
            if (detailField != null && formData.TryGetValue(detailField.AppFiledKey ?? "", out var detailListObj) && detailListObj is List<object> list)
            {
                detailList = list;
            }
            if (app == null)
            {

                return new TemplateApi<InsertDataDTO>(null, null, "Ứng dụng không tồn tại.", false, 0, 0, 0, 0);
            }
            var itemId = formData["Id"].ToString();

            if (app?.IsMapping == true)
            {
                var documentNoField = generalJournalsDraftMapping.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentNo" && x.AppId == app.Id);
                var descriptionField = generalJournalsDraftMapping.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Description" && x.AppId == app.Id);
                var documentDateField = generalJournalsDraftMapping.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentDate" && x.AppId == app.Id);
                var dateOfPeriodField = generalJournalsDraftMapping.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DateOfPeriod" && x.AppId == app.Id);
                var totalAmountField = generalJournalsDraftMapping.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "TotalAmount" && x.AppId == app.Id);
                var vatPercentField = generalJournalsDraftMapping.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "VATPercent" && x.AppId == app.Id);
                var khIdField = generalJournalsDraftMapping.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "KhId" && x.AppId == app.Id);

                var mapping = new GeneralJournalsDraftDTO
                {
                    Id = Guid.NewGuid(),
                    AppId = app.Id,
                    DocumentNo = documentNoField != null && formData.ContainsKey(documentNoField.AppFiledKey ?? "")
                        ? formData[documentNoField.AppFiledKey ?? ""]?.ToString() : "",
                    Description = descriptionField != null && formData.ContainsKey(descriptionField.AppFiledKey ?? "")
                        ? formData[descriptionField.AppFiledKey ?? ""]?.ToString() : "",

                    DocumentDate = documentDateField != null && formData.ContainsKey(documentDateField.AppFiledKey ?? "")
                        ? DateTime.TryParse(formData[documentDateField.AppFiledKey ?? ""]?.ToString(), out var docDate) ? docDate : DateTime.Now
                        : DateTime.Now,

                    DateOfPeriod = dateOfPeriodField != null && formData.ContainsKey(dateOfPeriodField.AppFiledKey ?? "")
                        ? DateTime.TryParse(formData[dateOfPeriodField.AppFiledKey ?? ""]?.ToString(), out var datePeriod) ? datePeriod : DateTime.Now
                        : DateTime.Now,
                    TotalAmount = totalAmountField != null && formData.ContainsKey(totalAmountField.AppFiledKey ?? "")
                    ? decimal.TryParse(formData[totalAmountField.AppFiledKey ?? ""]?.ToString(), out var totalAmt) ? totalAmt : 0 : 0,
                    VATPercent = vatPercentField != null && formData.ContainsKey(vatPercentField.AppFiledKey ?? "")
                    ? decimal.TryParse(formData[vatPercentField.AppFiledKey ?? ""]?.ToString(), out var vat) ? vat : 0 : 0,
                    KhId = khIdField != null && formData.ContainsKey(khIdField.AppFiledKey ?? "")
                        ? Guid.TryParse(formData[khIdField.AppFiledKey ?? ""]?.ToString(), out var khId) ? khId : Guid.Empty : Guid.Empty,
                    DepartmentId = idUserCurrent,
                    Created = DateTime.Now,
                    Modified = DateTime.Now,
                    CreatedById = idUserCurrent,
                    ModifiedById = idUserCurrent,
                    CreatedBy = nameUserCurrent,
                    ModifiedBy = nameUserCurrent,
                    CreatedByFullName = nameUserCurrent,
                    ModifiedByFullName = nameUserCurrent,
                    Status = 0,
                    IdTableNew = itemId != null ? new Guid(itemId) : Guid.Empty,
                };

                if (detailField != null)
                {
                    var listApp = (await connection.QueryAsync<AppField>(
                        AppFieldSqlQueries.QueryGetAllAppFields,
                        transaction: tran
                    )).ToList();

                    var appDetail = listApp.FirstOrDefault(x =>
                        x.Key?.Equals(detailField.AppFiledKey, StringComparison.OrdinalIgnoreCase) == true);

                    var generalJournalsDraftMappingDetail = (await connection.QueryAsync<GeneralJournalsDraftMapping>(
                        GeneralJournalsDraftMappingQueries.QueryGetGeneralJournalsDraftMappingByAppId,
                        new { AppId = appDetail?.AppIdDetails ?? Guid.Empty },
                        tran
                    )).ToList();
                    var documentNoDetail = generalJournalsDraftMappingDetail.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentNo" && x.AppId == appDetail?.AppIdDetails);
                    var descriptionDetail = generalJournalsDraftMappingDetail.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Description" && x.AppId == appDetail?.AppIdDetails);
                    var documentDateDetail = generalJournalsDraftMappingDetail.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentDate" && x.AppId == appDetail?.AppIdDetails);
                    var dateOfPeriodDetail = generalJournalsDraftMappingDetail.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DateOfPeriod" && x.AppId == appDetail?.AppIdDetails);
                    var AmountDetail = generalJournalsDraftMappingDetail.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Amount" && x.AppId == appDetail?.AppIdDetails);

                    foreach (var item in detailList)
                    {
                        var json = JsonSerializer.Serialize(item);
                        var detailDict = JsonSerializer.Deserialize<Dictionary<string, object>>(json);

                        if (detailDict == null) continue;

                        var mappingDetail = new GeneralJournalDraftDetailsDTO
                        {
                            Id = Guid.NewGuid(),
                            GeneralJournalId = mapping.Id,
                            DocumentNo = documentNoDetail != null && detailDict.ContainsKey(documentNoDetail.AppFiledKey ?? "")
                                ? detailDict[documentNoDetail.AppFiledKey ?? ""]?.ToString() : "",
                            Description = descriptionDetail != null && detailDict.ContainsKey(descriptionDetail.AppFiledKey ?? "")
                                ? detailDict[descriptionDetail.AppFiledKey ?? ""]?.ToString() : "",
                            DocumentDate = documentDateDetail != null && detailDict.ContainsKey(documentDateDetail.AppFiledKey ?? "") &&
                                           DateTime.TryParse(detailDict[documentDateDetail.AppFiledKey ?? ""]?.ToString(), out var docDate1)
                                           ? docDate1 : DateTime.Now,
                            DateOfPeriod = dateOfPeriodDetail != null && detailDict.ContainsKey(dateOfPeriodDetail.AppFiledKey ?? "") &&
                                           DateTime.TryParse(detailDict[dateOfPeriodDetail.AppFiledKey ?? ""]?.ToString(), out var datePeriod1)
                                           ? datePeriod1 : DateTime.Now,
                            Amount = AmountDetail != null && detailDict.ContainsKey(AmountDetail.AppFiledKey ?? "") &&
                                     decimal.TryParse(detailDict[AmountDetail.AppFiledKey ?? ""]?.ToString(), out var amt)
                                     ? amt : 0,
                            KhId = mapping.KhId,
                            IsDeleted = false,
                            DepartmentId = idUserCurrent,
                            Created = DateTime.Now,
                            Modified = DateTime.Now,
                            CreatedById = idUserCurrent,
                            CreatedBy = nameUserCurrent,
                            CreatedByFullName = nameUserCurrent,
                        };

                        await connection.ExecuteAsync(GeneralJournalDraftDetailsQueries.QueryInsert, mappingDetail, tran);

                    }
                }
                await connection.ExecuteAsync(GeneralJournalsDraftQueries.QueryInsert, mapping, tran);
            }
            return new TemplateApi<InsertDataDTO>(null, null, "Thêm ánh xạ thành công", true, 0, 0, 0, 0);
        }
        catch (Exception e)
        {
            return new TemplateApi<InsertDataDTO>(null, null, "Không ánh xạ được dữ liệu." + e.Message, false, 0, 0, 0, 0);
        }

    }

    public Task<TemplateApi<WorkflowInstancesDTO>> InsertStepWorkFlow(IDbConnection connection, IDbTransaction tran, Guid itemId, Guid idUserCurrent, Guid? appId, Guid? documentId, Guid? documentInternalTextId, int step)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<dynamic>> FilterAndSortWorkflowDataAsync(IEnumerable<dynamic> data, Guid userId, List<Guid>? allowedUsers = null)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<WorkflowTemplateDTO>> UpdateStepWorkFlowOfApp(Guid idWorkFlowInstance, bool isTerminated, bool isRequestToChange, bool IsAssignment, string message, Guid idUserCurrent)
    {
        throw new NotImplementedException();
    }

    public async Task SendNotificationByDocumentAsync(IDbConnection connection, IDbTransaction tran, DocumentsIncomingText? documentsIncomingText, DocumentsInternalText? documentsInternalText, DocumentsOutgoingText? documentsOutgoingText, User user, User unitOfCreator, string HOST_URL)
    {
        string sourceName = "Không xác định";
        string referenceCode = string.Empty;
        string title = string.Empty;
        string baseUrl = string.Empty;
        Guid? documentIncomingTextId = null;
        Guid? documentInternalTextId = null;
        Guid? documentOutgoingTextId = null;

        if (documentsIncomingText != null)
        {
            sourceName = "Văn bản đến";

            referenceCode = documentsIncomingText?.ReferenceNumber ?? "N/A";

            documentIncomingTextId = documentsIncomingText?.Id;

            title = documentsIncomingText?.Name ?? sourceName;

            baseUrl = VAN_BAN_DEN_URL;

        }
        else if (documentsInternalText != null)
        {
            sourceName = "Văn bản nội bộ";

            referenceCode = documentsInternalText?.ReferenceNumber ?? "N/A";

            documentInternalTextId = documentsInternalText?.Id;

            title = documentsInternalText?.Name ?? sourceName;

            baseUrl = VAN_BAN_NOI_BO_URL;
        }
        else if (documentsOutgoingText != null)
        {
            sourceName = "Văn bản đi";

            referenceCode = documentsOutgoingText?.ReferenceNumber ?? "N/A";

            documentOutgoingTextId = documentsOutgoingText?.Id;

            title = documentsOutgoingText?.Name ?? sourceName;

            baseUrl = VAN_BAN_DI_URL;
        }

        await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
        {
            Id = Guid.NewGuid(),
            DocumentIncomingTextId = documentIncomingTextId,
            DocumentInternalTextId = documentInternalTextId,
            DocumentOutgoingTextId = documentOutgoingTextId,
            UserId = user.Id,
            Title = $@"[{sourceName}] - Đã chuyển tiếp - {referenceCode}",
            MainContent = $@"Văn bản {sourceName} (Mã: {referenceCode}) của {unitOfCreator.FullName} đã được chuyển tiếp đến bạn.",
            SenderId = unitOfCreator.Id,
            Url = baseUrl.Replace($"{HOST_URL}/", ""),
            IsRead = false,
            CreatedDate = DateTime.Now
        }, tran);

        await _hubContext.Clients.User(user.Id.ToString()).SendAsync("NewNotification");
    }

    public async Task<TemplateApi<WorkflowAppDTO>> GetListWorkflowAppByAppId(Guid appId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        var workLow = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = appId });
        var data = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = appId });


        return new Pagination().HandleGetByIdRespond(data.Adapt<WorkflowAppDTO>());
    }
    public async Task<TemplateApi<WorkflowAppDTO>> GetListWorkflowAppByAppId(Guid appId, Guid idTableNew)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        var workLow = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = idTableNew });
        
        var data = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = appId });
        if (workLow == null)
        {
            return new Pagination().HandleGetByIdRespond(data.Adapt<WorkflowAppDTO>());
        }
        data.UserId = workLow.CreatedById;
        
        return new Pagination().HandleGetByIdRespond(data.Adapt<WorkflowAppDTO>());
    }
    private async Task AddHistory(IDbConnection connection, IDbTransaction tran, Guid taskManagementId, string type, int? percentCompleted, DateTimeOffset? extendToDate, string status, string note, Guid idUserCurrent)
    {
        var addLog = new TaskManagementHistory()
        {
            Id = Guid.NewGuid(),
            TaskManagementId = taskManagementId,
            Type = type
        };
        if (percentCompleted != null && percentCompleted.HasValue) addLog.PercentCompleted = percentCompleted;
        if (!string.IsNullOrEmpty(status)) addLog.Status = status;
        if (!string.IsNullOrEmpty(note)) addLog.Note = note;
        if (extendToDate != null) addLog.ExtendToDate = extendToDate;

        await _auditService.SetAuditFields(addLog, idUserCurrent, true);

        await connection.ExecuteAsync(TaskManagementHistorySqlQueries.QueryInsertTaskManagementHistory, addLog, tran);
    }

    private async Task CreateApprovalTaskAsync(IDbConnection connection, IDbTransaction tran, Guid itemId, Guid parentTaskId, WorkflowInstances? workflowInstance, WorkflowStep step, App app, string title, string referenceCode, User userApprove, User userCurrent, string taskType)
    {
        var userMake = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = workflowInstance != null ? workflowInstance.CreatedById : userCurrent.Id }, tran) ?? throw new Exception("Không tìm thấy người tạo phiếu.");

        var task = new TaskManagementDTO
        {
            Id = Guid.NewGuid(),
            ParentTaskId = parentTaskId,
            AppId = app.Id,
            ItemId = itemId,
            WorkflowInstanceId = taskType == StatusConst.Task.TASKTYPE_TASKDRAFT ? null : workflowInstance.Id,
            WorkflowStepId = step != null ? taskType == StatusConst.Task.TASKTYPE_TASKDRAFT ? null : step.Id : null,
            TaskType = taskType,
            ProcessorId = userApprove.Id,
            MainAssigneeId = userApprove.Id,
            Type = 1,
            CriticalLevel = 1,
            ClassifyId = Guid.Parse("2ce7bc7d-28b2-4c53-b578-762aa5cc493e"),
            ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "TaskManagement", "T"),


            Name = taskType == StatusConst.Task.TASKTYPE_TASKDRAFT ? $"Có bản nháp – {title} - Cần xử lý" : step != null ? $"Cần phê duyệt {title} tại bước {step!.StepName}" : $"Có phiếu cần chờ {userApprove.FullName} phê duyệt",
            Content = taskType == StatusConst.Task.TASKTYPE_TASKDRAFT ? $"{title} ({referenceCode}) đang ở trạng thái bản nháp." : step != null ? $"{title} ({referenceCode}) đang chờ phê duyệt tại bước {step!.StepName} trong quy trình {app.AppName}." : $"{title} ({referenceCode}) đang chờ {userApprove.FullName} phê duyệt",
            FromDate = DateTime.Now,
            ToDate = step != null && step.DueDays.HasValue ? DateTime.Now.AddDays(step.DueDays.Value) : DateTime.Now,
            PercentCompleted = 0,
            Status = StatusConst.Task.NEW,
            IsSendMail = true,
            IsDeleted = false
        };

        _auditService.ApplyAuditFieldsFromUser(task, userMake, true);

        await connection.ExecuteAsync(TaskManagementSqlQueries.QueryInsert, task, tran);

        await AddHistory(connection, tran, task.Id, TaskManagementHistoriesType.CREATE, task.PercentCompleted, null, task.Status!, task.Content!, userApprove.Id);

        var unit = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetByIdUnit, new { Id = userApprove.UnitId }, tran) ?? throw new Exception("Người duyệt chưa được gán đơn vị/phòng ban.");

        var taskDepartment = new TaskDepartmentMapping
        {
            Id = Guid.NewGuid(),
            TaskManagementId = task.Id,
            DepartmentId = unit.Id,
            UserId = userApprove.Id,
            IsCoordinated = false,
            IsProcessed = false
        };

        _auditService.ApplyAuditFieldsFromUser(taskDepartment, userApprove, true);

        await connection.ExecuteAsync(TaskDepartmentSqlQueries.QueryInsert, taskDepartment, tran);
    }

    private async Task<Guid> CreateRootTaskAsync(IDbConnection connection, IDbTransaction tran, Guid appId, Guid itemId, string title, string referenceCode, User userCurrent)
    {
        var task = new TaskManagementDTO
        {
            Id = Guid.NewGuid(),
            ParentTaskId = null,
            AppId = appId,
            ItemId = itemId,

            TaskType = StatusConst.Task.TASKTYPE_ROOTTASK,
            CriticalLevel = 1,
            Type = 1,
            ClassifyId = Guid.Parse("2ce7bc7d-28b2-4c53-b578-762aa5cc493e"),

            ProcessorId = userCurrent.Id,
            MainAssigneeId = userCurrent.Id,
            ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "TaskManagement", "T"),

            Name = title,
            Content = $"Công việc gốc sinh từ phiếu {title} ({referenceCode})",

            FromDate = DateTime.Now,
            ToDate = DateTime.Now.AddDays(1),

            PercentCompleted = 0,
            Status = StatusConst.Task.NEW,

            IsSendMail = false,
            IsDeleted = false
        };

        _auditService.ApplyAuditFieldsFromUser(task, userCurrent, true);

        await connection.ExecuteAsync(TaskManagementSqlQueries.QueryInsert, task, tran);

        await AddHistory(connection, tran, task.Id, TaskManagementHistoriesType.CREATE, task.PercentCompleted, null, task.Status!, task.Content!, userCurrent.Id);

        var unit = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetByIdUnit, new { Id = userCurrent.UnitId }, tran) ?? throw new Exception("Người duyệt chưa được gán đơn vị/phòng ban.");

        var taskDepartment = new TaskDepartmentMapping
        {
            Id = Guid.NewGuid(),
            TaskManagementId = task.Id,
            DepartmentId = unit.Id,
            UserId = userCurrent.Id,
            IsCoordinated = false,
            IsProcessed = false
        };

        _auditService.ApplyAuditFieldsFromUser(taskDepartment, userCurrent, true);

        await connection.ExecuteAsync(TaskDepartmentSqlQueries.QueryInsert, taskDepartment, tran);

        return task.Id;
    }

    private async Task<Guid> CreateWorkflowContainerTaskAsync(IDbConnection connection, IDbTransaction tran, Guid appId, Guid itemId, Guid parentTaskId, string title, User userCurrent)
    {
        var task = new TaskManagementDTO
        {
            Id = Guid.NewGuid(),
            ParentTaskId = parentTaskId,
            AppId = appId,
            ItemId = itemId,

            TaskType = StatusConst.Task.TASKTYPE_ROOTTASKWORKFLOW,
            CriticalLevel = 1,
            Type = 1,
            ClassifyId = Guid.Parse("2ce7bc7d-28b2-4c53-b578-762aa5cc493e"),

            Name = title,
            ProcessorId = userCurrent.Id,
            MainAssigneeId = userCurrent.Id,

            FromDate = DateTime.Now,
            ToDate = DateTime.Now.AddDays(1),

            PercentCompleted = 0,
            Status = StatusConst.Task.NEW,

            IsSendMail = false,
            IsDeleted = false
        };

        _auditService.ApplyAuditFieldsFromUser(task, userCurrent, true);

        await connection.ExecuteAsync(TaskManagementSqlQueries.QueryInsert, task, tran);

        await AddHistory(connection, tran, task.Id, TaskManagementHistoriesType.CREATE, task.PercentCompleted, null, task.Status!, task.Content!, userCurrent.Id);

        var unit = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetByIdUnit, new { Id = userCurrent.UnitId }, tran) ?? throw new Exception("Người duyệt chưa được gán đơn vị/phòng ban.");

        var taskDepartment = new TaskDepartmentMapping
        {
            Id = Guid.NewGuid(),
            TaskManagementId = task.Id,
            DepartmentId = unit.Id,
            UserId = userCurrent.Id,
            IsCoordinated = false,
            IsProcessed = false
        };

        _auditService.ApplyAuditFieldsFromUser(taskDepartment, userCurrent, true);

        await connection.ExecuteAsync(TaskDepartmentSqlQueries.QueryInsert, taskDepartment, tran);

        return task.Id;
    }

    private async Task<Guid> CompleteTasksByTypeAsync(IDbConnection connection, IDbTransaction tran, Guid itemId, string taskType, User userCurrent)
    {
        var task = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetTaskByTaskType, new { ItemId = itemId, TaskType = taskType }, tran);

        if (task == null)
            return Guid.Empty;

        if (task.ParentTaskId.HasValue == false)
            return Guid.Empty;


        await connection.ExecuteAsync(TaskManagementSqlQueries.QueryUpdateStatus, new
        {
            Id = task.Id,
            Status = StatusConst.Task.COMPLETED,
            PercentCompleted = 100,
            Modified = DateTime.Now,
            ModifiedById = userCurrent.Id,
            ModifiedBy = userCurrent.FullName,
            ModifiedByFullName = userCurrent.FullName,
        }, tran);

        await AddHistory(connection, tran, task.Id, TaskManagementHistoriesType.UPDATE, 100, null, task.Status!, "Hoàn thành công việc", userCurrent.Id);

        return task.ParentTaskId.Value;

    }




}