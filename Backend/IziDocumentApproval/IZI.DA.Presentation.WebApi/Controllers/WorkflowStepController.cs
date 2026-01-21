using DPD.HR.Infrastructure.Validation.Models.WorkflowStep;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace DPD.HR.Infrastructure.WebApi.Controllers;

[ApiController]
[Route("api/v1/workflowStep")]
public class WorkflowStepController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<WorkflowStepController> _logger;

    #endregion

    #region ===[ Constructor ]=================================================================

    public WorkflowStepController(IUnitOfWork unitOfWork, ILogger<WorkflowStepController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    #endregion

    #region ===[ WorkflowStepController ]==============================================


    // GET: api/WorkflowStep/getListWorkflowStepByIdTemplate
    [HttpGet("getListWorkflowStepByIdTemplate")]
    public async Task<IActionResult> GetListWorkflowStepByIdTemplate(int pageNumber, int pageSize, Guid idTemplate)
    {
        var templateApi = await _unitOfWork.WorkflowStep.GetAllByIdTemplate(pageNumber, pageSize, idTemplate);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
    [HttpGet("getListWorkflowStep")]
    public async Task<IActionResult> GetListWorkflowStep(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.WorkflowStep.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
    // GET: api/WorkflowStep/getWorkflowStepById
    [HttpGet("getWorkflowStepById")]
    public async Task<IActionResult> GetWorkflowStepById(Guid idWorkflowStep)
    {
        var templateApi = await _unitOfWork.WorkflowStep.GetByIdAsync(idWorkflowStep);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // HttpPost: /api/WorkflowStep/insertWorkflowStep
    [HttpPost("insertWorkflowStep")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertWorkflowStep(WorkflowStepModel workflowStepModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var workflowStepDto = workflowStepModel.Adapt<WorkflowStepDTO>();

        workflowStepDto.Id = Guid.NewGuid();

        var result = await _unitOfWork.WorkflowStep.InsertAsync(workflowStepDto, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpPut: api/WorkflowStep/updateWorkflowStep
    [HttpPut("updateWorkflowStep")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateWorkflowStep(WorkflowStepModel workflowStepModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var workflowStepDto = workflowStepModel.Adapt<WorkflowStepDTO>();


        var result = await _unitOfWork.WorkflowStep.UpdateAsync(workflowStepDto, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("updateOrderWorkflowStep")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateOrderWorkflowStep(List<WorkflowStepModel> models)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var workflowStepDtos = models.Select(model =>
        {
            var dto = model.Adapt<WorkflowStepDTO>();
            return dto;
        }).ToList();


        var result = await _unitOfWork.WorkflowStep.UpdateOrderAsync(workflowStepDtos, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpDelete: /api/WorkflowStep/deleteWorkflowStep
    [HttpDelete("deleteWorkflowStep")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteWorkflowStep(List<Guid> idWorkflowStep)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.WorkflowStep.RemoveListAsync(idWorkflowStep, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    #endregion
}