using DPD.HR.Infrastructure.Validation.Models.WorkflowTemplate;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Constans;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace DPD.HR.Infrastructure.WebApi.Controllers;

[ApiController]
[Route("api/v1/workflowTemplate")]
public class WorkflowTemplateController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<WorkflowTemplateController> _logger;

    #endregion

    #region ===[ Constructor ]=================================================================

    public WorkflowTemplateController(IUnitOfWork unitOfWork, ILogger<WorkflowTemplateController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    #endregion

    #region ===[ WorkflowTemplateController ]==============================================

    // GET: api/WorkflowTemplate/getListWorkflowTemplate
    [HttpGet("getListWorkflowTemplate")]
    public async Task<IActionResult> GetListWorkflowTemplate(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.WorkflowTemplate.GetAllAsync(pageNumber, pageSize);

        if (templateApi.ListPayload != null && templateApi.ListPayload.Count() > 0)
        {
            templateApi.ListPayload = templateApi.ListPayload.Where(e => e.Status != StatusConst.WORKFLOWTEMPLATE.HIDDEN).ToArray();
        }

        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // GET: api/WorkflowTemplate/getWorkflowTemplateById
    [HttpGet("getWorkflowTemplateById")]
    public async Task<IActionResult> GetWorkflowTemplateById(Guid idWorkflowTemplate)
    {
        var templateApi = await _unitOfWork.WorkflowTemplate.GetByIdAsync(idWorkflowTemplate);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }



    // HttpPut: api/WorkflowTemplate/updateWorkflowTemplate
    [HttpPut("updateWorkflowTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateWorkflowTemplate(WorkflowTemplateModel workflowTemplateModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var workflowTemplateDto = workflowTemplateModel.Adapt<WorkflowTemplateDTO>();

        workflowTemplateDto.WorkflowCode = HelperUtilities.GenerateSqlTableName(workflowTemplateDto.WorkflowName.Trim().ToLower(), "WORKFLOW_");

        string codeWorkflow = workflowTemplateDto.WorkflowCode.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(workflowTemplateDto.WorkflowName))
        {
            return Ok(new TemplateApi<WorkflowTemplateModel>(null, null, "Tên quy trình không hợp lệ.", false, 0, 0, 0, 0));
        }

        var existingWorkflows = await _unitOfWork.WorkflowTemplate.GetAllAsync(0, 0);

        var listWorkflows = existingWorkflows.ListPayload?.ToList() ?? new List<WorkflowTemplateDTO>();

        // Kiểm tra trùng mã code
        if (listWorkflows.Any(x => x.WorkflowCode?.Trim().ToLower() == codeWorkflow))
        {
            return Ok(new TemplateApi<WorkflowTemplateModel>(null, null, "Vui lòng nhập Tên quy trình khác!", false, 0, 0, 0, 0));
        }

        // Kiểm tra trùng tên
        if (listWorkflows.Any(x => x.Id != workflowTemplateDto.Id &&
                           x.WorkflowName?.Trim().ToLower() == workflowTemplateDto.WorkflowName.Trim().ToLower()))
        {
            return Ok(new TemplateApi<WorkflowTemplateModel>(null, null, "Tên quy trình đã tồn tại. Vui lòng nhập tên khác!", false, 0, 0, 0, 0));
        }

        var result = await _unitOfWork.WorkflowTemplate.UpdateAsync(workflowTemplateDto, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpPost: /api/WorkflowTemplate/insertWorkflowTemplate
    [HttpPost("insertWorkflowTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertWorkflowTemplate(WorkflowTemplateModel workflowTemplateModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var workflowTemplateDto = workflowTemplateModel.Adapt<WorkflowTemplateDTO>();

        workflowTemplateDto.Id = Guid.NewGuid();
        workflowTemplateDto.Status = 0;
        workflowTemplateDto.WorkflowCode = HelperUtilities.GenerateSqlTableName(workflowTemplateDto.WorkflowName.Trim().ToLower(), "WORKFLOW_");

        string codeWorkflow = workflowTemplateDto.WorkflowCode.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(workflowTemplateDto.WorkflowName))
        {
            return Ok(new TemplateApi<WorkflowTemplateModel>(null, null, "Tên quy trình không hợp lệ.", false, 0, 0, 0, 0));
        }

        var existingWorkflows = await _unitOfWork.WorkflowTemplate.GetAllAsync(0, 0);

        var listWorkflows = existingWorkflows.ListPayload?.ToList() ?? new List<WorkflowTemplateDTO>();

        // Kiểm tra trùng mã code
        if (listWorkflows.Any(x => x.WorkflowCode?.Trim().ToLower() == codeWorkflow))
        {
            return Ok(new TemplateApi<WorkflowTemplateModel>(null, null, "Vui lòng nhập Tên quy trình khác!", false, 0, 0, 0, 0));
        }

        // Kiểm tra trùng tên
        if (listWorkflows.Any(x => x.WorkflowName?.Trim().ToLower() == workflowTemplateDto.WorkflowName.Trim().ToLower()))
        {
            return Ok(new TemplateApi<WorkflowTemplateModel>(null, null, "Tên quy trình đã tồn tại. Vui lòng nhập tên khác!", false, 0, 0, 0, 0));
        }


        var result = await _unitOfWork.WorkflowTemplate.InsertAsync(workflowTemplateDto, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpDelete: /api/WorkflowTemplate/deleteWorkflowTemplate
    [HttpDelete("deleteWorkflowTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteWorkflowTemplate(List<Guid> idWorkflowTemplate)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.WorkflowTemplate.RemoveListAsync(idWorkflowTemplate, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    #endregion
}