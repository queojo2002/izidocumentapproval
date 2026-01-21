using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/documentType")]
[ApiController]
public class DocumentTypeController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DocumentTypeController> _logger;

    public DocumentTypeController(IUnitOfWork unitOfWork, ILogger<DocumentTypeController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListDocumentType")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListDocumentType(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.DocumentType.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getDocumentTypeById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetDocumentTypeById(Guid id)
    {
        var templateApi = await _unitOfWork.DocumentType.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpPost("insertDocumentType")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertDocumentType(DocumentTypeDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.DocumentType.InsertAsync(model, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("updateDocumentType")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateDocumentType(DocumentTypeDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.DocumentType.UpdateAsync(model, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deleteDocumentType")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteDocumentType(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.DocumentType.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }
}

