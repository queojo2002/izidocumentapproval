using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.AppFieldSection;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[Route("api/v1/appFieldSections")]
[ApiController]
public class AppFieldSectionController : ControllerBase
{
    private readonly ILogger<FieldController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public AppFieldSectionController(IUnitOfWork unitOfWork, ILogger<FieldController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListAppFieldSection")]
    public async Task<IActionResult> GetListAppFieldSection(int pageNumber, int pageSize)
    {
        var data = await _unitOfWork.AppFieldSection.GetAllAsync(pageNumber, pageSize);

        return Ok(data);
    }

    [HttpGet("getListAppFieldSectionByAppId")]
    public async Task<IActionResult> GetListAppFieldSectionByAppId(Guid appId)
    {
        var data = await _unitOfWork.AppFieldSection.GetAllByAppId(appId);

        return Ok(data);
    }

    [HttpPost("insertAppFieldSection")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertAppFieldSection(AppFieldSectionModel model)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var appFieldSectionDTO = model.Adapt<AppFieldSectionDTO>();

            appFieldSectionDTO.Id = Guid.NewGuid();
            appFieldSectionDTO.CreatedAt = DateTime.Now;
            appFieldSectionDTO.UpdatedAt = DateTime.Now;

            var result = await _unitOfWork.AppFieldSection.InsertAsync(appFieldSectionDTO, idUserCurrent, nameUserCurrent);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogInformation("Có lỗi khi gọi API InsertAppFieldSection : {message}", ex.Message);

            return Ok(new TemplateApi<AppFieldSectionDTO>(null, null, "Có lỗi khi thêm mới dữ liệu.", false, 0, 0, 0, 0));
        }
    }

    [HttpPut("updateAppFieldSection")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateAppFieldSection(AppFieldSectionModel model)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var appFieldSectionDTO = model.Adapt<AppFieldSectionDTO>();

            var result = await _unitOfWork.AppFieldSection.UpdateAsync(appFieldSectionDTO, idUserCurrent, nameUserCurrent);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogInformation("Có lỗi khi gọi API UpdateAppFieldSection : {message}", ex.Message);

            return Ok(new TemplateApi<AppFieldSectionDTO>(null, null, "Có lỗi khi cập nhật dữ liệu.", false, 0, 0, 0, 0));
        }
    }

    [HttpDelete("deleteAppFieldSection")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteAppFieldSection(List<Guid> ids)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var result = await _unitOfWork.AppFieldSection.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogInformation("Có lỗi khi gọi API DeleteAppFieldSection : {message}", ex.Message);

            return Ok(new TemplateApi<AppFieldSectionDTO>(null, null, "Có lỗi khi xóa dữ liệu.", false, 0, 0, 0, 0));
        }
    }

    /*[HttpGet("{sectionId}/fields")]
    public async Task<IActionResult> GetFieldsBySection(Guid sectionId)
    {
        var data = await _sectionRepo.GetFieldsBySectionIdAsync(sectionId);
        return Ok(new { listPayload = data });
    }

    [HttpGet("with-fields")]
    public async Task<IActionResult> GetSectionsWithFields([FromQuery] Guid appId)
    {
        var data = await _sectionRepo.GetSectionsWithFieldsByAppIdAsync(appId);
        return Ok(new { listPayload = data });
    }*/
}

/*[Route("api/v1/app-field-section-fields")]
[ApiController]
public class AppFieldSectionFieldController : ControllerBase
{
    private readonly IAppFieldSectionFieldRepository _repo;
    public AppFieldSectionFieldController(IAppFieldSectionFieldRepository repo) { _repo = repo; }

    [HttpPut("/api/v1/app-field-section-fields/{sectionId}/fields")]
    public async Task<IActionResult> UpdateFieldsInSection(Guid sectionId, [FromBody] List<Guid> fieldIds)
    {
        try
        {
            await _repo.UpdateFieldsInSectionAsync(sectionId, fieldIds);
            return Ok(new { success = true, message = "Cập nhật trường cho phần thành công!" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }
}*/

