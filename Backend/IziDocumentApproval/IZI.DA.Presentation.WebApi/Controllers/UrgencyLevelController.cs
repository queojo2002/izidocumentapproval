using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/urgencyLevel")]
[ApiController]
public class UrgencyLevelController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UrgencyLevelController> _logger;

    public UrgencyLevelController(IUnitOfWork unitOfWork, ILogger<UrgencyLevelController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListUrgencyLevel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListUrgencyLevel(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.UrgencyLevel.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getUrgencyLevelById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetUrgencyLevelById(Guid id)
    {
        var templateApi = await _unitOfWork.UrgencyLevel.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpPost("insertUrgencyLevel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertUrgencyLevel(UrgencyLevelDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.UrgencyLevel.InsertAsync(model, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("updateUrgencyLevel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateUrgencyLevel(UrgencyLevelDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.UrgencyLevel.UpdateAsync(model, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deleteUrgencyLevel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteUrgencyLevel(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.UrgencyLevel.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }


}

