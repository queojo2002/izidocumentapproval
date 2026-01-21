using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Analyst;
using IZI.DA.Presentation.WebApi.Controllers;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.Controllers;

[ApiController]
[Route("api/v1/analyst")]
public class AnalystController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AppController> _logger;

    public AnalystController(IUnitOfWork unitOfWork, ILogger<AppController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListAnalyst")]
    public async Task<IActionResult> GetListAnalyst(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.Analyst.GetAllAsync(pageNumber, pageSize);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpGet("getAnalystById")]
    public async Task<IActionResult> GetAnalystById(Guid idAnalyst)
    {
        var templateApi = await _unitOfWork.Analyst.GetByIdAsync(idAnalyst);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpPost("insertAnalyst")]
    public async Task<IActionResult> InsertAnalyst(AnalystModel model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var analystDto = model.Adapt<AnalystDTO>();

        analystDto.Id = Guid.NewGuid();
        analystDto.CreatedBy = idUserCurrent;
        analystDto.UpdatedBy = idUserCurrent;
        analystDto.CreatedDate = DateTime.Now;
        analystDto.UpdatedAt = DateTime.Now;

        if (string.IsNullOrEmpty(analystDto.AnalystName) || string.IsNullOrWhiteSpace(analystDto.AnalystName))
        {
            return Ok(new TemplateApi<AnalystModel>(null, null, "Tên báo cáo không hợp lệ.", false, 0, 0, 0, 0));
        }


        var analysts = await _unitOfWork.Analyst.GetAllAsync(0, 0);

        if (analysts.ListPayload != null &&
            analysts.ListPayload.Any(e => (!string.IsNullOrEmpty(e.AnalystName) && !string.IsNullOrEmpty(e.AnalystName)) && e.AnalystName.Trim().ToLower() == analystDto.AnalystName.Trim().ToLower()))
        {
            return Ok(new TemplateApi<AnalystModel>(null, null, "Tên báo cáo này đã tồn tại.", false, 0, 0, 0, 0));
        }
        else if (analysts.ListPayload != null &&
                 analysts.ListPayload.Any(e => e.AppId == analystDto.AppId && e.Type == analystDto.Type))
        {
            return Ok(new TemplateApi<AnalystModel>(null, null, "Loại báo cáo này đã tồn tại trong ứng dụng.", false, 0, 0, 0, 0));
        }

        analystDto.AnalystCode = HelperUtilities.GenerateSqlTableName(analystDto.AnalystName, "ANALYST_");

        var templateApi = await _unitOfWork.Analyst.InsertAsync(analystDto, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpPut("updateAnalyst")]
    public async Task<IActionResult> UpdateAnalyst(AnalystModel model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var analystDto = model.Adapt<AnalystDTO>();

        analystDto.UpdatedBy = idUserCurrent;
        analystDto.UpdatedAt = DateTime.Now;

        if (string.IsNullOrEmpty(analystDto.AnalystName) || string.IsNullOrWhiteSpace(analystDto.AnalystName))
        {
            return Ok(new TemplateApi<AnalystModel>(null, null, "Tên báo cáo không hợp lệ.", false, 0, 0, 0, 0));
        }

        var analysts = await _unitOfWork.Analyst.GetAllAsync(0, 0);


        if (analysts.ListPayload != null &&
            analysts.ListPayload.Any(e => e.Id != analystDto.Id && (!string.IsNullOrEmpty(e.AnalystName) && !string.IsNullOrEmpty(e.AnalystName)) && e.AnalystName.Trim().ToLower() == analystDto.AnalystName.Trim().ToLower()))
        {
            return Ok(new TemplateApi<AnalystModel>(null, null, "Tên báo cáo này đã tồn tại.", false, 0, 0, 0, 0));
        }
        else if (analysts.ListPayload != null &&
                 analysts.ListPayload.Any(e => e.Id != analystDto.Id && e.AppId == analystDto.AppId && e.Type == analystDto.Type))
        {
            return Ok(new TemplateApi<AnalystModel>(null, null, "Loại báo cáo này đã tồn tại trong ứng dụng.", false, 0, 0, 0, 0));
        }

        analystDto.AnalystCode = HelperUtilities.GenerateSqlTableName(analystDto.AnalystName, "ANALYST_");

        var result = await _unitOfWork.Analyst.UpdateAsync(analystDto, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deleteAnalyst")]
    public async Task<IActionResult> DeleteAnalyst(List<Guid> idsAnalyst)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Analyst.RemoveListAsync(idsAnalyst, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }
}