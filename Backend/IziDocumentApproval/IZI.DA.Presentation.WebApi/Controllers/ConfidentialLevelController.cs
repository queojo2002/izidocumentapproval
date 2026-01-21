using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/confidentialLevel")]
[ApiController]
public class ConfidentialLevelController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ConfidentialLevelController> _logger;

    public ConfidentialLevelController(IUnitOfWork unitOfWork, ILogger<ConfidentialLevelController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListConfidentialLevel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListConfidentialLevel(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.ConfidentialLevel.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getConfidentialLevelById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetConfidentialLevelById(Guid id)
    {
        var templateApi = await _unitOfWork.ConfidentialLevel.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpPost("insertConfidentialLevel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertConfidentialLevel(ConfidentialLevelDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.ConfidentialLevel.InsertAsync(model, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("updateConfidentialLevel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateConfidentialLevel(ConfidentialLevelDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.ConfidentialLevel.UpdateAsync(model, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deleteConfidentialLevel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteConfidentialLevel(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.ConfidentialLevel.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }
}

