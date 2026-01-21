using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.AppDataLinkMapping;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[ApiController]
[Route("api/v1/appDataLinkMapping")]
public class AppDataLinkMappingController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AppDataLinkMappingController> _logger;

    public AppDataLinkMappingController(IUnitOfWork unitOfWork, ILogger<AppDataLinkMappingController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListAppDataLinkMapping")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAppDataLinkMapping([FromQuery] int pageNumber = 0, [FromQuery] int pageSize = 0)
    {
        var result = await _unitOfWork.AppDataLinkMapping.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Lấy danh sách AppDataLinkMapping: {message}", result.Message);
        return Ok(result);
    }

    [HttpGet("getAppDataLinkMappingById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetAppDataLinkMappingById(Guid appDataLinkMappingId)
    {
        var result = await _unitOfWork.AppDataLinkMapping.GetByIdAsync(appDataLinkMappingId);
        _logger.LogInformation("Lấy AppDataLinkMapping theo ID: {message}", result.Message);
        return Ok(result);
    }

    [HttpGet("getLinkMappingByConfigAndTarget")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetLinkMappingByConfigAndTarget(Guid appDataLinkConfigId, Guid appFieldTargetId)
    {
        var result = await _unitOfWork.AppDataLinkMapping.GetLinkMappingByConfigAndTarget(appDataLinkConfigId, appFieldTargetId);

        if (result.Payload == null)
        {
            return Ok(new TemplateApi<AppDataLinkMappingDTO>(new AppDataLinkMappingDTO(), null, "Không có dữ liệu.", true, 0, 0, 0, 0));
        }

        _logger.LogInformation("Lấy AppDataLinkMapping theo ID: {message}", result.Message);
        return Ok(result);
    }

    [HttpPost("insertAppDataLinkMapping")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertAppDataLinkMapping(AppDataLinkMappingModel model)
    {
        try
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            AppDataLinkMappingDTO appDataLinkMappingDTO = model.Adapt<AppDataLinkMappingDTO>();
            appDataLinkMappingDTO.Id = Guid.NewGuid();
            appDataLinkMappingDTO.UpdatedAt = DateTime.Now;
            appDataLinkMappingDTO.CreatedDate = DateTime.Now;
            appDataLinkMappingDTO.CreatedBy = idUserCurrent;

            if (!model.AppFieldSourceId.HasValue)
            {
                var result = await _unitOfWork.AppDataLinkMapping.DeleteByConfigAndSource(appDataLinkMappingDTO.AppDataLinkConfigId, appDataLinkMappingDTO.AppFieldTargetId);

                _logger.LogInformation("Thêm mới AppDataLinkMapping: {message}", result.Message);

                return Ok(result);
            }
            else
            {
                var result = await _unitOfWork.AppDataLinkMapping.InsertAsync(appDataLinkMappingDTO, idUserCurrent, nameUserCurrent);

                _logger.LogInformation("Thêm mới AppDataLinkMapping: {message}", result.Message);

                return Ok(result);
            }


        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi thêm mới AppDataLinkMapping");
            return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
        }
    }

    [HttpPut("updateAppDataLinkMapping")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateAppDataLinkConfig(AppDataLinkMappingModel model)
    {
        var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
        var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

        AppDataLinkMappingDTO appDataLinkMappingDTO = model.Adapt<AppDataLinkMappingDTO>();

        appDataLinkMappingDTO.UpdatedAt = DateTime.Now;

        var result = await _unitOfWork.AppDataLinkMapping.UpdateAsync(appDataLinkMappingDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Cập nhật AppDataLinkMapping: {message}", result.Message);

        return Ok(result);
    }


    [HttpDelete("deleteAppDataLinkMapping")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteAppDataLinkConfig(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.AppDataLinkMapping.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }
}

