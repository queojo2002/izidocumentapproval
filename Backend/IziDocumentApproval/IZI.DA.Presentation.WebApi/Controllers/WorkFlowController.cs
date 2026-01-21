using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.WorkFlow;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace DPD.HR.Infrastructure.WebApi.Controllers;

[ApiController]
[Route("api/v1/workFlow")]
public class WorkFlowController : Controller
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<WorkFlowController> _logger;



    public WorkFlowController(IUnitOfWork unitOfWork, ILogger<WorkFlowController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }


    [HttpPut("updateStepWorkFlow")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateStepWorkFlow(UpdateStepRequestToHiredMode model)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var result = await _unitOfWork.WorkFlow.UpdateStepWorkFlow(model.AppId, model.ItemId, model.UserIdApprove, model.IsTerminated, model.IsRequestToChange, model.IsAssignment, model.Message, idUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Lỗi : {message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("sendWorkflowOpinion")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SendWorkflowOpinion(SendWorkflowOpinionRequest request)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var result = await _unitOfWork.WorkFlow.SendWorkflowOpinionAsync(request.AppId, request.ItemId, request.Message, idUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Lỗi : {message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("getWorkflowInstancesById")]
    public async Task<IActionResult> GetWorkflowInstancesById(Guid itemId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var templateApi = await _unitOfWork.WorkFlow.GetWorkflowInstancesById(itemId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
    [HttpGet("getListOpinionsByInstanceAndStep")]
    public async Task<IActionResult> GetListOpinionsByInstanceAndStep(Guid idWorkFlowInstance, Guid currentStepId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var templateApi = await _unitOfWork.WorkFlow.GetOpinionsByInstanceAndStepAsync(idWorkFlowInstance, currentStepId, 0, 0);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPut("workflowForward")]
    public async Task<IActionResult> WorkflowForward(UpdateStepRequestToHiredMode model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var templateApi = await _unitOfWork.WorkFlow.WorkflowForward(model.AppId, model.ItemId, model.UserIdApprove, model.Message, idUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }



    [HttpGet("getListWorkflowHistoriesByIdInstance")]
    public async Task<IActionResult> GetListWorkflowHistoriesByIdInstance(int pageNumber, int pageSize, Guid idWorkFlowInstance)
    {
        var templateApi = await _unitOfWork.WorkFlowHistory.GetWorkFlowHistoryByIdInstance(idWorkFlowInstance, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpGet("getListWorkflowHistoriesStepByIdInstance")]
    public async Task<IActionResult> GetListWorkflowHistoriesStepByIdInstance(int pageNumber, int pageSize, Guid idWorkFlowInstance, Guid templateId)
    {
        var templateApi = await _unitOfWork.WorkFlowHistory.GetWorkFlowHistoryStepByIdInstance(idWorkFlowInstance, templateId, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
}