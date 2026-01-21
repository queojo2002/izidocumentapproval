using Dapper;
using DPD.HR.Application.Queries.Queries;
using DPD.HumanResources.Interface.Interfaces;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Implement.Services;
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

namespace IZI.DA.Application.Implement.Repositories
{
    public class DocumentDraftRepository : IDocumentDraftRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly Channel<EmailMessage> _channel;
        private readonly IReferenceNumberService _referenceService;
        private readonly IAuditService _auditService;
        private readonly IWorkFlowRepository _workFlowRepository;


        #endregion

        #region ===[ Constructor ]=================================================================

        public DocumentDraftRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService, IWorkFlowRepository workFlowRepository)
        {
            _configuration = configuration;
            _channel = channel;
            _referenceService = referenceService;
            _auditService = auditService;
            _workFlowRepository = workFlowRepository;

        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<DocumentDraftDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<DocumentDraft>(DocumentDraftSqlQueries.QueryGetAll)).ToList();
            foreach (var item in datas)
            {
                var documentAttachments = (await connection.QueryAsync<DocumentAttachmentMapping>(ReceivingDepartmentDocumentQueries.GetDocumentAttachmentByDocumentId, new { DocumentId = item.Id })).ToList();
                if (documentAttachments.Any()) item.DocumentAttachmentMapping = documentAttachments;

                var workflowDocument = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = item.Id });
                if (workflowDocument != null) item.IdWorkflowTemplate = Guid.Parse(workflowDocument.TemplateId.ToString());
            }

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<DocumentDraftDTO>()), datas.Count);

        }

        public Task<TemplateApi<DocumentDraftDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<DocumentDraftDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var News = await connection.QueryFirstOrDefaultAsync<DocumentDraft>(DocumentDraftSqlQueries.QueryGetDocumentDraftById, new { Id = id });

            return new Pagination().HandleGetByIdRespond(News.Adapt<DocumentDraftDTO>());
        }

        public async Task<TemplateApi<DocumentDraftDTO>> InsertAsync(DocumentDraftDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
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

                await connection.ExecuteAsync(DocumentDraftSqlQueries.QueryInsertDocumentDraft, model, tran);
                tran.Commit();
                return new TemplateApi<DocumentDraftDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                return new TemplateApi<DocumentDraftDTO>(null, null, "Có lỗi khi thêm mới văn bản nội bộ !", false, 0, 0, 0, 0);
            }
        }

        public Task<TemplateApi<DocumentDraftDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<DocumentDraftDTO>> RemoveByIdAsync(Guid id, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {

                await connection.ExecuteAsync(DocumentDraftSqlQueries.QueryDeleteById, new { Id = id }, tran);



                var diaries = new Diary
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
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<DocumentDraftDTO>(null, null, null, true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<DocumentDraftDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }


        public async Task<TemplateApi<DocumentDraftDTO>> UpdateAsync(DocumentDraftDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var checkExist = await connection.QueryFirstOrDefaultAsync<DocumentDraft>(DocumentDraftSqlQueries.QueryGetDocumentDraftById, new { Id = model.Id }, tran);

                if (checkExist == null)
                {
                    throw new Exception("Văn bản không tồn tại !");
                }
                else if (idUserCurrent != checkExist.CreatedById)
                {
                    throw new Exception("Bạn không có quyền chỉnh sửa");
                }

                var workflowDoc = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = model.Id }, tran);

                if (workflowDoc != null)
                {
                    checkExist.IdWorkflowTemplate = workflowDoc.TemplateId;
                }
                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng DocumentsDraft",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "DocumentsDraft",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);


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

                var documentDraft = model.Adapt<DocumentsInternalText>();

                await connection.ExecuteAsync(DocumentDraftSqlQueries.QueryUpdateDocumentDraft, documentDraft, tran);
                var workflowInstance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = model.Id }, tran);

                if (model.IdWorkflowTemplate != null && workflowDoc == null && model.IdWorkflowTemplate != Guid.Empty) // xử lý workflow nếu có
                {
                    WorkflowDocument workflowDocument = new WorkflowDocument()
                    {
                        Id = Guid.NewGuid(),
                        DocumentId = model.Id,
                        TemplateId = Guid.Parse(model.IdWorkflowTemplate.Value.ToString())
                    };

                    await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);

                    await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);
                }
                else if (model.ApproverId.HasValue && model.ApproverId.Value != Guid.Empty)
                {
                    var userApprove = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = model.ApproverId }, tran);

                    if (userApprove == null)
                    {
                        throw new Exception("Người chỉnh định duyệt không tồn tại!");
                    }

                    //WorkflowTemplate workflowTemplate = new WorkflowTemplate()
                    //{
                    //    Id = Guid.NewGuid(),
                    //    AppId = null,
                    //    WorkflowName = "Quy trình chỉ định người dùng",
                    //    WorkflowCode = Guid.NewGuid().ToString(),
                    //    Order = 0,
                    //    Status = StatusConst.WORKFLOWTEMPLATE.HIDDEN,
                    //    StartWorkflowButton = "Gửi duyệt",
                    //    DefaultCompletedStatus = "Hoàn thành",
                    //    TableName = string.Empty,
                    //    CreatedDate = DateTime.Now
                    //};


                    //WorkflowStep workflowStep = new WorkflowStep()
                    //{
                    //    Id = Guid.NewGuid(),
                    //    TemplateId = workflowTemplate.Id,
                    //    IdUserAssign = model.ApproverId,
                    //    IdRoleAssign = null,
                    //    IdUnitAssign = null,
                    //    StepName = "Chờ " + userApprove.FullName + " duyệt",
                    //    RejectName = StatusConst.WORKFLOW.REJECTED,
                    //    OutCome = StatusConst.WORKFLOW.APPROVED,
                    //    ProcessWorkflowButton = StatusConst.WORKFLOW.STEPNAME_APPROVED,
                    //    StatusColor = "#722ed1",
                    //    AllowTerminated = true,
                    //    Order = 1,
                    //    Status = 0,
                    //    IsDirectUnit = true,
                    //    DueDays = 30,
                    //    CreatedDate = DateTime.Now
                    //};

                    //WorkflowDocument workflowDocument = new WorkflowDocument()
                    //{
                    //    Id = Guid.NewGuid(),
                    //    DocumentId = model.Id,
                    //    TemplateId = workflowTemplate.Id
                    //};

                    //await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);


                    //await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);

                }



                //if (
                //    (documentDraft.IdWorkflowTemplate != null && checkExist.IdWorkflowTemplate != null && checkExist.IdWorkflowTemplate != documentDraft.IdWorkflowTemplate) ||
                //    (documentDraft.ApproverId != null && checkExist.ApproverId != null && checkExist.ApproverId != documentDraft.ApproverId)
                //   )
                //{
                //    WorkflowDocument workflowDocument = new WorkflowDocument()
                //    {
                //        Id = Guid.NewGuid(),
                //        DocumentId = model.Id,
                //        TemplateId = model.IdWorkflowTemplate!.Value
                //    };


                //    await connection.ExecuteAsync(WorkflowDocumentQueries.QueryDeleteByDocumentId, new { DocumentId = model.Id }, tran);

                //    await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);

                //    await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);

                //}



                tran.Commit();

                return new TemplateApi<DocumentDraftDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }


        public async Task<TemplateApi<DocumentDraftDTO>> UpdateA(DocumentDraftDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var checkExist = await connection.QueryFirstOrDefaultAsync<DocumentDraft>(DocumentDraftSqlQueries.QueryGetDocumentDraftById, new { Id = model.Id }, tran);

                if (checkExist == null)
                {
                    throw new Exception("Văn bản không tồn tại !");
                }
                else if (idUserCurrent != checkExist.CreatedById)
                {
                    throw new Exception("Bạn không có quyền chỉnh sửa");
                }

                var workflowDoc = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = model.Id }, tran);

                if (workflowDoc != null)
                {
                    checkExist.IdWorkflowTemplate = workflowDoc.TemplateId;
                }
                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng DocumentsDraft",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "DocumentsDraft",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);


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

                var documentDraft = model.Adapt<DocumentsInternalText>();

                await connection.ExecuteAsync(DocumentDraftSqlQueries.QueryUpdateDocumentDraft, documentDraft, tran);
                var workflowInstance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = model.Id }, tran);

                if (model.IdWorkflowTemplate != null && workflowDoc == null && model.IdWorkflowTemplate != Guid.Empty) // xử lý workflow nếu có
                {
                    WorkflowDocument workflowDocument = new WorkflowDocument()
                    {
                        Id = Guid.NewGuid(),
                        DocumentId = model.Id,
                        TemplateId = Guid.Parse(model.IdWorkflowTemplate.Value.ToString())
                    };

                    await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);

                    await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);
                }
                else if (model.ApproverId.HasValue && model.ApproverId.Value != Guid.Empty)
                {
                    var userApprove = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = model.ApproverId }, tran);

                    if (userApprove == null)
                    {
                        throw new Exception("Người chỉnh định duyệt không tồn tại!");
                    }

                    //WorkflowTemplate workflowTemplate = new WorkflowTemplate()
                    //{
                    //    Id = Guid.NewGuid(),
                    //    AppId = null,
                    //    WorkflowName = "Quy trình chỉ định người dùng",
                    //    WorkflowCode = Guid.NewGuid().ToString(),
                    //    Order = 0,
                    //    Status = StatusConst.WORKFLOWTEMPLATE.HIDDEN,
                    //    StartWorkflowButton = "Gửi duyệt",
                    //    DefaultCompletedStatus = "Hoàn thành",
                    //    TableName = string.Empty,
                    //    CreatedDate = DateTime.Now
                    //};


                    //WorkflowStep workflowStep = new WorkflowStep()
                    //{
                    //    Id = Guid.NewGuid(),
                    //    TemplateId = workflowTemplate.Id,
                    //    IdUserAssign = model.ApproverId,
                    //    IdRoleAssign = null,
                    //    IdUnitAssign = null,
                    //    StepName = "Chờ " + userApprove.FullName + " duyệt",
                    //    RejectName = StatusConst.WORKFLOW.REJECTED,
                    //    OutCome = StatusConst.WORKFLOW.APPROVED,
                    //    ProcessWorkflowButton = StatusConst.WORKFLOW.STEPNAME_APPROVED,
                    //    StatusColor = "#722ed1",
                    //    AllowTerminated = true,
                    //    Order = 1,
                    //    Status = 0,
                    //    IsDirectUnit = true,
                    //    DueDays = 30,
                    //    CreatedDate = DateTime.Now
                    //};

                    //WorkflowDocument workflowDocument = new WorkflowDocument()
                    //{
                    //    Id = Guid.NewGuid(),
                    //    DocumentId = model.Id,
                    //    TemplateId = workflowTemplate.Id
                    //};

                    //await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);


                    //await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);

                }



                //if (
                //    (documentDraft.IdWorkflowTemplate != null && checkExist.IdWorkflowTemplate != null && checkExist.IdWorkflowTemplate != documentDraft.IdWorkflowTemplate) ||
                //    (documentDraft.ApproverId != null && checkExist.ApproverId != null && checkExist.ApproverId != documentDraft.ApproverId)
                //   )
                //{
                //    WorkflowDocument workflowDocument = new WorkflowDocument()
                //    {
                //        Id = Guid.NewGuid(),
                //        DocumentId = model.Id,
                //        TemplateId = model.IdWorkflowTemplate!.Value
                //    };


                //    await connection.ExecuteAsync(WorkflowDocumentQueries.QueryDeleteByDocumentId, new { DocumentId = model.Id }, tran);

                //    await _auditService.SetAuditFields(workflowDocument, idUserCurrent, true);

                //    await connection.ExecuteAsync(WorkflowDocumentQueries.QueryInsert, workflowDocument, tran);

                //}



                tran.Commit();

                return new TemplateApi<DocumentDraftDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

    }
}
