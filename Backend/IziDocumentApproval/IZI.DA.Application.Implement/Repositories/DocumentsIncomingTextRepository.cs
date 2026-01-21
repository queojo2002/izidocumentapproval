using Dapper;
using DPD.HR.Application.Queries.Queries;
using DPD.HumanResources.Interface.Interfaces;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Constans;
using IZI.DA.Presentation.Validation.Models.Document;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Threading.Channels;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace IZI.DA.Application.Implement.Repositories;

public class DocumentsIncomingTextRepository : IDocumentsIncomingTextRepository
{

    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;
    private readonly IWorkFlowRepository _workFlowRepository;
    private readonly IWorkFlowDocumentHistoryRepository _workFlowDocumentHistoryRepository;


    public DocumentsIncomingTextRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService, IWorkFlowRepository workFlowRepository, IWorkFlowDocumentHistoryRepository workFlowDocumentHistoryRepository)
    {
        _configuration = configuration;
        _channel = channel;
        _referenceService = referenceService;
        _auditService = auditService;
        _workFlowRepository = workFlowRepository;
        _workFlowDocumentHistoryRepository = workFlowDocumentHistoryRepository;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }


    public async Task<TemplateApi<DocumentsIncomingTextDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<DocumentsIncomingText>(DocumentsIncomingTextSqlQueries.QueryGetListAllDocumentsIncomingText)).ToList();
        foreach (var item in datas)
        {
            var documentAttachments = (await connection.QueryAsync<DocumentAttachmentMapping>(ReceivingDepartmentDocumentQueries.GetDocumentAttachmentByDocumentId, new { DocumentId = item.Id })).ToList();
            if (documentAttachments.Any()) item.DocumentAttachmentMapping = documentAttachments;
            var workflowDocument = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = item.Id });
            if (workflowDocument != null) item.IdWorkflowTemplate = workflowDocument.TemplateId;
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<DocumentsIncomingTextDTO>()), datas.Count);
    }
    public async Task<TemplateApi<PartnerDTO>> GetAllPartnerByDocumentIdAsync(int pageNumber, int pageSize, Guid documentId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<Partner>(DocumentsIncomingTextSqlQueries.QueryGetListDocumentWithPartner, new { DocumentId = documentId })).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<PartnerDTO>()), datas.Count);
    }

    public async Task<TemplateApi<DocumentsIncomingTextDTO>> GetAllAsync(int pageNumber, int pageSize, Guid userId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datasOne = (await connection.QueryAsync<DocumentsIncomingTextDTO>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextByToUserId, new { ToUserId = userId })).ToList();

        var datasTwo = (await connection.QueryAsync<DocumentsIncomingTextDTO>(DocumentsIncomingTextSqlQueries.QueryGetListAllDocumentsIncomingText)).ToList();
        var datasThree = (await connection.QueryAsync<DocumentsIncomingTextDTO>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextByHandleToUserId, new { ToUserId = userId })).ToList();
        var datas = datasOne.Concat(datasTwo).Concat(datasThree).DistinctBy(x => x.Id).OrderByDescending(x => x.Created).ToList();

        foreach (var item in datas)
        {
            var documentAttachments = (await connection.QueryAsync<DocumentAttachmentMapping>(ReceivingDepartmentDocumentQueries.GetDocumentAttachmentByDocumentId, new { DocumentId = item.Id })).ToList();
            if (documentAttachments.Any()) item.DocumentAttachmentMapping = documentAttachments;
            var workflowDocument = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = item.Id });
            if (workflowDocument != null && workflowDocument.TemplateId != Guid.Empty) item.IdWorkflowTemplate = workflowDocument.TemplateId;
            else item.IdWorkflowTemplate = null;
            var workflowDocumentIntances = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstancesDTO>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemId, new { ItemId = item.Id });
            if (workflowDocumentIntances != null) item.WorkflowDocumentInstances = workflowDocumentIntances;
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<DocumentsIncomingTextDTO>()), datas.Count);
    }
    public Task<TemplateApi<DocumentsIncomingTextDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<DocumentsIncomingTextDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingTextDTO>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById, new { Id = id });

        if (data == null)
        {
            return new Pagination().HandleGetByIdRespond(new DocumentsIncomingTextDTO());
        }

        var documentAttachments = (await connection.QueryAsync<DocumentAttachmentMapping>(ReceivingDepartmentDocumentQueries.GetDocumentAttachmentByDocumentId, new { DocumentId = data.Id })).ToList();
        if (documentAttachments.Any()) data.DocumentAttachmentMapping = documentAttachments;

        var workflowDocument = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = data.Id });
        if (workflowDocument != null) data.IdWorkflowTemplate = workflowDocument.TemplateId;

        var workflowDocumentIntances = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstancesDTO>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemId, new { ItemId = data.Id });
        if (workflowDocumentIntances != null) data.WorkflowDocumentInstances = workflowDocumentIntances;

        return new Pagination().HandleGetByIdRespond(data.Adapt<DocumentsIncomingTextDTO>());
    }

    public async Task<TemplateApi<DocumentsIncomingTextDTO>> InsertAsync(DocumentsIncomingTextDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            model.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "DocumentIn", "DOC-IN");
            model.ImportanceAndUrgency = model.ListImportanceAndUrgency != null
             ? string.Join(",", model.ListImportanceAndUrgency)
             : null;
            if (model.ReceivingDepartments is not null)
            {
                foreach (var deptId in model.ReceivingDepartments)
                {
                    var rd = new ReceivingDepartmentDocumentDTO
                    {
                        Id = Guid.NewGuid(),
                        DepartmentId = deptId,
                        DocumentId = model.Id,
                        Status = StatusConst.Document.ReceivingDepartmentDocumentStatus.NEW
                    };

                    await _auditService.SetAuditFields(rd, idUserCurrent, true);

                    await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.Insert, rd, transaction: tran);
                }
            }
            if (model.ListPartNer is not null)
            {
                foreach (var item in model.ListPartNer)
                {
                    var dp = new DocumentMappingPartnerDTO
                    {
                        Id = Guid.NewGuid(),
                        IdPartner = item,
                        IdDocument = model.Id,
                        CreateDate = DateTime.Now,
                        CreateById = idUserCurrent,
                    };

                    await _auditService.SetAuditFields(dp, idUserCurrent, true);
                    await connection.ExecuteAsync(DocumentMappingPartnerQueries.QueryInsertDocumentMappingPartner, dp, transaction: tran);
                }
            }
            if (model.ListUserDocumentForwarding is not null)
            {
                foreach (var item in model.ListUserDocumentForwarding)
                {
                    var dpp = new DocumentForwardingDTO
                    {
                        Id = Guid.NewGuid(),
                        FromUserId = idUserCurrent,
                        ToUserId = item,
                        Created = DateTime.Now,
                        CreatedById = idUserCurrent,
                        CreatedByFullName = fullName,
                        ModifiedBy = fullName,
                        CreatedBy = fullName,
                        ModifiedById = idUserCurrent,
                        ModifiedByFullName = fullName,
                        DocumentId = model.Id,
                        Type = 2
                    };

                    await _auditService.SetAuditFields(dpp, idUserCurrent, true);
                    await connection.ExecuteAsync(DocumentForwardingQueries.QueryInsert, dpp, transaction: tran);
                }
            }
            if (model.ListUserHandle is not null)
            {
                foreach (var item in model.ListUserHandle)
                {
                    if (item != idUserCurrent)
                    {
                        var dpDto = new HandlerDTO
                        {
                            Id = Guid.NewGuid(),
                            FromUserId = idUserCurrent,
                            ToUserId = item,
                            Created = DateTime.Now,
                            CreatedById = idUserCurrent,
                            CreatedByFullName = fullName,
                            ModifiedBy = fullName,
                            CreatedBy = fullName,
                            ModifiedById = idUserCurrent,
                            ModifiedByFullName = fullName,
                            DocumentId = model.Id
                        };

                        await _auditService.SetAuditFields(dpDto, idUserCurrent, true);
                        await connection.ExecuteAsync(HandlerQueries.QueryInsert, dpDto, transaction: tran);
                    }

                }
            }
            if (model.AttachmentFileIds != null && model.AttachmentFileIds.Any())
            {
                foreach (var attachmentFileId in model.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);
                    if (findAttachment != null)
                    {
                        var documentAttachmentMappingDTO = new DocumentAttachmentMappingDTO
                        {
                            Id = Guid.NewGuid(),
                            DocumentId = model.Id,
                            AttachmentFileId = attachmentFileId,
                            Type = 1
                        };

                        await _auditService.SetAuditFields(documentAttachmentMappingDTO, idUserCurrent, true);

                        await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.InsertDocumentAttachmentMappings, documentAttachmentMappingDTO, tran);
                    }
                }
            }
            #region ===[ Quy trình ]=============================================================
            if (model.IdWorkflowTemplate != null && model.IdWorkflowTemplate != Guid.Empty)
            {
                WorkflowDocument workflowDocument = new WorkflowDocument()
                {
                    Id = Guid.NewGuid(),
                    DocumentId = model.Id,
                    TemplateId = Guid.Parse(model.IdWorkflowTemplate.ToString())
                };

                await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);

                await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);
            }
            //else if (model.ApproverId.HasValue && model.ApproverId.Value != Guid.Empty)
            //{
            //    var userApprove = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = model.ApproverId }, tran);

            //    if (userApprove == null)
            //    {
            //        throw new Exception("Người chỉnh định duyệt không tồn tại!");
            //    }

            //    //WorkflowTemplate workflowTemplate = new WorkflowTemplate()
            //    //{
            //    //    Id = Guid.NewGuid(),
            //    //    AppId = null,
            //    //    WorkflowName = "Quy trình chỉ định người dùng",
            //    //    WorkflowCode = Guid.NewGuid().ToString(),
            //    //    Order = 0,
            //    //    Status = StatusConst.WORKFLOWTEMPLATE.HIDDEN,
            //    //    StartWorkflowButton = "Gửi duyệt",
            //    //    DefaultCompletedStatus = "Hoàn thành",
            //    //    TableName = string.Empty,
            //    //    CreatedDate = DateTime.Now
            //    //};


            //    //WorkflowStep workflowStep = new WorkflowStep()
            //    //{
            //    //    Id = Guid.NewGuid(),
            //    //    TemplateId = workflowTemplate.Id,
            //    //    IdUserAssign = model.ApproverId,
            //    //    IdRoleAssign = null,
            //    //    IdUnitAssign = null,
            //    //    StepName = "Chờ " + userApprove.FullName + " duyệt",
            //    //    RejectName = StatusConst.WORKFLOW.REJECTED,
            //    //    OutCome = StatusConst.WORKFLOW.APPROVED,
            //    //    ProcessWorkflowButton = StatusConst.WORKFLOW.STEPNAME_APPROVED,
            //    //    StatusColor = "#722ed1",
            //    //    AllowTerminated = true,
            //    //    Order = 1,
            //    //    Status = 0,
            //    //    IsDirectUnit = true,
            //    //    DueDays = 30,
            //    //    CreatedDate = DateTime.Now
            //    //};

            //    //WorkflowDocument workflowDocument = new WorkflowDocument()
            //    //{
            //    //    Id = Guid.NewGuid(),
            //    //    DocumentId = model.Id,
            //    //    TemplateId = workflowTemplate.Id
            //    //};

            //    //await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);

            //    //await connection.ExecuteAsync(WorkflowTemplateSqlQueries.QueryInsertWorkflowTemplate, workflowTemplate, tran);
            //    //await connection.ExecuteAsync(WorkflowStepSqlQueries.QueryInsertWorkflowStep, workflowStep, tran);
            //    //await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);

            //}
            #endregion
            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng Document",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "DocumentIn",
                IsSuccess = true,
                WithId = model.Id
            };

            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(DocumentsIncomingTextSqlQueries.QueryInsertDocumentsIncomingText, model, tran);
            var history = new DocumentHistoriesDTO
            {
                Id = Guid.NewGuid(),
                DocumentId = model.Id,
                CreateById = idUserCurrent,
                Action = "đã khởi tạo văn bản",
                Created = DateTime.Now,
                Note = "Thêm mới văn bản đến"
            };
            var handle = new HandlerDTO
            {
                Id = Guid.NewGuid(),
                FromUserId = idUserCurrent,
                ToUserId = idUserCurrent,
                Created = DateTime.Now,
                CreatedById = idUserCurrent,
                CreatedByFullName = fullName,
                ModifiedBy = fullName,
                CreatedBy = fullName,
                ModifiedById = idUserCurrent,
                ModifiedByFullName = fullName,
                DocumentId = model.Id
            };

            await _auditService.SetAuditFields(handle, idUserCurrent, true);
            await connection.ExecuteAsync(HandlerQueries.QueryInsert, handle, transaction: tran);
            await connection.ExecuteAsync(DocumentsOutgoingTextQueries.QueryInsertDocumentHistories, history, tran);
            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            //await _workFlowRepository.InsertStepWorkFlow(connection, tran, model.Id, idUserCurrent, null, null, model.Id, 0);

            tran.Commit();
            return new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Thêm mới văn bản thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Có lỗi khi thêm mới văn bản !" + ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentsIncomingTextDTO>> UpdateAsync(DocumentsIncomingTextDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var documentIncoming = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingText>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById, new { Id = model.Id }, tran);
            var oldData = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingText>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById, new { Id = model.Id }, transaction: tran);
            var changedFields = await GetChangedFieldsAsync(oldData, model, connection, tran);
            //var checkExist = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingText>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById, new { Id = model.Id }, tran);
            model.ImportanceAndUrgency = model.ListImportanceAndUrgency != null
              ? string.Join(",", model.ListImportanceAndUrgency)
              : null;


            if (model.ListPartNer is not null)
            {
                await connection.ExecuteAsync(DocumentMappingPartnerQueries.Delete, new { IdDocument = model.Id }, transaction: tran);
                foreach (var item in model.ListPartNer)
                {
                    var dp = new DocumentMappingPartnerDTO
                    {
                        Id = Guid.NewGuid(),
                        IdPartner = item,
                        IdDocument = model.Id,
                        CreateDate = DateTime.Now,
                        CreateById = idUserCurrent,
                    };

                    await _auditService.SetAuditFields(dp, idUserCurrent, true);
                    await connection.ExecuteAsync(DocumentMappingPartnerQueries.QueryInsertDocumentMappingPartner, dp, transaction: tran);
                }
            }
            if (model.ListUserDocumentForwarding is not null)
            {
                await connection.ExecuteAsync(DocumentForwardingQueries.QueryDelete, new { DocumentId = model.Id }, transaction: tran);
                foreach (var item in model.ListUserDocumentForwarding)
                {
                    var dp = new DocumentForwardingDTO
                    {
                        Id = Guid.NewGuid(),
                        FromUserId = idUserCurrent,
                        ToUserId = item,
                        Created = DateTime.Now,
                        CreatedById = idUserCurrent,
                        CreatedByFullName = fullName,
                        ModifiedBy = fullName,
                        CreatedBy = fullName,
                        ModifiedById = idUserCurrent,
                        ModifiedByFullName = fullName,
                        DocumentId = model.Id,
                        Type = 2
                    };

                    await _auditService.SetAuditFields(dp, idUserCurrent, true);
                    await connection.ExecuteAsync(DocumentForwardingQueries.QueryInsert, dp, transaction: tran);
                }
            }
            if (model.ListUserHandle is not null)
            {

                await connection.ExecuteAsync(HandlerQueries.QueryDelete, new { DocumentId = model.Id }, transaction: tran);
                foreach (var item in model.ListUserHandle)
                {
                    var dp = new HandlerDTO
                    {
                        Id = Guid.NewGuid(),
                        FromUserId = idUserCurrent,
                        ToUserId = item,
                        Created = DateTime.Now,
                        CreatedById = idUserCurrent,
                        CreatedByFullName = fullName,
                        ModifiedBy = fullName,
                        CreatedBy = fullName,
                        ModifiedById = idUserCurrent,
                        ModifiedByFullName = fullName,
                        DocumentId = model.Id
                    };

                    await _auditService.SetAuditFields(dp, idUserCurrent, true);
                    await connection.ExecuteAsync(HandlerQueries.QueryInsert, dp, transaction: tran);
                }
            }
            if (model.ReceivingDepartments is not null)
            {
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.Delete, new { DocumentId = model.Id }, transaction: tran);

                foreach (var deptId in model.ReceivingDepartments)
                {
                    var rd = new ReceivingDepartmentDocumentDTO
                    {
                        Id = Guid.NewGuid(),
                        DepartmentId = deptId,
                        DocumentId = model.Id,
                        Status = StatusConst.Document.ReceivingDepartmentDocumentStatus.NEW
                    };

                    await _auditService.SetAuditFields(rd, idUserCurrent, true);

                    await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.Insert, rd, transaction: tran);
                }
            }

            if (model.AttachmentFileIds != null && model.AttachmentFileIds.Any())
            {
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.DeleteDocumentAttachmentMappings, new { DocumentId = model.Id }, tran);

                var oldAttachmentFiles = await connection.QueryAsync<DocumentAttachmentMappingDTO>(ReceivingDepartmentDocumentQueries.GetByIdDocument, new { DocumentId = model.Id }, tran);
                if (oldAttachmentFiles != null)
                {
                    foreach (var item in oldAttachmentFiles) await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.QueryDeleteDocumentAttachmentMappingsById, new { Id = item.Id }, tran);
                }

                foreach (var attachmentFileId in model.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);
                    if (findAttachment != null)
                    {
                        var documentAttachmentMappingDTO = new DocumentAttachmentMappingDTO
                        {
                            Id = Guid.NewGuid(),
                            DocumentId = model.Id,
                            AttachmentFileId = attachmentFileId,
                            Type = 1
                        };

                        await _auditService.SetAuditFields(documentAttachmentMappingDTO, idUserCurrent, true);
                        await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.InsertDocumentAttachmentMappings, documentAttachmentMappingDTO, tran);
                    }
                }
            }
            var document = model.Adapt<DocumentsIncomingText>();

            await _auditService.SetAuditFields(document, idUserCurrent, false);

            await connection.ExecuteAsync(DocumentsIncomingTextSqlQueries.QueryUpdateDocumentsIncomingText, document, tran);
            //var handle = new HandlerDTO
            //{
            //    Id = Guid.NewGuid(),
            //    FromUserId = idUserCurrent,
            //    ToUserId = documentIncoming.CreatedById??Guid.Empty,
            //    Created = DateTime.Now,
            //    CreatedById = idUserCurrent,
            //    CreatedByFullName = fullName,
            //    ModifiedBy = fullName,
            //    CreatedBy = fullName,
            //    ModifiedById = idUserCurrent,
            //    ModifiedByFullName = fullName,
            //    DocumentId = model.Id
            //};

            //await _auditService.SetAuditFields(handle, idUserCurrent, true);
            //await connection.ExecuteAsync(HandlerQueries.QueryInsert, handle, transaction: tran);
            if (changedFields.Any())
            {
                var history = new DocumentHistoriesDTO
                {
                    Id = Guid.NewGuid(),
                    DocumentId = model.Id,
                    CreateById = idUserCurrent,
                    Action = "đã chỉnh sửa văn bản",
                    Created = DateTime.Now,
                    Note = string.Join("; ", changedFields)
                };

                await connection.ExecuteAsync(DocumentsOutgoingTextQueries.QueryInsertDocumentHistories, history, tran);
            }
            // Xử lý xóa hết quy trình cũ

            var workflowInstance = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = model.Id }, tran);

            if (workflowInstance != null)
            {
                // Xóa WorkflowDocument cũ
                await connection.ExecuteAsync(
                    WorkflowDocumentQueries.QueryDeleteByDocumentId,
                    new { DocumentId = model.Id },
                    tran
                );
            }
            if (model.IdWorkflowTemplate != null && model.IdWorkflowTemplate != Guid.Empty)
            {
                WorkflowDocument workflowDocument = new WorkflowDocument()
                {
                    Id = Guid.NewGuid(),
                    DocumentId = model.Id,
                    TemplateId = Guid.Parse(model.IdWorkflowTemplate.ToString())
                };

                await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);

                await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);
            }


            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Products",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Products",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentsIncomingTextDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentsIncomingTextDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            foreach (var i in ids)
            {
                await connection.ExecuteAsync(DiscussionQueries.DeleteDocumentDiscussionMappings, new { DocumentId = i }, tran);
                await connection.ExecuteAsync(DocumentForwardingQueries.QueryDelete, new { DocumentId = i }, tran);
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.Delete, new { DocumentId = i }, tran);
            }
            await connection.ExecuteAsync(DocumentsIncomingTextSqlQueries.QueryDeleteDocument, new { Ids = ids }, tran);
            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng Document",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "Document",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Thao tác xóa dữ liệu văn bản thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentsIncomingTextDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<string> GenerateNewReferenceNumber(string name)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var refEntity = await connection.QueryFirstOrDefaultAsync<ReferenceNumberDTO>(
                "SELECT TOP 1 * FROM [dbo].[ReferenceNumbers] WHERE ModuleType = @ModuleType",
                new { ModuleType = name },
                transaction: tran
            );

            if (refEntity == null)
            {
                throw new Exception($"Không tìm thấy cấu hình ReferenceNumber cho ModuleType = {name}");
            }

            if ((refEntity.IsNewYearReset && refEntity.CurrentYear != DateTime.Now.Year) || refEntity.CurrentYear == 0)
            {
                refEntity.CurrentNumber = 1;
                refEntity.CurrentYear = DateTime.Now.Year;
            }
            else
            {
                refEntity.CurrentNumber++;
            }

            var refNumber = refEntity.Formula;
            var tokens = FindFieldTokens(refNumber);

            foreach (var token in tokens)
            {
                switch (token.ToLower())
                {
                    case "{year}":
                        refNumber = refNumber.Replace(token, refEntity.CurrentYear.ToString());
                        break;

                    default:
                        var tokenParts = token.Trim('{', '}').Split(':');
                        if (tokenParts.Length > 1)
                        {
                            refNumber = refNumber.Replace(token, refEntity.CurrentNumber.ToString($"D{tokenParts[1]}"));
                        }
                        break;
                }
            }

            tran.Commit();
            return refNumber;
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }
    // Tìm token trong Formula (ví dụ {year}, {autonumber:7})
    private static string[] FindFieldTokens(string formula)
    {
        if (string.IsNullOrEmpty(formula)) return Array.Empty<string>();

        var matches = System.Text.RegularExpressions.Regex.Matches(formula, "{.*?}");
        return matches.Select(m => m.Value).ToArray();
    }



    public async Task<TemplateApi<DocumentsIncomingTextDTO>> UpdateStatusAsync(Guid idDocument, string status)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(DocumentsIncomingTextSqlQueries.QueryUpdateDocumentsIncomingTextByStatus, new { Id = idDocument, Status = status }, tran);

            tran.Commit();

            return new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }
    public async Task<TemplateApi<List<DocumentsIncomingTextDTO>>> SearchDocument(SearchDocumentRequest searchDocumentRequest, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            if (searchDocumentRequest.Type == 0)
            {
                var documents = await connection.QueryAsync<DocumentsIncomingTextDTO>(
                DocumentsIncomingTextSqlQueries.QuerySearchDocumentsIncomingText,
                    new
                    {
                        searchDocumentRequest.RegistryId,
                        searchDocumentRequest.ReferenceNumber,
                        searchDocumentRequest.ArrivalNumber,
                        searchDocumentRequest.DocumentTypeId,
                        searchDocumentRequest.ProfileId,
                        searchDocumentRequest.SecurityLevelId,
                        searchDocumentRequest.UrgencyLevelId,
                        searchDocumentRequest.BanBo,
                        searchDocumentRequest.ArrivalDateFrom,
                        searchDocumentRequest.ArrivalDateTo,
                    },
                transaction: tran
                );
                foreach (var item in documents)
                {
                    var documentAttachments = (await connection.QueryAsync<DocumentAttachmentMapping>(ReceivingDepartmentDocumentQueries.GetDocumentAttachmentByDocumentId, new { DocumentId = item.Id }, transaction: tran)).ToList();
                    if (documentAttachments.Any()) item.DocumentAttachmentMapping = documentAttachments;

                }
                tran.Commit();
                return new TemplateApi<List<DocumentsIncomingTextDTO>>(documents.ToList(), null, "Tìm kiếm thành công!", true, documents.Count(), 0, 0, 0);
            }
            else if (searchDocumentRequest.Type == 2)
            {
                var documents = await connection.QueryAsync<DocumentsIncomingTextDTO>(
                   DocumentsIncomingTextSqlQueries.QuerySearchDocumentsInternalText,
                   new
                   {
                       searchDocumentRequest.RegistryId,
                       searchDocumentRequest.ReferenceNumber,
                       searchDocumentRequest.DocumentTypeId,
                       searchDocumentRequest.ProfileId,
                       searchDocumentRequest.SecurityLevelId,
                       searchDocumentRequest.UrgencyLevelId,
                       searchDocumentRequest.BanBo,
                       ReceivingDepartments = searchDocumentRequest.ReceivingDepartments,
                   },
                    transaction: tran

                );
                foreach (var item in documents)
                {
                    var documentAttachments = (await connection.QueryAsync<DocumentAttachmentMapping>(ReceivingDepartmentDocumentQueries.GetDocumentAttachmentByDocumentId, new { DocumentId = item.Id }, transaction: tran)).ToList();
                    if (documentAttachments.Any()) item.DocumentAttachmentMapping = documentAttachments;

                }

                tran.Commit();
                return new TemplateApi<List<DocumentsIncomingTextDTO>>(documents.ToList(), null, "Tìm kiếm thành công!", true, documents.Count(), 0, 0, 0);
            }
            else
            {
                var documents = await connection.QueryAsync<DocumentsIncomingTextDTO>(
                  DocumentsIncomingTextSqlQueries.QuerySearchDocumentsOutgoingText,
                  new
                  {
                      searchDocumentRequest.RegistryId,
                      searchDocumentRequest.ReferenceNumber,
                      searchDocumentRequest.DocumentTypeId,
                      searchDocumentRequest.ProfileId,
                      searchDocumentRequest.SecurityLevelId,
                      searchDocumentRequest.UrgencyLevelId,
                      searchDocumentRequest.BanBo,
                      ReceivingDepartments = searchDocumentRequest.ReceivingDepartments,
                  },
                   transaction: tran

               );
                foreach (var item in documents)
                {
                    var documentAttachments = (await connection.QueryAsync<DocumentAttachmentMapping>(ReceivingDepartmentDocumentQueries.GetDocumentAttachmentByDocumentId, new { DocumentId = item.Id }, transaction: tran)).ToList();
                    if (documentAttachments.Any()) item.DocumentAttachmentMapping = documentAttachments;

                }

                tran.Commit();
                return new TemplateApi<List<DocumentsIncomingTextDTO>>(documents.ToList(), null, "Tìm kiếm thành công!", true, documents.Count(), 0, 0, 0);
            }

        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }
    private static async Task<List<string>> GetChangedFieldsAsync(
   DocumentsIncomingText oldData,
   DocumentsIncomingTextDTO newData,
   IDbConnection connection, IDbTransaction? transaction = null)
    {
        var changedFields = new List<string>();
        if (oldData == null || newData == null) return changedFields;

        var ignoredProps = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Status", "IsDeleted", "Created", "Modified",
            "CreatedById", "ModifiedById", "CreatedBy", "ModifiedBy",
            "CreatedByFullName", "ModifiedByFullName","SendingDepartmentCode","SendingDepartmentName",
            "SendingOtherDepartment","AttachmentFileIds","ListUserDocumentForwarding","ListUserHandle","ListPartNer","IdWorkflowTemplate"
        };

        var propsOld = typeof(DocumentsIncomingText).GetProperties();
        newData.ImportanceAndUrgency = newData.ListImportanceAndUrgency != null
             ? string.Join(",", newData.ListImportanceAndUrgency)
             : null;
        string FormatDate(object val)
        {
            if (val == null) return "";
            if (DateTime.TryParse(val.ToString(), out var date))
                return date.ToString("dd/MM/yyyy");
            return val.ToString();
        }
        string Shorten(string? text, int maxLength = 70)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            return text.Length <= maxLength
                ? text
                : text.Substring(0, maxLength) + "...";
        }

        foreach (var prop in propsOld)
        {
            if (ignoredProps.Contains(prop.Name))
                continue;

            var newProp = typeof(DocumentsIncomingTextDTO).GetProperty(prop.Name);
            if (newProp == null)
                continue;

            var oldValue = prop.GetValue(oldData)?.ToString()?.Trim();
            var newValue = newProp.GetValue(newData)?.ToString()?.Trim();

            if (prop.Name == "DocumentTypeId")
            {
                var listDocumentType = (await connection.QueryAsync<DocumentType>(DocumentTypeSqlQueries.QueryGetAll, transaction: transaction)).ToList();
                var oldName = listDocumentType.FirstOrDefault(x => x.Id.ToString() == oldValue)?.Name ?? oldValue;
                var newName = listDocumentType.FirstOrDefault(x => x.Id.ToString() == newValue)?.Name ?? newValue;

                if (oldName != newName)
                    changedFields.Add($"Loại văn bản: từ <b>{oldName}</b> thành <b>{newName}</b>");
                continue;
            }
            else if (prop.Name == "Name")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Tên văn bản: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
            }
            else if (prop.Name == "ArrivalDate")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Ngày đến: từ <b>{FormatDate(oldValue)}</b> thành <b>{FormatDate(newValue)}</b>");
            }
            else if (prop.Name == "ProfileId")
            {
                var listUnit = (await connection.QueryAsync<Profile>(ProfileSqlQueries.GetAllProfile, transaction: transaction)).ToList();
                var oldName = listUnit.FirstOrDefault(x => x.Id.ToString() == oldValue)?.Name ?? oldValue;
                var newName = listUnit.FirstOrDefault(x => x.Id.ToString() == newValue)?.Name ?? newValue;
                if (oldName != newName)
                    changedFields.Add($"Hồ sơ: từ <b>{oldName}</b> thành <b>{newName}</b>");
            }
            else if (prop.Name == "FormOfReceipt")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Hình thức văn bản: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
            }
            else if (prop.Name == "DocumentDate")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Ngày văn bản: từ <b>{FormatDate(oldValue)}</b> thành <b>{FormatDate(newValue)}</b>");
            }
            else if (prop.Name == "ArrivalNumber")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Số đến: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
            }
            else if (prop.Name == "ProcessingTime")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Hạn xử lý: từ <b>{FormatDate(oldValue)}</b> thành <b>{FormatDate(newValue)}</b>");
            }
            else if (prop.Name == "ProcessingResults")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Kết quả xử lý: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
            }
            else if (prop.Name == "ContactInformation")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Thông tin liên hệ: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
            }
            else if (prop.Name == "DurationDate")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Thời hạn văn bản yêu cầu: từ <b>{FormatDate(oldValue)}</b> thành <b>{FormatDate(newValue)}</b>");
            }
            else if (prop.Name == "BanBo")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Bản bộ: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
            }
            else if (prop.Name == "PageCount")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Số trang: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
            }
            else if (prop.Name == "Description")
            {
               if (oldValue != newValue)
                {
                    var oldShort = Shorten(oldValue);
                    var newShort = Shorten(newValue);

                    changedFields.Add(
                        $"Mô tả: từ <b>{oldShort}</b> thành <b>{newShort}</b>"
                    );
                }
            }
            else if (prop.Name == "RegistryId")
            {
                var listCategoryItem = (await connection.QueryAsync<CategoryItem>(CategoryItemSqlQueries.QueryGetByCategoryId, new { CategoryId = "AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597" }, transaction: transaction)).ToList();
                var oldName = listCategoryItem.FirstOrDefault(x => x.Id.ToString() == oldValue)?.Name ?? oldValue;
                var newName = listCategoryItem.FirstOrDefault(x => x.Id.ToString() == newValue)?.Name ?? newValue;
                if (oldName != newName)
                    changedFields.Add($"Sổ đăng ký: từ <b>{oldName}</b> thành <b>{newName}</b>");
            }
            else if (prop.Name == "SecurityLevelId")
            {
                var listUnit = (await connection.QueryAsync<ConfidentialLevel>(ConfidentialLevelSqlQueries.QueryGetAll, transaction: transaction)).ToList();
                var oldName = listUnit.FirstOrDefault(x => x.Id.ToString() == oldValue)?.Name ?? oldValue;
                var newName = listUnit.FirstOrDefault(x => x.Id.ToString() == newValue)?.Name ?? newValue;
                if (oldName != newName)
                    changedFields.Add($"Mức độ bảo mật: từ <b>{oldName}</b> thành <b>{newName}</b>");
            }
            else if (prop.Name == "UrgencyLevelId")
            {
                var listUnit = (await connection.QueryAsync<UrgencyLevel>(UrgencyLevelSqlQueries.QueryGetAll, transaction: transaction)).ToList();
                var oldName = listUnit.FirstOrDefault(x => x.Id.ToString() == oldValue)?.Name ?? oldValue;
                var newName = listUnit.FirstOrDefault(x => x.Id.ToString() == newValue)?.Name ?? newValue;
                if (oldName != newName)
                    changedFields.Add($"Mức độ khẩn cấp: từ <b>{oldName}</b> thành <b>{newName}</b>");
            }
            else if (prop.Name == "ImportanceAndUrgency")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Mức độ quan trọng, khẩn cấp: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
            }
            else
            {
                if (oldValue != newValue)
                    changedFields.Add($"{prop.Name}: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
            }

        }

        return changedFields;
    }

    public async Task<TemplateApi<string>> ExportWordAsync(Guid idDocument, string templatePath)
    {

        try
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));


            var data = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingTextDTO>(
                DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById,
                new { Id = idDocument }
            );

            var listUser = (await connection.QueryAsync<UserDTO>(
                UserSqlQueries.AllUser)).ToList();

            var listProfile = (await connection.QueryAsync<ProfileDTO>(
                ProfileSqlQueries.GetAllProfile)).ToList();

            var listUrgencyLevel = (await connection.QueryAsync<UrgencyLevelDTO>(
                UrgencyLevelSqlQueries.QueryGetAll)).ToList();

            var listDocumentForwarding = (await connection.QueryAsync<DocumentForwardingDTO>(
                DocumentForwardingQueries.QueryGetByDocumentId, new { DocumentId = idDocument })).ToList();

            var listConfidentialLevel = (await connection.QueryAsync<ConfidentialLevelDTO>(
                ConfidentialLevelSqlQueries.QueryGetAll)).ToList();

            var listDocumentType = (await connection.QueryAsync<DocumentTypeDTO>(
                DocumentTypeSqlQueries.QueryGetAll)).ToList();

            var listCategoryItem = (await connection.QueryAsync<CategoryItemDTO>(
                CategoryItemSqlQueries.QueryGetByCategoryId, new { CategoryId = Guid.Parse("AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597") })).ToList();

            var relatedUsers = listDocumentForwarding
                .Select(f => listUser.FirstOrDefault(u => u.Id == f.ToUserId)?.FullName)
                .Where(name => !string.IsNullOrEmpty(name))
                .ToList();
            var company = await connection.QueryFirstOrDefaultAsync<GeneralInformationDTO>(
                GeneralInformationSqlQueries.GetAll
            );

            // Nối thành chuỗi, phân cách bằng dấu phẩy
            var relatedUserNames = string.Join(", ", relatedUsers);






            if (data == null)
                return new TemplateApi<string>(null, null, "Không tìm thấy văn bản!", false, 0, 0, 0, 0);

            // 2. Load template Word


            string exportFileName = $"vb_{idDocument}_{DateTime.Now.Ticks}.docx";
            string exportPath = Path.Combine(exportFileName);



            var dict = new Dictionary<string, string>()
            {
                {"company", company.OrganizationName ?? ""},

                {"ten_van_ban", data.Name ?? ""},
                {"loai_van_ban", listDocumentType.FirstOrDefault(u=>u.Id == data.DocumentTypeId)?.Name ?? ""},
                {"muc_do_khan_cap", data.ImportanceAndUrgency ?? ""},

                // NEW FIELDS
                {"ngay_tren_van_ban", data.DocumentDate?.ToString("dd/MM/yyyy") ?? ""},
                {"thoi_han_yeu_cau", data.DurationDate?.ToString("dd/MM/yyyy") ?? ""},
                {"thong_tin_lien_he", data.ContactInformation ?? ""},

                {"tinh_trang", data.Status ?? ""},
                {"han_xu_ly", data.ProcessingTime?.ToString("dd/MM/yyyy") ?? ""},
                {"ket_qua_xu_ly", data.ProcessingResults ?? ""},

                {"hinh_thuc_van_ban", data.FormOfReceipt ?? ""},
                {"muc_do_bao_mat", listConfidentialLevel.FirstOrDefault(u=>u.Id == data.SecurityLevelId)?.Name ?? ""},

                {"so_dang_ky", listCategoryItem.FirstOrDefault(u=>u.Id == data.RegistryId)?.Name ?? ""},

                // NEW
                {"ngay_den", data.ArrivalDate?.ToString("dd/MM/yyyy") ?? ""},
                {"so_den", data.ArrivalNumber ?? ""},

                {"ban_bo", data.BanBo?.ToString() ?? ""},
                {"ho_so", listProfile.FirstOrDefault(u=>u.Id == data.ProfileId)?.Name ?? ""},
                {"so_trang", data.PageCount?.ToString() ?? ""},
                {"nguoi_lien_quan", relatedUserNames ?? ""},
                {"mo_ta", data.Description ?? ""},
                {"so_tham_chieu", data.ReferenceNumber ?? ""},

                // ======= NƠI GỬI ========
                

            };

            using var doc = Xceed.Words.NET.DocX.Load(templatePath);

            foreach (var p in doc.Paragraphs)
            {
                p.Font("Times New Roman");
            }

            foreach (var t in doc.Tables)
            {
                foreach (var row in t.Rows)
                {
                    foreach (var cell in row.Cells)
                    {
                        foreach (var p in cell.Paragraphs)
                        {
                            p.Font("Times New Roman");
                        }
                    }
                }
            }

            foreach (var item in dict)
            {
                doc.ReplaceText($"{{{{{item.Key}}}}}", item.Value ?? "");
            }

            var receivers = (await connection.QueryAsync<PartnerDTO>(DocumentsIncomingTextSqlQueries.QueryGetListDocumentWithPartner, new { DocumentId = idDocument })).ToList();

            // Tạo bảng với số dòng = receivers + 1 (header), số cột = 4
            int rows = receivers.Count + 1;
            int cols = 4;

            var table = doc.AddTable(rows, cols);
            table.Alignment = Alignment.center;

            // Header
            table.Rows[0].Cells[0].Paragraphs[0].Append("Tên đối tác").Bold().Font("Times New Roman").FontSize(13);
            table.Rows[0].Cells[1].Paragraphs[0].Append("Địa chỉ").Bold().Font("Times New Roman").FontSize(13);
            table.Rows[0].Cells[2].Paragraphs[0].Append("Email").Bold().Font("Times New Roman").FontSize(13);
            table.Rows[0].Cells[3].Paragraphs[0].Append("SĐT").Bold().Font("Times New Roman").FontSize(13);

            // Data
            for (int i = 0; i < receivers.Count; i++)
            {
                var r = receivers[i];
                table.Rows[i + 1].Cells[0].Paragraphs[0].Append(r.Name ?? "").Font("Times New Roman").FontSize(13);
                table.Rows[i + 1].Cells[1].Paragraphs[0].Append(r.Address ?? "").Font("Times New Roman").FontSize(13);
                table.Rows[i + 1].Cells[2].Paragraphs[0].Append(r.Email ?? "").Font("Times New Roman").FontSize(13);
                table.Rows[i + 1].Cells[3].Paragraphs[0].Append(r.PhoneNumber ?? "").Font("Times New Roman").FontSize(13);
            }

            // =========================================
            // CHÈN VÀO VỊ TRÍ {{table_noi_gui}}
            // =========================================
            var para = doc.Paragraphs.FirstOrDefault(p => p.Text.Contains("{{table_noi_gui}}"));

            if (para != null)
            {
                // 1. Chèn bảng trước placeholder
                para.InsertTableBeforeSelf(table);

                // 2. Xóa placeholder trong paragraph
                para.ReplaceText("{{table_noi_gui}}", "");
            }

            #region ====== chèn chữ ký ========

            Picture AddSignature(DocX doc, string base64)
            {
                byte[] imgBytes = Convert.FromBase64String(base64);
                using MemoryStream ms = new MemoryStream(imgBytes);
                var img = doc.AddImage(ms);
                return img.CreatePicture(70, 180); // size
            }
            var listSignatures = await GetSignaturesAsync(idDocument);

            if (listSignatures != null && listSignatures.Count > 0)
            {

                if (listSignatures.Count == 1)
                {
                    var sign = listSignatures[0];
                    string placeholder = "{{chu_ky}}";

                    var signaturePara = doc.Paragraphs.FirstOrDefault(p => p.Text.Contains(placeholder));
                    Picture picture = AddSignature(doc, sign.signatureBase64);

                    if (signaturePara != null)
                    {
                        signaturePara.ReplaceText(placeholder, "");
                    }
                    else
                    {
                        signaturePara = doc.InsertParagraph();
                    }

                    signaturePara.Alignment = Alignment.right;
                    signaturePara.AppendPicture(picture);
                    signaturePara.AppendLine();
                    signaturePara.Append(sign.fullName)
                        .Font("Times New Roman")
                        .FontSize(13)
                        .Italic();
                }
                else
                {

                    int count = listSignatures.Count;
                    var tables = doc.InsertTable(1, count);
                    tables.Alignment = Alignment.center;

                    for (int i = 0; i < count; i++)
                    {
                        var sign = listSignatures[i];
                        var cell = table.Rows[0].Cells[i];

                        Picture picture = AddSignature(doc, sign.signatureBase64);

                        var paras = cell.Paragraphs[0];
                        paras.AppendPicture(picture);
                        paras.AppendLine();
                        paras.Append(sign.fullName)
                            .Font("Times New Roman")
                            .FontSize(13)
                            .Italic();
                        paras.Alignment = Alignment.center;
                    }
                }
            }
            #endregion

            using var ms = new MemoryStream();
            doc.SaveAs(ms);
            ms.Position = 0;

            // Convert sang Base64 để trả về API
            string base64 = Convert.ToBase64String(ms.ToArray());

            return new TemplateApi<string>(base64, null, "Xuất Word thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            throw new Exception("Load DOCX ERROR: " + ex.Message, ex);
        }
    }
    public async Task<Dictionary<string, object>> ExportPdfAsync(Guid idDocument)
    {
        using var connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var data = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingTextDTO>(
            DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById,
            new { Id = idDocument }
        );

        if (data == null)
            return null;

        // ===== LOAD supporting data =====
        var listUser = (await connection.QueryAsync<UserDTO>(UserSqlQueries.AllUser)).ToList();
        var listProfile = (await connection.QueryAsync<ProfileDTO>(ProfileSqlQueries.GetAllProfile)).ToList();
        var listUrgencyLevel = (await connection.QueryAsync<UrgencyLevelDTO>(UrgencyLevelSqlQueries.QueryGetAll)).ToList();
        var listForward = (await connection.QueryAsync<DocumentForwardingDTO>(
            DocumentForwardingQueries.QueryGetByDocumentId, new { DocumentId = idDocument })).ToList();
        var listConfidential = (await connection.QueryAsync<ConfidentialLevelDTO>(
            ConfidentialLevelSqlQueries.QueryGetAll)).ToList();
        var listDocType = (await connection.QueryAsync<DocumentTypeDTO>(
            DocumentTypeSqlQueries.QueryGetAll)).ToList();
        var listCategoryItem = (await connection.QueryAsync<CategoryItemDTO>(
            CategoryItemSqlQueries.QueryGetByCategoryId,
            new { CategoryId = Guid.Parse("AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597") })).ToList();

        // ===== RELATED USERS =====
        var relatedUsers = listForward
            .Select(f => listUser.FirstOrDefault(u => u.Id == f.ToUserId)?.FullName)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();
        string relatedUserNames = string.Join(", ", relatedUsers);

        // ===== NƠI GỬI — LOAD PARTNER =====
        var receivers = (await connection.QueryAsync<PartnerDTO>(
            DocumentsIncomingTextSqlQueries.QueryGetListDocumentWithPartner,
            new { DocumentId = idDocument }
        )).ToList();

        // ===== CREATE DOCX TABLE =====
        var dummyDoc = DocX.Create("temp.docx"); // chỉ để tạo Table (không ghi file)
        int rows = receivers.Count + 1;
        int cols = 4;

        var table = dummyDoc.AddTable(rows, cols);
        table.Alignment = Alignment.center;

        // Header
        table.Rows[0].Cells[0].Paragraphs[0].Append("Tên đối tác").Bold();
        table.Rows[0].Cells[1].Paragraphs[0].Append("Địa chỉ").Bold();
        table.Rows[0].Cells[2].Paragraphs[0].Append("Email").Bold();
        table.Rows[0].Cells[3].Paragraphs[0].Append("SĐT").Bold();

        // Data
        for (int i = 0; i < receivers.Count; i++)
        {
            var r = receivers[i];
            table.Rows[i + 1].Cells[0].Paragraphs[0].Append(r.Name ?? "");
            table.Rows[i + 1].Cells[1].Paragraphs[0].Append(r.Address ?? "");
            table.Rows[i + 1].Cells[2].Paragraphs[0].Append(r.Email ?? "");
            table.Rows[i + 1].Cells[3].Paragraphs[0].Append(r.PhoneNumber ?? "");
        }

        // ===== RETURN dictionary (string + object) =====
        var dict = new Dictionary<string, object>
    {
        {"ten_van_ban", data.Name ?? ""},
        {"loai_van_ban", listDocType.FirstOrDefault(u=>u.Id == data.DocumentTypeId)?.Name ?? ""},
        {"muc_do_khan_cap", data.ImportanceAndUrgency ?? ""},
        {"ngay_tren_van_ban", data.DocumentDate?.ToString("dd/MM/yyyy") ?? ""},
        {"thoi_han_yeu_cau", data.DurationDate?.ToString("dd/MM/yyyy") ?? ""},
        {"thong_tin_lien_he", data.ContactInformation ?? ""},
        {"tinh_trang", data.Status ?? ""},
        {"han_xu_ly", data.ProcessingTime?.ToString("dd/MM/yyyy") ?? ""},
        {"ket_qua_xu_ly", data.ProcessingResults ?? ""},
        {"hinh_thuc_van_ban", data.FormOfReceipt ?? ""},
        {"muc_do_bao_mat", listConfidential.FirstOrDefault(u=>u.Id == data.SecurityLevelId)?.Name ?? ""},
        {"so_dang_ky", listCategoryItem.FirstOrDefault(u=>u.Id == data.RegistryId)?.Name ?? ""},
        {"ngay_den", data.ArrivalDate?.ToString("dd/MM/yyyy") ?? ""},
        {"so_den", data.ArrivalNumber ?? ""},
        {"ban_bo", data.BanBo?.ToString() ?? ""},
        {"ho_so", listProfile.FirstOrDefault(u=>u.Id == data.ProfileId)?.Name ?? ""},
        {"so_trang", data.PageCount?.ToString() ?? ""},
        {"nguoi_lien_quan", relatedUserNames},
        {"mo_ta", data.Description ?? ""},
        {"so_tham_chieu", data.ReferenceNumber ?? ""},

        // gửi bảng
        {"table_noi_gui", table}
    };

        return dict;
    }

    public async Task<List<(string fullName, string signatureBase64)>> GetSignaturesAsync(Guid idDocument)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));


        var template = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentDTO>(
            WorkflowDocumentQueries.QueryGetByDocumentId,
            new { DocumentId = idDocument }
        );

        if (template == null)
        {
            return new List<(string fullName, string signatureBase64)>();
        }

        var listStepOfTemplate = (await connection.QueryAsync<WorkflowStepDTO>(
            WorkflowStepSqlQueries.QueryGetByTemplateId,
            new { TemplateId = template.TemplateId }
        )).ToList();


        var instance = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstancesDTO>(
            WorkflowDocumentInstancesSqlQueries.QueryGetByItemId,
            new { ItemId = idDocument }
        );
        if (instance == null)
        {
            return new List<(string fullName, string signatureBase64)>();
        }

        var listStepApprove = await _workFlowDocumentHistoryRepository
            .GetWorkFlowHistoryStepByIdInstance(instance.Id, template.TemplateId, 0, 0);


        int currentRound = listStepApprove.ListPayload.Max(x => x.Round);


        var approvedSteps = listStepApprove.ListPayload
            .Where(x => x.Round == currentRound
                        && x.ApprovedAt != null
                        && listStepOfTemplate.Any(t => t.Id == x.CurrentStepId
                                                   && t.DigitalSignature == true))
            .OrderBy(x => x.ApprovedAt)
            .ToList();


        var listUserSignatures = (await connection.QueryAsync<SignatureDTO>(SignatureSqlQueries.GetAll)).ToList();
        var listUser = (await connection.QueryAsync<UserDTO>(UserSqlQueries.AllUser)).ToList();

        var listSignatures = new List<(string fullName, string signatureBase64)>();

        foreach (var step in approvedSteps)
        {
            var userSign = listUserSignatures.FirstOrDefault(u => u.UserId == step.UserId);
            var userInfo = listUser.FirstOrDefault(u => u.Id == step.UserId);

            if (userSign != null && userSign.ImageFile != null && userSign.ImageFile.Length > 0)
            {
                string base64 = Convert.ToBase64String(userSign.ImageFile);
                string fullName = userInfo.FullName ?? userSign.SignatureName;

                listSignatures.Add((fullName, base64));
            }
        }

        return listSignatures;
    }

}
