using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.DocumentTemplateData;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[Route("api/v1/DocumentTemplateData")]
[ApiController]
public class DocumentTemplateDataController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DocumentTemplateDataController> _logger;
    private string _uploadedFilesFolder = string.Empty;

    public DocumentTemplateDataController(IUnitOfWork unitOfWork, ILogger<DocumentTemplateDataController> logger, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _uploadedFilesFolder = Path.Combine(env.ContentRootPath, "Attachments");
    }

    [HttpGet("getListDocumentTemplateData")]
    public async Task<IActionResult> GetListDocumentTemplateData(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.DocumentTemplateData.GetAllAsync(pageNumber, pageSize);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpGet("getDocumentTemplateDataById")]
    public async Task<IActionResult> GetDocumentTemplateDataById(Guid id)
    {
        var templateApi = await _unitOfWork.DocumentTemplateData.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getDocumentStorageStatistics")]
    public async Task<IActionResult> GetDocumentStorageStatistics(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.DocumentTemplateData.GetDocumentStorageStatistics(_uploadedFilesFolder);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpGet("getByIdAttachmentFile")]
    public async Task<IActionResult> GetByIdAttachmentFile(Guid id)
    {
        var templateApi = await _unitOfWork.ReceivingDepartmentDocument.GetByIdAttachmentFileAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("insertDocumentTemplateData")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertDocumentTemplateData(DocumentTemplateDataModel documentTemplateDataModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var documentTemplateDataDTO = documentTemplateDataModel.Adapt<DocumentTemplateDataDTO>();

        documentTemplateDataDTO.Id = Guid.NewGuid();
        documentTemplateDataDTO.Created = DateTime.Now;

        var result = await _unitOfWork.DocumentTemplateData.InsertAsync(documentTemplateDataDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("updateDocumentTemplateData")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateDocumentTemplateData(DocumentTemplateDataModel documentTemplateDataModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var documentTemplateDataDTO = documentTemplateDataModel.Adapt<DocumentTemplateDataDTO>();
        documentTemplateDataDTO.Modified = DateTime.Now;

        var result = await _unitOfWork.DocumentTemplateData.UpdateAsync(documentTemplateDataDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deleteDocumentTemplateData")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteDocumentTemplateData(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.DocumentTemplateData.RemoveListAsync(ids, _uploadedFilesFolder, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

}

