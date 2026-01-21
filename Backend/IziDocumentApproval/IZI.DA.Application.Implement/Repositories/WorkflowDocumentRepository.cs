using Dapper;
using DPD.HR.Application.Queries.Queries;
using DPD.HumanResources.Interface.Interfaces;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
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
using System.Threading.Channels;

namespace DPD.HR.Application.Implement.Repositories;

public class WorkflowDocumentRepository : IWorkflowDocumentRepository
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

    public WorkflowDocumentRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService, IEmailTemplateRepository emailTemplateRepository, IHubContext<NotificationHub> hubContext)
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

    public async Task<TemplateApi<ValidApproversDTO>> GetValidApproversAsync(Guid itemId, string typeDocument, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var instance = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstances>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId }, tran);

            if (instance == null || instance.CurrentStepId == Guid.Empty)
            {
                var workflowApp = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = itemId }, tran);

                if (workflowApp == null)
                {
                    throw new Exception("Văn bản không tồn tại quy trình!");
                }

                var template = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = workflowApp.TemplateId }, tran);

                if (template == null)
                {
                    throw new Exception("Mẫu quy trình không tồn tại!");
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

    public async Task<TemplateApi<WorkflowDocumentInstancesDTO>> ResubmitWorkflowAsync(Guid itemId, string typeDocument, Guid idUserCurrent, Guid templateId, Guid userIdApprove, string message)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var workflowIntance = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstances>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId }, tran);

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

            var firstStep = (await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = template.Id }, tran));

            if (firstStep == null)
            {
                throw new Exception("Quy trình chưa có bước nào!");
            }

            var nextUser = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userIdApprove }, transaction: tran));

            var nextUserListUnit = (await connection.QueryAsync<Unit>(UserSqlQueries.GetUserUnitByUserId, new { UserId = userIdApprove }, transaction: tran));

            if (nextUser == null)
            {
                throw new Exception("Không tìm thấy người duyệt được chọn. Vui lòng kiểm tra lại!");
            }
            else if (firstStep.Status == StatusConst.WORKFLOWSTEP.UNIT && !nextUserListUnit.Any(e => e.Id == firstStep.UnitAssignId))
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

            var userCurrent = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran));

            if (userCurrent == null)
            {
                throw new Exception("Phiên đăng nhập không hợp lệ. Vui lòng kiểm tra lại!");
            }

            WorkflowDocumentInstances workflowInstance = new WorkflowDocumentInstances()
            {
                Id = workflowIntance.Id,
                CurrentStepId = firstStep.Id,
                TemplateId = workflowIntance.TemplateId,
                ItemId = itemId,
                UserId = nextUser.Id,
                TypeDocument = workflowIntance.TypeDocument,
                InstancesName = firstStep.StepName,
                InstancesCode = null,
                Message = message,
                Round = workflowIntance.Round,
                IsCompleted = false,
                IsTerminated = false,
                IsRequestToChange = false,
                IsAssignment = false,
                ApprovalDate = firstStep.DueDays.HasValue ? DateTime.Now.AddDays(firstStep.DueDays.Value) : null
            };
            await _auditService.SetAuditFields(workflowInstance, idUserCurrent, true);

            await connection.ExecuteAsync(WorkflowDocumentInstancesSqlQueries.QueryUpdate, workflowInstance, tran);

            WorkflowDocumentHistory WorkflowDocumentHistory = new WorkflowDocumentHistory()
            {
                Id = Guid.NewGuid(),
                WorkFlowInstanceId = workflowInstance.Id,
                CurrentStepId = workflowInstance.CurrentStepId,
                UserAssignmentId = null,
                UserId = nextUser.Id,
                TypeDocument = workflowInstance.TypeDocument,
                Action = firstStep.StepName,
                Note = userCurrent.FullName + " đã thực hiện chỉnh sửa dữ liệu và gửi dữ liệu đi cho " + nextUser.FullName,
                Message = message,
                Round = workflowInstance.Round,
                IsCompleted = workflowInstance.IsCompleted,
                IsTerminated = workflowInstance.IsTerminated,
                IsRequestToChange = workflowInstance.IsRequestToChange,
                IsAssignment = workflowInstance.IsAssignment,
            };
            await _auditService.SetAuditFields(WorkflowDocumentHistory, idUserCurrent, true);
            await connection.ExecuteAsync(WorkflowDocumentHistorySqlQueries.QueryInsert, WorkflowDocumentHistory, tran);


            #region ===[ Email ]=============================================================
            dynamic getDocument = null;
            dynamic url = null;
            string tableName = "";

            if (typeDocument == StatusConst.Document.DOCUMENT_IN.ToString())
            {
                getDocument = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingText>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById, new { Id = itemId }, tran);
                url = await connection.QueryFirstOrDefaultAsync<dynamic>(@"SELECT Url, MenuName FROM MappingMenu WHERE IdMenu = @IdMenu", new { IdMenu = Guid.Parse("9361784A-37EE-4FCC-B69F-81103C5350F3") }, tran);
                tableName = "DocumentsIncomingText";
            }
            else if (typeDocument == StatusConst.Document.DOCUMENT_OUT.ToString())
            {
                getDocument = await connection.QueryFirstOrDefaultAsync<DocumentsOutgoingText>(DocumentsOutgoingTextQueries.QueryGetDocumentsOutgoingTextById, new { Id = itemId }, tran);
                url = await connection.QueryFirstOrDefaultAsync<dynamic>(@"SELECT Url, MenuName FROM MappingMenu WHERE IdMenu = @IdMenu", new { IdMenu = Guid.Parse("BDA006B8-F7A3-4C8F-88AA-274410383DB8") }, tran);
                tableName = "DocumentsOutgoingText";
            }
            else if (typeDocument == StatusConst.Document.DOCUMENT_INTERNAL.ToString())
            {

                getDocument = await connection.QueryFirstOrDefaultAsync<DocumentsInternalText>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = itemId }, tran);
                url = await connection.QueryFirstOrDefaultAsync<dynamic>(@"SELECT Url, MenuName FROM MappingMenu WHERE IdMenu = @IdMenu", new { IdMenu = Guid.Parse("7D11BACD-6B67-471D-8293-CA526045F7D8") }, tran);
                tableName = "DocumentsInternalText";
            }

            var sourceName = getDocument!.Name!;

            var queryBaseUrl = url.Url;

            if (string.IsNullOrWhiteSpace(queryBaseUrl))
            {
                throw new Exception($"Không tìm thấy URL của văn bản {getDocument.Name} trong Menu!");
            }

            var baseUrl = $"{HOST_URL}{queryBaseUrl}";

            var dataDynamic = await connection.QueryFirstOrDefaultAsync<dynamic>($@"SELECT [ReferenceNumber], [Name] FROM [{tableName}] WHERE [Id] = @Id", new { Id = itemId }, tran);

            if (dataDynamic == null)
            {
                throw new Exception($"Không tìm thấy dữ liệu phiếu trong bảng {tableName}!");
            }

            var referenceCode = dataDynamic.ReferenceNumber ?? "N/A";

            var title = dataDynamic.Name ?? sourceName;

            var emailRecipients = new List<(string Email, string Subject, string Body)>();


            var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                templateCode: StatusConst.App.TEMPLATE_CODE_APPROVAL,
                receiverName: nextUser.FullName,
                senderName: userCurrent.FullName,
                itemCode: referenceCode,
                itemTitle: title,
                message: message,
                linkToSystem: baseUrl,
                appName: url.MenuName);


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

            #endregion

            await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
            {
                Id = Guid.NewGuid(),
                DocumentIncomingTextId = typeDocument == StatusConst.Document.DOCUMENT_IN.ToString() ? itemId : null,
                DocumentOutgoingTextId = typeDocument == StatusConst.Document.DOCUMENT_OUT.ToString() ? itemId : null,
                DocumentInternalTextId = typeDocument == StatusConst.Document.DOCUMENT_INTERNAL.ToString() ? itemId : null,
                UserId = nextUser.Id,
                SenderId = userCurrent.Id,
                Title = $"[{url.MenuName}] - {title} - {referenceCode} - Cần phê duyệt",
                MainContent = $"Bạn có một phiếu {sourceName} (Mã: {referenceCode}) cần phê duyệt.",
                Url = baseUrl.Replace($"{HOST_URL}/", ""),
                IsRead = false,
                CreatedDate = DateTime.Now
            }, transaction: tran);

            await _hubContext.Clients.User(nextUser.Id.ToString()).SendAsync("NewNotification");

            tran.Commit();

            return new TemplateApi<WorkflowDocumentInstancesDTO>(null, null, "Gửi duyệt lại dữ liệu quy trình thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<TemplateApi<WorkflowDocumentInstancesDTO>> InsertStepWorkFlowOfApp(string typeDocument, Guid itemId, Guid idUserCurrent, Guid templateId, Guid userIdApprove, string message)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var workflowIntance = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstances>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId }, tran);

            if (workflowIntance != null)
            {
                throw new Exception("Dòng dữ liệu này đã tồn tại trong quy trình!");
            }

            var template = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = templateId }, tran);

            if (template == null)
            {
                throw new Exception("Quy trình không tồn tại!");
            }

            var firstStep = (await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = template.Id }, tran));

            if (firstStep == null)
            {
                throw new Exception("Quy trình chưa có bước nào!");
            }

            var user = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userIdApprove }, transaction: tran));

            var nextUserListUnit = (await connection.QueryAsync<Unit>(UserSqlQueries.GetUserUnitByUserId, new { UserId = userIdApprove }, transaction: tran));

            if (user == null)
            {
                throw new Exception("Không tìm thấy người duyệt được chọn. Vui lòng kiểm tra lại!");
            }
            else if (firstStep.Status == StatusConst.WORKFLOWSTEP.UNIT && !nextUserListUnit.Any(e => e.Id == firstStep.UnitAssignId))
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

            WorkflowDocumentInstances workflowInstance = new WorkflowDocumentInstances()
            {
                Id = Guid.NewGuid(),
                CurrentStepId = firstStep.Id,
                TemplateId = templateId,
                ItemId = itemId,
                UserId = user.Id,
                TypeDocument = typeDocument,
                InstancesName = firstStep.StepName,
                InstancesCode = null,
                Message = message,
                Round = 1,
                IsCompleted = false,
                IsTerminated = false,
                IsRequestToChange = false,
                IsAssignment = false,
                ApprovalDate = firstStep.DueDays.HasValue ? DateTime.Now.AddDays(firstStep.DueDays.Value) : null
            };

            await _auditService.SetAuditFields(workflowInstance, idUserCurrent, true);

            await connection.ExecuteAsync(WorkflowDocumentInstancesSqlQueries.QueryInsert, workflowInstance, tran);


            var userCurrent = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran));

            var nextUser = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userIdApprove }, transaction: tran));

            if (nextUser == null || userCurrent == null)
            {
                throw new Exception("Không tìm thấy người duyệt hoặc người tạo được chọn. Vui lòng kiểm tra lại!");
            }

            WorkflowDocumentHistory WorkflowDocumentHistory = new WorkflowDocumentHistory()
            {
                Id = Guid.NewGuid(),
                WorkFlowInstanceId = workflowInstance.Id,
                CurrentStepId = Guid.Empty,
                UserAssignmentId = null,
                UserId = userCurrent.Id,
                TypeDocument = workflowInstance.TypeDocument,
                Action = "Bắt đầu quy trình",
                Note = "Từ " + userCurrent.FullName + " gửi đến " + nextUser.FullName,
                Message = message,
                Round = workflowInstance.Round,
                IsCompleted = workflowInstance.IsCompleted,
                IsTerminated = workflowInstance.IsTerminated,
                IsRequestToChange = workflowInstance.IsRequestToChange,
                IsAssignment = workflowInstance.IsAssignment,
            };
            await _auditService.SetAuditFields(WorkflowDocumentHistory, idUserCurrent, true);
            await connection.ExecuteAsync(WorkflowDocumentHistorySqlQueries.QueryInsert, WorkflowDocumentHistory, tran);


            #region ===[ Email ]=============================================================
            dynamic getDocument = null;
            dynamic url = null;
            string tableName = "";

            if (typeDocument == StatusConst.Document.DOCUMENT_IN.ToString())
            {
                getDocument = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingText>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById, new { Id = itemId }, tran);
                url = await connection.QueryFirstOrDefaultAsync<dynamic>(@"SELECT Url, MenuName FROM MappingMenu WHERE IdMenu = @IdMenu", new { IdMenu = Guid.Parse("9361784A-37EE-4FCC-B69F-81103C5350F3") }, tran);
                tableName = "DocumentsIncomingText";
            }
            else if (typeDocument == StatusConst.Document.DOCUMENT_OUT.ToString())
            {
                getDocument = await connection.QueryFirstOrDefaultAsync<DocumentsOutgoingText>(DocumentsOutgoingTextQueries.QueryGetDocumentsOutgoingTextById, new { Id = itemId }, tran);
                url = await connection.QueryFirstOrDefaultAsync<dynamic>(@"SELECT Url, MenuName FROM MappingMenu WHERE IdMenu = @IdMenu", new { IdMenu = Guid.Parse("BDA006B8-F7A3-4C8F-88AA-274410383DB8") }, tran);
                tableName = "DocumentsOutgoingText";
            }
            else if (typeDocument == StatusConst.Document.DOCUMENT_INTERNAL.ToString())
            {

                getDocument = await connection.QueryFirstOrDefaultAsync<DocumentsInternalText>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = itemId }, tran);
                url = await connection.QueryFirstOrDefaultAsync<dynamic>(@"SELECT Url, MenuName FROM MappingMenu WHERE IdMenu = @IdMenu", new { IdMenu = Guid.Parse("7D11BACD-6B67-471D-8293-CA526045F7D8") }, tran);
                tableName = "DocumentsInternalText";
            }

            var sourceName = getDocument.Name!;

            var queryBaseUrl = url.Url;

            if (string.IsNullOrWhiteSpace(queryBaseUrl))
            {
                throw new Exception($"Không tìm thấy URL của văn bản {getDocument.Name} trong Menu!");
            }

            var baseUrl = $"{HOST_URL}{queryBaseUrl}";

            var dataDynamic = await connection.QueryFirstOrDefaultAsync<dynamic>($@"SELECT [ReferenceNumber], [Name] FROM [{tableName}] WHERE [Id] = @Id", new { Id = itemId }, tran);

            if (dataDynamic == null)
            {
                throw new Exception($"Không tìm thấy dữ liệu phiếu trong bảng {tableName}!");
            }

            var referenceCode = dataDynamic.ReferenceNumber ?? "N/A";

            var title = dataDynamic.Name ?? sourceName;

            var emailRecipients = new List<(string Email, string Subject, string Body)>();


            var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                templateCode: StatusConst.App.TEMPLATE_CODE_APPROVAL,
                receiverName: nextUser.FullName,
                senderName: userCurrent.FullName,
                itemCode: referenceCode,
                itemTitle: title,
                message: message,
                linkToSystem: baseUrl,
                appName: url.MenuName);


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
            #endregion


            await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
            {
                Id = Guid.NewGuid(),
                DocumentIncomingTextId = typeDocument == StatusConst.Document.DOCUMENT_IN.ToString() ? itemId : null,
                DocumentOutgoingTextId = typeDocument == StatusConst.Document.DOCUMENT_OUT.ToString() ? itemId : null,
                DocumentInternalTextId = typeDocument == StatusConst.Document.DOCUMENT_INTERNAL.ToString() ? itemId : null,
                UserId = nextUser.Id,
                SenderId = userCurrent.Id,
                Title = $"[{url.MenuName}] - {title} - {referenceCode} - Cần phê duyệt",
                MainContent = $"Bạn có một phiếu {sourceName} (Mã: {referenceCode}) cần phê duyệt.",
                Url = baseUrl.Replace($"{HOST_URL}/", ""),
                IsRead = false,
                CreatedDate = DateTime.Now
            }, transaction: tran);

            await _hubContext.Clients.User(nextUser.Id.ToString()).SendAsync("NewNotification");

            tran.Commit();

            return new TemplateApi<WorkflowDocumentInstancesDTO>(null, null, "Gửi duyệt thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<TemplateApi<WorkflowTemplateDTO>> UpdateStepWorkFlow(string typeDocument, Guid itemId, Guid? userIdApprove, bool isTerminated, bool isRequestToChange, bool isAssignment, string message, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var instance = (await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstances>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId }, transaction: tran));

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
            else if (instance.UserId != idUserCurrent)
            {
                throw new Exception("Bạn không có quyền thao tác trên dữ liệu này!");
            }

            var steps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = instance.TemplateId }, tran));

            if (steps == null || steps.Count() == 0)
            {
                throw new Exception("Quy trình của phiếu này hiện tại chưa có bước nào!");
            }
            else if (steps.LastOrDefault() == null)
            {
                throw new Exception("Quy trình của phiếu này hiện tại chưa có bước nào!");
            }

            var currentStep = steps.Where(e => e.Id == instance.CurrentStepId).FirstOrDefault();

            if (currentStep == null)
            {
                throw new Exception("Bước hiện tại của dữ liệu này không tồn tại!");
            }



            dynamic getDocument = null;
            dynamic url = null;
            string tableName = "";

            if (typeDocument == StatusConst.Document.DOCUMENT_IN.ToString())
            {
                getDocument = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingText>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById, new { Id = itemId }, tran);
                url = await connection.QueryFirstOrDefaultAsync<dynamic>(@"SELECT Url, MenuName FROM MappingMenu WHERE IdMenu = @IdMenu", new { IdMenu = Guid.Parse("9361784A-37EE-4FCC-B69F-81103C5350F3") }, tran);
                tableName = "DocumentsIncomingText";
            }
            else if (typeDocument == StatusConst.Document.DOCUMENT_OUT.ToString())
            {
                getDocument = await connection.QueryFirstOrDefaultAsync<DocumentsOutgoingText>(DocumentsOutgoingTextQueries.QueryGetDocumentsOutgoingTextById, new { Id = itemId }, tran);
                url = await connection.QueryFirstOrDefaultAsync<dynamic>(@"SELECT Url, MenuName FROM MappingMenu WHERE IdMenu = @IdMenu", new { IdMenu = Guid.Parse("BDA006B8-F7A3-4C8F-88AA-274410383DB8") }, tran);
                tableName = "DocumentsOutgoingText";
            }
            else if (typeDocument == StatusConst.Document.DOCUMENT_INTERNAL.ToString())
            {

                getDocument = await connection.QueryFirstOrDefaultAsync<DocumentsInternalText>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = itemId }, tran);
                url = await connection.QueryFirstOrDefaultAsync<dynamic>(@"SELECT Url, MenuName FROM MappingMenu WHERE IdMenu = @IdMenu", new { IdMenu = Guid.Parse("7D11BACD-6B67-471D-8293-CA526045F7D8") }, tran);
                tableName = "DocumentsInternalText";
            }

            var sourceName = getDocument.Name!;

            var queryBaseUrl = url.Url;

            if (string.IsNullOrWhiteSpace(queryBaseUrl))
            {
                throw new Exception($"Không tìm thấy URL của văn bản {getDocument.Name} trong Menu!");
            }

            var baseUrl = $"{HOST_URL}{queryBaseUrl}";

            var dataDynamic = await connection.QueryFirstOrDefaultAsync<dynamic>($@"SELECT [ReferenceNumber], [Name] FROM [{tableName}] WHERE [Id] = @Id", new { Id = itemId }, tran);

            if (dataDynamic == null)
            {
                throw new Exception($"Không tìm thấy dữ liệu phiếu trong bảng {tableName}!");
            }

            var referenceCode = dataDynamic.ReferenceNumber ?? "N/A";

            var title = dataDynamic.Name ?? sourceName;


            WorkflowDocumentHistory WorkflowDocumentHistory = new WorkflowDocumentHistory()
            {
                Id = Guid.NewGuid(),
                CurrentStepId = currentStep.Id,
                WorkFlowInstanceId = instance.Id,
                UserAssignmentId = null,
                TypeDocument = instance.TypeDocument,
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

            var creator = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = instance.CreatedById }, tran);

            if (creator == null)
            {
                throw new Exception("Không tìm thấy người tạo phiếu này. Vui lòng kiểm tra lại!");
            }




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

                WorkflowDocumentHistory.CurrentStepId = currentStep.Id;
                WorkflowDocumentHistory.Action = currentStep.StepName + " - Từ chối phê duyệt";
                WorkflowDocumentHistory.Note = userCurrent.FullName + " đã từ chối phê duyệt";
                WorkflowDocumentHistory.IsCompleted = false;
                WorkflowDocumentHistory.IsTerminated = true;
                WorkflowDocumentHistory.IsRequestToChange = false;
                WorkflowDocumentHistory.IsAssignment = false;

                var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                templateCode: StatusConst.App.TEMPLATE_CODE_TERMINATED,
                receiverName: creator.FullName,
                senderName: userCurrent.FullName,
                itemCode: referenceCode,
                itemTitle: title,
                message: message,
                linkToSystem: baseUrl,
                appName: url.MenuName);


                emailRecipients.Add((
                    creator.Id,
                    userCurrent.Id,
                    creator.Email,
                    emailTemplate.Payload.Subject,
                    emailTemplate.Payload.BodyHTML,
                    $"Phiếu {sourceName} (Mã: {referenceCode}) của bạn đã bị từ chối. Lý do: {message}"));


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

                WorkflowDocumentHistory.CurrentStepId = currentStep.Id;
                WorkflowDocumentHistory.Action = currentStep.StepName + " - Yêu cầu chỉnh sửa";
                WorkflowDocumentHistory.Note = userCurrent.FullName + " đã yêu cầu chỉnh sửa";
                WorkflowDocumentHistory.IsCompleted = false;
                WorkflowDocumentHistory.IsTerminated = false;
                WorkflowDocumentHistory.IsRequestToChange = true;
                WorkflowDocumentHistory.IsAssignment = false;

                var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                    templateCode: StatusConst.App.TEMPLATE_CODE_REQUESTCHANGE,
                    receiverName: creator.FullName,
                    senderName: userCurrent.FullName,
                    itemCode: referenceCode,
                    itemTitle: title,
                    message: message,
                    linkToSystem: baseUrl,
                    appName: url.MenuName);

                emailRecipients.Add((
                    creator.Id,
                    userCurrent.Id,
                    creator.Email,
                    emailTemplate.Payload.Subject,
                    emailTemplate.Payload.BodyHTML,
                    $"Phiếu {sourceName} (Mã: {referenceCode}) được yêu cầu chỉnh sửa bởi {userCurrent.FullName}."));

            }
            else if (isAssignment == true)
            {
                if (!userIdApprove.HasValue)
                {
                    throw new Exception("Vui lòng chọn người cần ủy quyền!");
                }

                var delegateUser = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userIdApprove.Value }, transaction: tran));

                if (delegateUser == null)
                {
                    throw new Exception("Người ủy quyền không tồn tại trong hệ thống!");
                }

                instance.IsCompleted = false;
                instance.IsTerminated = false;
                instance.IsRequestToChange = false;
                instance.IsAssignment = true;
                instance.Message = message;
                instance.UserId = userIdApprove;

                WorkflowDocumentHistory.CurrentStepId = currentStep.Id;
                WorkflowDocumentHistory.Action = currentStep.StepName + " - Ủy quyền";
                WorkflowDocumentHistory.Note = userCurrent.FullName + " đã ủy quyền phê duyệt cho " + delegateUser.FullName;
                WorkflowDocumentHistory.IsCompleted = false;
                WorkflowDocumentHistory.IsTerminated = false;
                WorkflowDocumentHistory.IsRequestToChange = false;
                WorkflowDocumentHistory.IsAssignment = true;
                WorkflowDocumentHistory.UserAssignmentId = userIdApprove;

                var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                    templateCode: StatusConst.App.TEMPLATE_CODE_ASSIGNMENT,
                    receiverName: delegateUser.FullName,
                    senderName: userCurrent.FullName,
                    itemCode: referenceCode,
                    itemTitle: title,
                    message: message,
                    linkToSystem: baseUrl,
                    appName: url.MenuName);

                emailRecipients.Add((
                    delegateUser.Id,
                    userCurrent.Id,
                    delegateUser.Email,
                    emailTemplate.Payload.Subject,
                    emailTemplate.Payload.BodyHTML,
                    $"Bạn được ủy quyền phê duyệt phiếu {sourceName} (Mã: {referenceCode})."));


            }
            else if (currentStep.Id == steps.LastOrDefault()!.Id)
            {
                instance.CurrentStepId = Guid.Empty;
                instance.UserId = Guid.Empty;
                instance.IsCompleted = true;
                instance.IsTerminated = false;
                instance.IsRequestToChange = false;
                instance.IsAssignment = false;
                instance.Message = message;
                instance.InstancesName = "Hoàn tất";

                WorkflowDocumentHistory.CurrentStepId = steps.LastOrDefault()!.Id;
                WorkflowDocumentHistory.Action = steps.LastOrDefault()!.StepName + " - Hoàn tất";
                WorkflowDocumentHistory.Note = userCurrent.FullName + " đã hoàn tất phiếu";
                WorkflowDocumentHistory.IsCompleted = true;
                WorkflowDocumentHistory.IsTerminated = false;
                WorkflowDocumentHistory.IsRequestToChange = false;
                WorkflowDocumentHistory.IsAssignment = false;

                var emailTemplate = await _emailTemplateRepository.GetByTemplateCodeAsync(
                    templateCode: StatusConst.App.TEMPLATE_CODE_COMPLETED,
                    receiverName: creator.FullName,
                    senderName: userCurrent.FullName,
                    itemCode: referenceCode,
                    itemTitle: title,
                    message: message,
                    linkToSystem: baseUrl,
                    appName: url.MenuName);

                emailRecipients.Add((
                    creator.Id,
                    userCurrent.Id,
                    creator.Email,
                    emailTemplate.Payload.Subject,
                    emailTemplate.Payload.BodyHTML,
                    $"Phiếu {sourceName} (Mã: {referenceCode}) của bạn đã hoàn tất quy trình phê duyệt."));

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

                var nextStep = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateIdAndStepOrder, new { TemplateId = instance.TemplateId, StepOrder = currentStep.StepOrder + 1 }, transaction: tran);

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

                instance.IsCompleted = false;
                instance.IsTerminated = false;
                instance.IsRequestToChange = false;
                instance.IsAssignment = false;
                instance.UserId = nextUser.Id;
                instance.CurrentStepId = nextStep.Id;
                instance.InstancesName = nextStep.StepName;

                WorkflowDocumentHistory.CurrentStepId = currentStep.Id;
                WorkflowDocumentHistory.Action = "Từ bước: " + currentStep.StepName + " -> Đến bước: " + nextStep.StepName;
                WorkflowDocumentHistory.Note = userCurrent.FullName + " thực hiện chuyển tiếp bước đến " + nextUser.FullName;
                WorkflowDocumentHistory.IsCompleted = false;
                WorkflowDocumentHistory.IsTerminated = false;
                WorkflowDocumentHistory.IsRequestToChange = false;
                WorkflowDocumentHistory.IsAssignment = false;
                WorkflowDocumentHistory.UserId = idUserCurrent;

                // Email người duyệt kế
                var emailTemplate1 = await _emailTemplateRepository.GetByTemplateCodeAsync(
                    templateCode: StatusConst.App.TEMPLATE_CODE_APPROVAL,
                    receiverName: nextUser.FullName,
                    senderName: userCurrent.FullName,
                    itemCode: referenceCode,
                    itemTitle: title,
                    message: message,
                    linkToSystem: baseUrl,
                    appName: url.MenuName,
                    nextApprover: nextUser.FullName);

                emailRecipients.Add((
                    nextUser.Id,
                    userCurrent.Id,
                    nextUser.Email,
                    emailTemplate1.Payload.Subject,
                    emailTemplate1.Payload.BodyHTML,
                    $"Bạn có một phiếu {sourceName} (Mã: {referenceCode}) cần phê duyệt."));



                // Email người tạo phiếu
                var emailTemplate2 = await _emailTemplateRepository.GetByTemplateCodeAsync(
                    templateCode: StatusConst.App.TEMPLATE_CODE_APPROVAL,
                    receiverName: creator.FullName,
                    senderName: userCurrent.FullName,
                    itemCode: referenceCode,
                    itemTitle: title,
                    message: message,
                    linkToSystem: baseUrl,
                    appName: url.MenuName,
                    nextApprover: nextUser.FullName);

                emailRecipients.Add((
                    creator.Id,
                    userCurrent.Id,
                    creator.Email,
                    emailTemplate2.Payload.Subject,
                    emailTemplate2.Payload.BodyHTML,
                    $"Phiếu {sourceName} (Mã: {referenceCode}) đã được chuyển tiếp cho {nextUser.FullName} để phê duyệt."));
            }


            await _auditService.SetAuditFields(instance, idUserCurrent, false);
            await connection.ExecuteAsync(WorkflowDocumentInstancesSqlQueries.QueryUpdate, instance, tran);

            await _auditService.SetAuditFields(WorkflowDocumentHistory, idUserCurrent, true);
            await connection.ExecuteAsync(WorkflowDocumentHistorySqlQueries.QueryInsert, WorkflowDocumentHistory, tran);


            tran.Commit();

            foreach (var (ReceiverId, SenderId, Email, Subject, Body, NotificationBody) in emailRecipients)
            {
                if (string.IsNullOrWhiteSpace(Email))
                    continue;

                // Gửi mail
                await _channel.Writer.WriteAsync(new EmailMessage
                {
                    To = Email,
                    Subject = Subject,
                    Body = Body
                });

                // Ghi notification
                await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
                {
                    Id = Guid.NewGuid(),
                    DocumentIncomingTextId = typeDocument == StatusConst.Document.DOCUMENT_IN.ToString() ? itemId : null,
                    DocumentOutgoingTextId = typeDocument == StatusConst.Document.DOCUMENT_OUT.ToString() ? itemId : null,
                    DocumentInternalTextId = typeDocument == StatusConst.Document.DOCUMENT_INTERNAL.ToString() ? itemId : null,
                    UserId = ReceiverId,
                    SenderId = SenderId,
                    Title = Subject,
                    MainContent = NotificationBody,
                    Url = baseUrl.Replace($"{HOST_URL}/", ""),
                    IsRead = false,
                    CreatedDate = DateTime.Now
                }, transaction: tran);

                await _hubContext.Clients.User(ReceiverId.ToString()).SendAsync("NewNotification");
            }

            return new TemplateApi<WorkflowTemplateDTO>(null, null, "Phê duyệt thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<WorkflowTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }



    public async Task<List<dynamic>> FilterAndSortItemData(IDbConnection connection, IEnumerable<dynamic> datas, Guid idUserCurrent, bool isAdminOrUserRequest, int typeGet = StatusConst.App.TYPE_GET_TODO)
    {
        var WorkflowDocumentInstances = (await connection.QueryAsync<WorkflowDocumentInstances>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemIds, new { ItemIds = datas.Select(e => e.Id).ToList() })).ToList();

        var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent });

        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent })).ToList();

        return await AssignValueToIListItem(datas, WorkflowDocumentInstances, isAdminOrUserRequest, user, roles, typeGet);
    }


    private async Task<List<dynamic>> AssignValueToIListItem(
        IEnumerable<dynamic> data,
        IReadOnlyCollection<WorkflowDocumentInstances> WorkflowDocumentInstances,
        bool isAdminOrUserRequest,
        User user,
        IReadOnlyCollection<Role> roles,
        int typeGet
    )
    {
        var filteredData = new List<dynamic>();

        foreach (var item in data)
        {
            if (typeGet == StatusConst.App.TYPE_GET_TODO)
            {
                var result = await SetValueToItem(item, WorkflowDocumentInstances, isAdminOrUserRequest, user, roles);

                if (result is not null)
                {
                    filteredData.Add(result);
                }
            }
            else if (typeGet == StatusConst.App.TYPE_GET_DONE)
            {
                var result = await SetValueToItemDone(item, WorkflowDocumentInstances, isAdminOrUserRequest, user, roles);

                if (result is not null)
                {
                    filteredData.Add(result);
                }
            }

        }

        return filteredData;
    }


    private async Task<dynamic?> SetValueToItem(dynamic item, IReadOnlyCollection<WorkflowDocumentInstances> WorkflowDocumentInstances, bool isAdminOrUserRequest, User user, IEnumerable<Role> roles)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var id = GetIdValue(item);

        var itemWorkflowInstance = WorkflowDocumentInstances.FirstOrDefault(e => e.ItemId == id);

        if (itemWorkflowInstance is null)
        {
            return null;
        }

        var workflowSteps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = itemWorkflowInstance.TemplateId })).ToList();

        var itemWorkflowSteps = workflowSteps.Where(e => e.TemplateId == itemWorkflowInstance.TemplateId).OrderBy(e => e.StepOrder).ToList();

        if (item is ExpandoObject expando)
        {
            var dict = (IDictionary<string, object>)expando;
            dict["WorkflowDocumentInstances"] = itemWorkflowInstance;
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

        return null;
    }


    private async Task<dynamic?> SetValueToItemDone(dynamic item, IReadOnlyCollection<WorkflowDocumentInstances> WorkflowDocumentInstances, bool isAdminOrUserRequest, User user, IEnumerable<Role> roles)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var id = GetIdValue(item);

        var itemWorkflowInstance = WorkflowDocumentInstances.FirstOrDefault(e => e.ItemId == id);

        if (itemWorkflowInstance is null)
        {
            return null;
        }

        var workflowSteps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = itemWorkflowInstance.TemplateId })).ToList();

        var itemWorkflowSteps = workflowSteps.Where(e => e.TemplateId == itemWorkflowInstance.TemplateId).OrderBy(e => e.StepOrder).ToList();

        if (item is ExpandoObject expando)
        {
            var dict = (IDictionary<string, object>)expando;
            dict["WorkflowDocumentInstances"] = itemWorkflowInstance;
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

        var workflowHistories = (await connection.QueryAsync<WorkflowDocumentHistory>(WorkflowDocumentHistorySqlQueries.QueryGetAllByIdWorkFlowInstance, new { WorkFlowInstanceId = itemWorkflowInstance.Id })).ToList();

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

    public async Task<TemplateApi<WorkflowDocumentInstancesDTO>> GetWorkflowDocumentInstancesByTemplateId(Guid templateId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstances>(WorkflowDocumentInstancesSqlQueries.QueryGetByTemplateId, new { TemplateId = templateId });

        return new Pagination().HandleGetByIdRespond(data.Adapt<WorkflowDocumentInstancesDTO>());
    }

    public async Task<TemplateApi<WorkflowDocumentInstancesDTO>> GetWorkflowDocumentInstancesByItemId(Guid itemId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstances>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemId });
        if (data == null)
        {
            return new TemplateApi<WorkflowDocumentInstancesDTO>(
            new WorkflowDocumentInstancesDTO(),
            null,
            null,
            false,
            0,
            0,
            0,
            0
        );

        }


        return new Pagination().HandleGetByIdRespond(data.Adapt<WorkflowDocumentInstancesDTO>());
    }


    public Task<TemplateApi<WorkflowDocumentInstancesDTO>> InsertStepWorkFlow(IDbConnection connection, IDbTransaction tran, Guid itemId, Guid idUserCurrent, Guid? appId, Guid? documentId, Guid? documentInternalTextId, int step)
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

}
