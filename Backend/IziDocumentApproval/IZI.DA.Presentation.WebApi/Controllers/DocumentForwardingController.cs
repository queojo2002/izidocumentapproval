using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.DocumentForwarding;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[Route("api/v1/DocumentForwarding")]
[ApiController]
public class DocumentForwardingController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DocumentForwardingController> _logger;

    public DocumentForwardingController(IUnitOfWork unitOfWork, ILogger<DocumentForwardingController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }


    [HttpGet("getListDocumentForwarding")]
    public async Task<IActionResult> GetListDocumentForwarding(int pageNumber, int pageSize)
    {
        var result = await _unitOfWork.DocumentForwarding.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Lấy danh sách Category: {message}", result.Message);
        return Ok(result);
    }


    [HttpPost("insertDocumentForwarding")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertDocumentForwarding(DocumentForwardingModel documentForwardingModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        
        var dto = documentForwardingModel.Adapt<DocumentForwardingDTO>();
        //var listDocumentForwarding = await _unitOfWork.DocumentForwarding.GetAllByDocumentIdAsync(0, 0, documentForwardingModel.DocumentId);
        //if (listDocumentForwarding?.ListPayload != null && listDocumentForwarding.ListPayload.Any(x => x.ToUserId == idUserCurrent))
        //{
        //    return Ok(new TemplateApi<DocumentForwardingDTO>(null, null, "Người dùng không có quyền chuyển tiếp!", false, 0, 0, 0, 0));
        //}

        dto.FromUserId = idUserCurrent;
        //dto.ToUserId = documentForwardingModel.ModifiedById??Guid.Empty;
        var result = await _unitOfWork.DocumentForwarding.InsertAsync(dto, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }
}

