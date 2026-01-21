using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Constans;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.DocumentDraft;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[Route("api/v1/documentDraft")]
[ApiController]
public class DocumentDraftController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DocumentDraftController> _logger;

    #endregion

    #region ===[ Constructor ]=================================================================

    public DocumentDraftController(IUnitOfWork unitOfWork, ILogger<DocumentDraftController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    #endregion
    [HttpGet("getListAllDocumentDraft")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAllDocumentDraft(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.DocumentDraft.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    //[HttpGet("getAllKeyWord")]
    //[Authorize(ListRole.User)]
    //public async Task<IActionResult> GetAllKeyWord(int pageNumber, int pageSize)
    //{
    //    var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
    //    var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

    //    var templateApi = await _unitOfWork.DocumentDraft.GetAllKeyWord(pageNumber, pageSize);
    //    _logger.LogInformation("Thành công : {message}", templateApi.Message);
    //    return Ok(templateApi);
    //}

    [HttpGet("getDocumentDraftById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetDocumentDraftById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.DocumentDraft.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);

    }
    [HttpPost("insertDocumentDraft")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertDocumentDraft(DocumentDraftModel DocumentDraftModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var user = _unitOfWork.User.GetByIdAsync(idUserCurrent).Result;
        var unit = _unitOfWork.Unit.GetByIdAsync(DocumentDraftModel.SendingDepartmentId ?? Guid.Empty).Result;
        var DocumentDraftDto = DocumentDraftModel.Adapt<DocumentDraftDTO>();

        DocumentDraftDto.Id = Guid.NewGuid();
        DocumentDraftDto.Created = DateTime.Now;
        DocumentDraftDto.Modified = DateTime.Now;
        DocumentDraftDto.IsDeleted = false;
        DocumentDraftDto.Name = "Izi - Document Form";
        DocumentDraftDto.Status = "New";
        DocumentDraftDto.CreatedByFullName = nameUserCurrent;
        DocumentDraftDto.CreatedBy = user?.Payload?.Email;
        DocumentDraftDto.SendingDepartmentCode = unit?.Payload?.UnitCode;
        DocumentDraftDto.SendingDepartmentName = unit?.Payload?.UnitName;
        DocumentDraftDto.CreatedById = idUserCurrent;
        if (DocumentDraftModel.IsDirect == null && DocumentDraftModel.IsEmail == null && DocumentDraftModel.IsFax == null && DocumentDraftModel.IsPostOffice == null)
        {
            return Ok(new TemplateApi<DocumentDraftDTO>(null, null, "Vui lòng chọn hình thức nhận!", false, 0, 0, 0, 0));
        }
        if (DocumentDraftDto.ReceivingDepartments is not null)
        {
            foreach (var deptId in DocumentDraftDto.ReceivingDepartments)
            {
                var rd = new ReceivingDepartmentDocumentDTO
                {
                    Id = Guid.NewGuid(),
                    DepartmentId = deptId,
                    DocumentId = DocumentDraftDto.Id,
                    Status = "New",
                    Created = DateTimeOffset.Now,
                    Modified = DateTimeOffset.Now
                };

                await _unitOfWork.ReceivingDepartmentDocument.InsertAsync(rd, idUserCurrent, nameUserCurrent);
            }
        }
        var result = await _unitOfWork.DocumentDraft.InsertAsync(DocumentDraftDto, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }


    [HttpPut("updateDocumentDraft")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateDocumentDraft(DocumentDraftModel DocumentDraftModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var user = _unitOfWork.User.GetByIdAsync(idUserCurrent).Result;
        var unit = _unitOfWork.Unit.GetByIdAsync(DocumentDraftModel.SendingDepartmentId ?? Guid.Empty).Result;
        var DocumentDraftDto = DocumentDraftModel.Adapt<DocumentDraftDTO>();
        DocumentDraftDto.ModifiedByFullName = nameUserCurrent;
        DocumentDraftDto.ModifiedBy = user?.Payload?.Email;
        DocumentDraftDto.Modified = DateTime.Now;
        DocumentDraftDto.SendingDepartmentCode = unit?.Payload?.UnitCode;
        DocumentDraftDto.SendingDepartmentName = unit?.Payload?.UnitName;
        //DocumentDraftDto.Status = DocumentDraftModel.Status;
        DocumentDraftDto.CreatedById = idUserCurrent;


        if (DocumentDraftDto.ReceivingDepartments is not null)
        {
            await _unitOfWork.ReceivingDepartmentDocument.RemoveByIdAsync(DocumentDraftDto.Id, idUserCurrent, nameUserCurrent);

            foreach (var deptId in DocumentDraftDto.ReceivingDepartments)
            {
                var rd = new ReceivingDepartmentDocumentDTO
                {
                    Id = Guid.NewGuid(),
                    DepartmentId = deptId,
                    DocumentId = DocumentDraftDto.Id,
                    Status = "New",
                    Created = DateTimeOffset.Now,
                    Modified = DateTimeOffset.Now
                };

                await _unitOfWork.ReceivingDepartmentDocument.InsertAsync(rd, idUserCurrent, nameUserCurrent);
            }
        }

        var result = await _unitOfWork.DocumentDraft.UpdateAsync(DocumentDraftDto, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("changeDocument")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ChangeDocument(Guid id, string type)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var user = await _unitOfWork.User.GetByIdAsync(idUserCurrent);
        var documentDraft = await _unitOfWork.DocumentDraft.GetByIdAsync(id);
        var actackmentFiles = await _unitOfWork.ReceivingDepartmentDocument.GetAttachmentFileByIdDocumentAsync(id, 0, 0);
        //var workflowDocumentId = await _unitOfWork.WorkflowDocument.GetByDocumentId(id);

        if (user == null || user.Payload == null)
        {
            return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Người dùng không tồn tại!", false, 0, 0, 0, 0));
        }

        var unit = await _unitOfWork.Unit.GetByIdAsync(documentDraft.Payload.SendingDepartmentId ?? Guid.Empty);

        if (unit == null || unit.Payload == null)
        {
            return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Đơn vị không tồn tại!", false, 0, 0, 0, 0));
        }



        if (type == "VanBanDi")
        {
            var documentDto = documentDraft.Payload.Adapt<DocumentsIncomingTextDTO>();

            documentDto.Id = Guid.NewGuid();
            documentDto.IsDeleted = false;
            documentDto.SendingDepartmentCode = unit?.Payload?.UnitCode;
            documentDto.SendingDepartmentName = unit?.Payload?.UnitName;
            documentDto.Status = StatusConst.Document.NEW;
            //documentDto.Type = StatusConst.Document.DOCUMENT_OUT;
            documentDto.AttachmentFileIds = actackmentFiles.ListPayload.Select(x => x.Id).ToList();
            //documentDto.IdWorkflowTemplate = workflowDocumentId.Payload.TemplateId;

            if (string.IsNullOrEmpty(documentDto.Name))
            {
                return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Vui lòng nhập tên văn bản!", false, 0, 0, 0, 0));
            }


            var result = await _unitOfWork.DocumentsIncomingText.InsertAsync(documentDto, idUserCurrent, nameUserCurrent);
            await _unitOfWork.DocumentDraft.RemoveByIdAsync(id, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        else if (type == "VanBanDen")
        {
            var documentDto = documentDraft.Payload.Adapt<DocumentsIncomingTextDTO>();

            documentDto.Id = Guid.NewGuid();
            documentDto.IsDeleted = false;
            documentDto.SendingDepartmentCode = unit?.Payload?.UnitCode;
            documentDto.SendingDepartmentName = unit?.Payload?.UnitName;
            documentDto.Status = StatusConst.Document.NEW;
            //documentDto.Type = StatusConst.Document.DOCUMENT_IN;
            documentDto.AttachmentFileIds = actackmentFiles.ListPayload.Select(x => x.Id).ToList();
            //documentDto.IdWorkflowTemplate = workflowDocumentId.Payload.TemplateId;

            if (string.IsNullOrEmpty(documentDto.Name))
            {
                return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Vui lòng nhập tên văn bản!", false, 0, 0, 0, 0));
            }


            var result = await _unitOfWork.DocumentsIncomingText.InsertAsync(documentDto, idUserCurrent, nameUserCurrent);
            await _unitOfWork.DocumentDraft.RemoveByIdAsync(id, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        else
        {
            var documentsInternalTextDto = documentDraft.Payload.Adapt<DocumentsInternalTextDTO>();

            documentsInternalTextDto.Id = Guid.NewGuid();
            documentsInternalTextDto.IsDeleted = false;
            documentsInternalTextDto.SendingDepartmentCode = unit?.Payload?.UnitCode;
            documentsInternalTextDto.SendingDepartmentName = unit?.Payload?.UnitName;
            documentsInternalTextDto.AttachmentFileIds = actackmentFiles.ListPayload.Select(x => x.Id).ToList();

            var result = await _unitOfWork.DocumentsInternalText.InsertAsync(documentsInternalTextDto, idUserCurrent, nameUserCurrent);
            await _unitOfWork.DocumentDraft.RemoveByIdAsync(id, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }



    }

}

