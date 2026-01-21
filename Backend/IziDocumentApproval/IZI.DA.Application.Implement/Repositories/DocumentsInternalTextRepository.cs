using Dapper;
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
using System.Threading.Channels;
using Xceed.Document.NET;
using Xceed.Words.NET;




namespace IZI.DA.Application.Implement.Repositories;

public class DocumentsInternalTextRepository : IDocumentsInternalTextRepository
{

    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;
    private readonly IWorkFlowRepository _workFlowRepository;
    private readonly IDocumentsIncomingTextRepository _documentsIncomingTextRepository;

    public DocumentsInternalTextRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService, IWorkFlowRepository workFlowRepository, IDocumentsIncomingTextRepository documentsIncomingTextRepository)
    {
        _configuration = configuration;
        _channel = channel;
        _referenceService = referenceService;
        _auditService = auditService;
        _workFlowRepository = workFlowRepository;
        _documentsIncomingTextRepository = documentsIncomingTextRepository;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<DocumentsInternalTextDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<DocumentsInternalText>(DocumentsInternalTextQueries.QueryGetListAllDocumentsInternalText)).ToList();
        foreach (var item in datas)
        {
            var documentAttachments = (await connection.QueryAsync<DocumentAttachmentMapping>(ReceivingDepartmentDocumentQueries.GetDocumentAttachmentByDocumentId, new { DocumentId = item.Id })).ToList();
            if (documentAttachments.Any()) item.DocumentAttachmentMapping = documentAttachments;
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<DocumentsInternalTextDTO>()), datas.Count);
    }


    public async Task<TemplateApi<DocumentsInternalTextDTO>> GetAllAsync(int pageNumber, int pageSize, Guid userId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datasOne = (await connection.QueryAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextByToUserId, new { ToUserId = userId })).ToList();

        var datasTwo = (await connection.QueryAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetListAllDocumentsInternalText)).ToList();
        var datasThree = (await connection.QueryAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextByHanleToUserId, new { ToUserId = userId })).ToList();
        var datas = datasOne.Concat(datasTwo).DistinctBy(x => x.Id).OrderByDescending(x => x.Created).ToList();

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

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<DocumentsInternalTextDTO>()), datas.Count);
    }

    public async Task<TemplateApi<DocumentsInternalTextDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = id });

        if (data == null)
        {
            return new Pagination().HandleGetByIdRespond(new DocumentsInternalTextDTO());
        }

        var documentAttachments = (await connection.QueryAsync<DocumentAttachmentMapping>(ReceivingDepartmentDocumentQueries.GetDocumentAttachmentByDocumentId, new { DocumentId = data.Id })).ToList();
        if (documentAttachments.Any()) data.DocumentAttachmentMapping = documentAttachments;

        var workflowDocument = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = data.Id });
        if (workflowDocument != null) data.IdWorkflowTemplate = workflowDocument.TemplateId;

        var workflowDocumentIntances = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstancesDTO>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemId, new { ItemId = data.Id });
        if (workflowDocumentIntances != null) data.WorkflowDocumentInstances = workflowDocumentIntances;

        return new Pagination().HandleGetByIdRespond(data.Adapt<DocumentsInternalTextDTO>());
    }

    public Task<TemplateApi<DocumentsInternalTextDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<DocumentsInternalTextDTO>> InsertAsync(DocumentsInternalTextDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            model.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "DocumentInternal", "DOC-INTERNAL");

            //if (model.ReceivingDepartments is not null)
            //{
            //    foreach (var deptId in model.ReceivingDepartments)
            //    {
            //        var rd = new ReceivingDepartmentDocumentDTO
            //        {
            //            Id = Guid.NewGuid(),
            //            DepartmentId = deptId,
            //            DocumentId = model.Id,
            //            Status = StatusConst.Document.ReceivingDepartmentDocumentStatus.NEW
            //        };

            //        await _auditService.SetAuditFields(rd, idUserCurrent, true);

            //        await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.Insert, rd, transaction: tran);
            //    }
            //}

            if (model.ListUserDocumentForwarding is not null)
            {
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
                            DocumentId = model.Id,

                        };

                        await _auditService.SetAuditFields(dpDto, idUserCurrent, true);
                        await connection.ExecuteAsync(HandlerQueries.QueryInsert, dpDto, transaction: tran);
                    }
                }
            }
            if (model.AttachmentFileIds != null && model.AttachmentFileIds.Any()) // xử lý file đính kèm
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

                //    await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);
                await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);

                //    await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);
                //}
                await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);
            }
            //else if (model.ApproverId.HasValue && model.ApproverId.Value != Guid.Empty)
            //{
            //    var userApprove = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = model.ApproverId }, tran);

            // var workflowInstance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = model.Id }, tran);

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

            #endregion

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng DocumentsInternalText",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "DocumentsInternalText",
                IsSuccess = true,
                WithId = model.Id
            };


            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(DocumentsInternalTextQueries.QueryInsertDocumentsInternalText, model, tran);
            var history = new DocumentHistoriesDTO
            {
                Id = Guid.NewGuid(),
                DocumentId = model.Id,
                CreateById = idUserCurrent,
                Action = "đã khởi tạo văn bản",
                Created = DateTime.Now,
                Note = "Thêm mới văn bản nội bộ"
            };

            await connection.ExecuteAsync(DocumentsInternalTextQueries.QueryInsertDocumentHistories, history, tran);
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
            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);


            tran.Commit();
            return new TemplateApi<DocumentsInternalTextDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception e)
        {
            tran.Rollback();
            return new TemplateApi<DocumentsInternalTextDTO>(null, null, "Có lỗi khi thêm mới văn bản đi ! " + e.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentsInternalTextDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            //var workflowInstances = await connection.QueryAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetWorkflowInstancesByItemId, new { ItemId = ids }, tran);



            //await connection.ExecuteAsync(WorkflowHistorySqlQueries.QueryDeleteWorkflowHistoryByIdWorkFlowInstances, new { IdWorkFlowInstances = workflowInstances.Select(e => e.Id).ToList() }, tran);
            //await connection.ExecuteAsync(WorkflowInstancesSqlQueries.QueryDeleteWorkflowInstances, new { Ids = workflowInstances.Select(e => e.Id).ToList() }, tran);
            //await connection.ExecuteAsync(WorkflowStepSqlQueries.QueryDeleteWorkflowStepByTemplateIds, new { TemplateIds = workflowInstances.Select(e => e.TemplateId).ToList() }, tran);
            //await connection.ExecuteAsync(WorkflowTemplateSqlQueries.QueryDeleteWorkflowTemplate, new { Ids = workflowInstances.Select(e => e.TemplateId).ToList() }, tran);
            //await connection.ExecuteAsync(DocumentsInternalTextQueries.QueryDeleteDocumentsInternalText, new { Ids = ids }, tran);

            foreach (var i in ids)
            {
                await connection.ExecuteAsync(DiscussionQueries.DeleteDocumentDiscussionMappings, new { DocumentId = i }, tran);
                await connection.ExecuteAsync(DocumentForwardingQueries.QueryDelete, new { DocumentId = i }, tran);
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.Delete, new { DocumentId = i }, tran);
                await connection.ExecuteAsync(WorkflowDocumentQueries.QueryDeleteByDocumentId, new { DocumentId = i }, tran);
            }


            await connection.ExecuteAsync(DocumentsInternalTextQueries.QueryDeleteDocumentsInternalText, new { Ids = ids }, tran);
            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng DocumentsInternalText",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "DocumentsInternalText",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<DocumentsInternalTextDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentsInternalTextDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentsInternalTextDTO>> UpdateAsync(DocumentsInternalTextDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var oldData = await connection.QueryFirstOrDefaultAsync<DocumentsInternalText>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = model.Id }, transaction: tran);
            var changedFields = await GetChangedFieldsAsync(oldData, model, connection, tran);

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
            if (model.ListUserHandle is not null)
            {

                await connection.ExecuteAsync(HandlerQueries.QueryDelete, new { DocumentId = model.Id }, transaction: tran);
                foreach (var item in model.ListUserHandle)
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
                Content = $"{fullName} đã cập nhật bảng DocumentsInternalText",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "DocumentsInternalText",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            var documentsInternalText = model.Adapt<DocumentsInternalTextDTO>();

            await _auditService.SetAuditFields(documentsInternalText, idUserCurrent, false);

            await connection.ExecuteAsync(DocumentsInternalTextQueries.QueryUpdateDocumentsInternalText, documentsInternalText, tran);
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

                await connection.ExecuteAsync(DocumentsInternalTextQueries.QueryInsertDocumentHistories, history, tran);
            }
            tran.Commit();

            return new TemplateApi<DocumentsInternalTextDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentsInternalTextDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }


    public async Task<TemplateApi<DocumentsInternalTextDTO>> UpdateStatusAsync(Guid idDocumnet, string status)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(DocumentsInternalTextQueries.QueryUpdateDocumentByStatus, new { Id = idDocumnet, Status = status }, tran);

            tran.Commit();

            return new TemplateApi<DocumentsInternalTextDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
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



    private static async Task<List<string>> GetChangedFieldsAsync(
   DocumentsInternalText oldData,
   DocumentsInternalTextDTO newData,
   IDbConnection connection, IDbTransaction? transaction = null)
    {
        var changedFields = new List<string>();
        if (oldData == null || newData == null) return changedFields;


        var ignoredProps = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Status", "IsDeleted", "Created", "Modified",
        "CreatedById", "ModifiedById", "CreatedBy", "ModifiedBy",
        "CreatedByFullName", "ModifiedByFullName","SendingDepartmentCode","SendingDepartmentName",
         "SendingOtherDepartment","AttachmentFileIds","ListUserDocumentForwarding","ListUserHandle","ListPartNer",
         "AppId","ItemId","IdWorkflowTemplate"
    };

        var propsOld = typeof(DocumentsInternalText).GetProperties();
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

            var newProp = typeof(DocumentsInternalTextDTO).GetProperty(prop.Name);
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
            else if (prop.Name == "SendingDepartmentId")
            {
                var listUnit = (await connection.QueryAsync<Unit>(UnitSqlQueries.GetAllUnit, transaction: transaction)).ToList();
                var oldName = listUnit.FirstOrDefault(x => x.Id.ToString() == oldValue)?.UnitName ?? oldValue;
                var newName = listUnit.FirstOrDefault(x => x.Id.ToString() == newValue)?.UnitName ?? newValue;
                if (oldName != newName)
                    changedFields.Add($"Đơn vị soạn thảo: từ <b>{oldName}</b> thành <b>{newName}</b>");
            }
            else if (prop.Name == "RegistryId")
            {
                var listCategoryItem = (await connection.QueryAsync<CategoryItem>(CategoryItemSqlQueries.QueryGetByCategoryId, new { CategoryId = "AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597" }, transaction: transaction)).ToList();
                var oldName = listCategoryItem.FirstOrDefault(x => x.Id.ToString() == oldValue)?.Name ?? oldValue;
                var newName = listCategoryItem.FirstOrDefault(x => x.Id.ToString() == newValue)?.Name ?? newValue;
                if (oldName != newName)
                    changedFields.Add($"Sổ đăng ký: từ <b>{oldName}</b> thành <b>{newName}</b>");
            }
            else if (prop.Name == "ProfileId")
            {
                var listProfile = (await connection.QueryAsync<Profile>(ProfileSqlQueries.GetAllProfile, transaction: transaction)).ToList();
               
                var oldName = listProfile.FirstOrDefault(x => x.Id.ToString() == oldValue)?.Name ?? oldValue;
                var newName = listProfile.FirstOrDefault(x => x.Id.ToString() == newValue)?.Name ?? newValue;

                if (oldName != newName)
                    changedFields.Add($"Hồ sơ: từ <b>{oldName}</b> thành <b>{newName}</b>");
              
            }
            else if (prop.Name == "ProcessingTime")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Hạn xử lý: từ <b>{FormatDate(oldValue)}</b> thành <b>{FormatDate(newValue)}</b>");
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
            else if (prop.Name == "ExpectedDate")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Ngày phát hành: từ <b>{FormatDate(oldValue)}</b> thành <b>{FormatDate(newValue)}</b>");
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
            else if (prop.Name == "ProcessingResults")
            {
                if (oldValue != newValue)
                    changedFields.Add($"Kết quả xử lý: từ <b>{oldValue}</b> thành <b>{newValue}</b>");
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
            // 1. Lấy dữ liệu văn bản từ DB
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var data = await connection.QueryFirstOrDefaultAsync<DocumentsInternalTextDTO>(
                DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById,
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
            var company = await connection.QueryFirstOrDefaultAsync<GeneralInformationDTO>(
               GeneralInformationSqlQueries.GetAll
           );

            var relatedUsers = listDocumentForwarding
                .Select(f => listUser.FirstOrDefault(u => u.Id == f.ToUserId)?.FullName)
                .Where(name => !string.IsNullOrEmpty(name))
                .ToList();

            // Nối thành chuỗi, phân cách bằng dấu phẩy
            var relatedUserNames = string.Join(", ", relatedUsers);

            if (data == null)
                return new TemplateApi<string>(null, null, "Không tìm thấy văn bản!", false, 0, 0, 0, 0);

            // 2. Load template Word


            string exportFileName = $"vb_{idDocument}_{DateTime.Now.Ticks}.docx";
            string exportPath = Path.Combine(exportFileName);


            var dict = new Dictionary<string, string>()
            {
                // tên cty
                {"company", company.OrganizationName.ToString() ?? ""},
                // Thông tin chính
                {"ten_van_ban", data.Name ?? ""},
                {"so_tham_chieu", data.ReferenceNumber ?? ""},
                {"loai_van_ban", listDocumentType.FirstOrDefault(u=>u.Id == data.DocumentTypeId)?.Name ?? ""},
                {"ngay_phat_hanh", data.ExpectedDate?.ToString("dd/MM/yyyy") ?? ""},
                {"don_vi_xoan_thao", data.SendingDepartmentName ?? ""},
                {"so_dang_ky", listCategoryItem.FirstOrDefault(u=>u.Id == data.RegistryId)?.Name ?? ""},      

                // Tình trạng xử lý
                {"tinh_trang", data.Status ?? ""},
                {"han_xu_ly", data.ProcessingTime?.ToString("dd/MM/yyyy") ?? ""},
                {"ket_qua_xu_ly", data.ProcessingResults ?? ""},

                // Thông tin bổ sung
                {"hinh_thuc_van_ban", data.FormOfReceipt ?? ""},
                {"muc_do_bao_mat", listConfidentialLevel.FirstOrDefault(u=>u.Id == data.SecurityLevelId)?.Name ?? ""},
                {"muc_do_khan_cap", listUrgencyLevel.FirstOrDefault(u=>u.Id == data.UrgencyLevelId)?.Name ?? ""},
                {"ho_so",listProfile.FirstOrDefault(u=>u.Id == data.ProfileId)?.Name ?? ""},
                {"ban_bo", data.BanBo?.ToString() ?? ""},
                {"so_trang", data.PageCount?.ToString() ?? ""},
                {"nguoi_lien_quan", relatedUserNames ?? ""},
                {"mo_ta", data.Description ?? ""},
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

            #region ====== chèn chữ ký ========

            // Hàm convert base64 thành Picture
            Picture AddSignature(DocX doc, string base64)
            {
                byte[] imgBytes = Convert.FromBase64String(base64);
                using MemoryStream ms = new MemoryStream(imgBytes);
                var img = doc.AddImage(ms);
                return img.CreatePicture(70, 180); // size
            }

            // Lấy danh sách chữ ký
            var listSignatures = await _documentsIncomingTextRepository.GetSignaturesAsync(idDocument);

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
                    var table = doc.InsertTable(1, count);
                    table.Alignment = Alignment.center;

                    for (int i = 0; i < count; i++)
                    {
                        var sign = listSignatures[i];
                        var cell = table.Rows[0].Cells[i];

                        Picture picture = AddSignature(doc, sign.signatureBase64);

                        var para = cell.Paragraphs[0];
                        para.AppendPicture(picture);
                        para.AppendLine();
                        para.Append(sign.fullName)
                            .Font("Times New Roman")
                            .FontSize(13)
                            .Italic();
                        para.Alignment = Alignment.center;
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
    public async Task<Dictionary<string, string>> ExportPdfAsync(Guid idDocument)
    {
        using var connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var data = await connection.QueryFirstOrDefaultAsync<DocumentsInternalTextDTO>(
            DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById,
            new { Id = idDocument }
        );

        if (data == null)
            return null;

        // Lấy dữ liệu hỗ trợ
        var listUser = (await connection.QueryAsync<UserDTO>(UserSqlQueries.AllUser)).ToList();
        var listProfile = (await connection.QueryAsync<ProfileDTO>(ProfileSqlQueries.GetAllProfile)).ToList();
        var listUrgencyLevel = (await connection.QueryAsync<UrgencyLevelDTO>(UrgencyLevelSqlQueries.QueryGetAll)).ToList();
        var listDocumentForwarding = (await connection.QueryAsync<DocumentForwardingDTO>(
            DocumentForwardingQueries.QueryGetByDocumentId, new { DocumentId = idDocument })).ToList();
        var listConfidentialLevel = (await connection.QueryAsync<ConfidentialLevelDTO>(
            ConfidentialLevelSqlQueries.QueryGetAll)).ToList();
        var listDocumentType = (await connection.QueryAsync<DocumentTypeDTO>(
            DocumentTypeSqlQueries.QueryGetAll)).ToList();
        var listCategoryItem = (await connection.QueryAsync<CategoryItemDTO>(
            CategoryItemSqlQueries.QueryGetByCategoryId,
            new { CategoryId = Guid.Parse("AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597") })).ToList();

        // Tạo tên người liên quan
        var relatedUsers = listDocumentForwarding
            .Select(f => listUser.FirstOrDefault(u => u.Id == f.ToUserId)?.FullName)
            .Where(name => !string.IsNullOrEmpty(name))
            .ToList();
        string relatedUserNames = string.Join(", ", relatedUsers);

        // Trả về dictionary
        var dict = new Dictionary<string, string>
    {
        {"ten_van_ban", data.Name ?? ""},
        {"so_tham_chieu", data.ReferenceNumber ?? ""},
        {"loai_van_ban", listDocumentType.FirstOrDefault(u => u.Id == data.DocumentTypeId)?.Name ?? ""},
        {"ngay_phat_hanh", data.ExpectedDate?.ToString("dd/MM/yyyy") ?? ""},
        {"don_vi_xoan_thao", data.SendingDepartmentName ?? ""},
        {"so_dang_ky", listCategoryItem.FirstOrDefault(u => u.Id == data.RegistryId)?.Name ?? ""},
        {"tinh_trang", data.Status ?? ""},
        {"han_xu_ly", data.ProcessingTime?.ToString("dd/MM/yyyy") ?? ""},
        {"ket_qua_xu_ly", data.ProcessingResults ?? ""},
        {"hinh_thuc_van_ban", data.FormOfReceipt ?? ""},
        {"muc_do_bao_mat", listConfidentialLevel.FirstOrDefault(u => u.Id == data.SecurityLevelId)?.Name ?? ""},
        {"muc_do_khan_cap", listUrgencyLevel.FirstOrDefault(u => u.Id == data.UrgencyLevelId)?.Name ?? ""},
        {"ho_so", listProfile.FirstOrDefault(u => u.Id == data.ProfileId)?.Name ?? ""},
        {"ban_bo", data.BanBo?.ToString() ?? ""},
        {"so_trang", data.PageCount?.ToString() ?? ""},
        {"nguoi_lien_quan", relatedUserNames},
        {"mo_ta", data.Description ?? ""}
    };

        return dict;
    }



}

