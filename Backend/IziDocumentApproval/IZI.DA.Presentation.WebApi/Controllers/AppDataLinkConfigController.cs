using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.AppDataLinkConfig;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[ApiController]
[Route("api/v1/appDataLinkConfig")]
public class AppDataLinkConfigController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AppDataLinkConfigController> _logger;

    public AppDataLinkConfigController(IUnitOfWork unitOfWork, ILogger<AppDataLinkConfigController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListAppDataLinkConfig")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAppDataLinkConfig([FromQuery] int pageNumber = 0, [FromQuery] int pageSize = 0)
    {
        var result = await _unitOfWork.AppDataLinkConfig.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Lấy danh sách AppDataLinkConfig: {message}", result.Message);
        return Ok(result);
    }

    [HttpGet("getListAppDataLinkConfigBySourceAppId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAppDataLinkConfigBySourceAppId(Guid sourceAppId)
    {
        var result = await _unitOfWork.AppDataLinkConfig.GetListAppDataLinkConfigBySourceAppId(sourceAppId);
        _logger.LogInformation("Lấy danh sách AppDataLinkConfig: {message}", result.Message);
        return Ok(result);
    }

    [HttpGet("getAppDataLinkConfigById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetAppDataLinkConfigById(Guid appDataLinkConfigId)
    {
        var result = await _unitOfWork.AppDataLinkConfig.GetByIdAsync(appDataLinkConfigId);
        _logger.LogInformation("Lấy AppDataLinkConfig theo ID: {message}", result.Message);
        return Ok(result);
    }

    [HttpPost("insertAppDataLinkConfig")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertAppDataLinkConfig(AppDataLinkConfigModel model)
    {
        try
        {
            // Lấy thông tin user từ context nếu có
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            AppDataLinkConfigDTO appDataLinkConfigDTO = model.Adapt<AppDataLinkConfigDTO>();
            appDataLinkConfigDTO.Id = Guid.NewGuid();
            appDataLinkConfigDTO.UpdatedAt = DateTime.Now;
            appDataLinkConfigDTO.CreatedDate = DateTime.Now;
            appDataLinkConfigDTO.CreatedBy = idUserCurrent;

            var result = await _unitOfWork.AppDataLinkConfig.InsertAsync(appDataLinkConfigDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thêm mới AppDataLinkConfig: {message}", result.Message);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi thêm mới AppDataLinkConfig");
            return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
        }
    }

    [HttpPut("updateAppDataLinkConfig")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateAppDataLinkConfig(AppDataLinkConfigModel model)
    {
        var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
        var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

        AppDataLinkConfigDTO appDataLinkConfigDTO = model.Adapt<AppDataLinkConfigDTO>();

        appDataLinkConfigDTO.UpdatedAt = DateTime.Now;

        var result = await _unitOfWork.AppDataLinkConfig.UpdateAsync(appDataLinkConfigDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Cập nhật AppDataLinkConfig: {message}", result.Message);

        return Ok(result);
    }


    [HttpDelete("deleteAppDataLinkConfig")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteAppDataLinkConfig(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.AppDataLinkConfig.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }

}

