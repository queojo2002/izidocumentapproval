using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[ApiController]
[Route("api/v1/workflowApp")]
public class WorkflowAppController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UserController> _logger;

    public WorkflowAppController(IUnitOfWork unitOfWork, ILogger<UserController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpPost("insertWorkflowApp")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertWorkflowApp(WorkflowAppDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.App.InsertWorkflowApp(model, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpGet("getWorkflowAppByAppId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetWorkFlowAppByAppId(Guid appId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.App.GetWorkFlowAppByAppId(appId);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getValidApprovers")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetValidApprovers(Guid itemId, Guid appId)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var datas = await _unitOfWork.WorkFlow.GetValidApproversAsync(itemId, appId, idUserCurrent);

            return Ok(datas);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }




}

