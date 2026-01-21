using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.AppFieldSectionField;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/appFieldSectionField")]
[ApiController]
public class AppFieldSectionFieldController : Controller
{
    private readonly ILogger<FieldController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public AppFieldSectionFieldController(IUnitOfWork unitOfWork, ILogger<FieldController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListAppFieldSectionFieldByAppFieldSectionId")]
    public async Task<IActionResult> GetListAppFieldSectionFieldByAppFieldSectionId(Guid appFieldSectionId)
    {
        var data = await _unitOfWork.AppFieldSectionField.GetAllByAppFieldSectionId(appFieldSectionId);

        return Ok(data);
    }

    [HttpGet("getListAppFieldSectionFieldUsed")]
    public async Task<IActionResult> GetListAppFieldSectionFieldUsed(Guid appFieldSectionId)
    {
        var data = await _unitOfWork.AppFieldSectionField.GetAllAppFieldSectionFieldUsed(appFieldSectionId);

        return Ok(data);
    }

    [HttpGet("getListAppFieldSectionFieldUnused")]
    public async Task<IActionResult> GetAllAppFieldSectionFieldUnused(Guid appFieldSectionId, Guid appId)
    {
        var data = await _unitOfWork.AppFieldSectionField.GetAllAppFieldSectionFieldUnused(appId);

        return Ok(data);
    }

    [HttpPut("updateAppFieldSectionField")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateAppFieldSectionField(AppFieldSectionFieldRequestModel model)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var result = await _unitOfWork.AppFieldSectionField.UpdateFieldsInSectionAsync(model.AppFieldSectionId, model.AppFieldIds!);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogInformation("Có lỗi khi gọi API UpdateAppFieldSection : {message}", ex.Message);

            return Ok(new TemplateApi<AppFieldSectionDTO>(null, null, "Có lỗi khi cập nhật dữ liệu.", false, 0, 0, 0, 0));
        }
    }

    [HttpPut("updateSortAppFieldSectionField")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateSortAppFieldSectionField(AppFieldSectionFieldRequestUpdateSort model)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var result = await _unitOfWork.AppFieldSectionField.UpdateSort(model.AppFieldSectionFieldId, model.Sort);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogInformation("Có lỗi khi gọi API UpdateSortAppFieldSectionField : {message}", ex.Message);

            return Ok(new TemplateApi<AppFieldSectionDTO>(null, null, "Có lỗi khi cập nhật dữ liệu.", false, 0, 0, 0, 0));
        }
    }


    [HttpDelete("removeFieldsInSection")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> RemoveFieldsInSection(AppFieldSectionFieldRequestModel model)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var result = await _unitOfWork.AppFieldSectionField.RemoveFieldsInSectionAsync(model.AppFieldSectionId, model.AppFieldIds!);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogInformation("Có lỗi khi gọi API UpdateAppFieldSection : {message}", ex.Message);

            return Ok(new TemplateApi<AppFieldSectionDTO>(null, null, "Có lỗi khi xóa dữ liệu.", false, 0, 0, 0, 0));
        }
    }
}

