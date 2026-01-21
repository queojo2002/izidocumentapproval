using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/emailTemplate")]
[ApiController]
public class EmailTemplateController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<EmailTemplateController> _logger;

    public EmailTemplateController(IUnitOfWork unitOfWork, ILogger<EmailTemplateController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListEmailTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListEmailTemplate(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.EmailTemplate.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getEmailTemplateById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetEmailTemplateById(Guid id)
    {
        var templateApi = await _unitOfWork.EmailTemplate.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPut("updateEmailTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateEmailTemplate(EmailTemplateDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.EmailTemplate.UpdateAsync(model, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }
}

