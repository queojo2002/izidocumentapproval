using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Role;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[ApiController]
[Route("api/v1/role")]
public class RoleController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RoleController> _logger;

    #endregion

    #region ===[ Constructor ]=================================================================

    public RoleController(IUnitOfWork unitOfWork, ILogger<RoleController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    #endregion

    #region ===[ RoleController ]=================================================================

    // GET: api/Role/getListRole
    [HttpGet("getListRole")]
    public async Task<IActionResult> GetListRole(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.Role.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // GET: api/Role/getRoleAndNavigationByIdRole
    [HttpGet("getRoleAndNavigationByIdRole")]
    public async Task<IActionResult> GetRoleAndNavigationByIdRole(Guid idRole)
    {
        var templateApi = await _unitOfWork.Role.GetRoleAndNavigation(idRole);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // HttpPost: /api/Role/insertRoleAndNavigation
    [HttpPost("insertRoleAndNavigation")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertRoleAndNavigation(RoleAndNavigationModel roleAndNavigationModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var RoleDTO = roleAndNavigationModel.Adapt<RoleDTO>();

        if (RoleDTO.RoleName.Trim() == "")
        {
            return Ok(new TemplateApi<RoleAndNavigationModel>(null, null, "Tên không được bỏ trống !", false, 0, 0, 0, 0));
        }
        RoleDTO.Id = Guid.NewGuid();
        RoleDTO.Status = 0;
        RoleDTO.IsDeleted = false;
        RoleDTO.IsAdmin = false;
        RoleDTO.RoleCode = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString();

        var existing = await _unitOfWork.Role.GetAllAsync(0, 0);

        var listMenus = existing.ListPayload?.ToList() ?? new List<RoleDTO>();

        // Kiểm tra trùng mã code
        if (listMenus.Any(x => x.RoleName?.Trim().ToLower() == RoleDTO.RoleName.Trim().ToLower()))
        {
            return Ok(new TemplateApi<RoleAndNavigationModel>(null, null, "Tên quyền đã tồn tại. Vui lòng nhập tên khác!", false, 0, 0, 0, 0));
        }

        var result = await _unitOfWork.Role.InsertRoleAndNavigationRole(RoleDTO,
            roleAndNavigationModel.listIdNavigation!, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpPut: api/Role/updateRoleAndNavigation
    [HttpPut("updateRoleAndNavigation")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateRoleAndNavigation(RoleAndNavigationModel roleAndNavigationModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var RoleDTO = roleAndNavigationModel.Adapt<RoleDTO>();
        if (RoleDTO.RoleName.Trim() == "")
        {
            return Ok(new TemplateApi<RoleAndNavigationModel>(null, null, "Tên không được bỏ trống !", false, 0, 0, 0, 0));
        }
        var existing = await _unitOfWork.Role.GetAllAsync(0, 0);

        var listMenus = existing.ListPayload?.ToList() ?? new List<RoleDTO>();
        if (existing.ListPayload != null &&
                existing.ListPayload.Any(x => x.Id != RoleDTO.Id &&
                                                   !string.IsNullOrEmpty(x.RoleCode) &&
                                                   x.RoleCode.Trim().ToLower() == RoleDTO.RoleCode.Trim().ToLower()))
        {
            return Ok(new TemplateApi<RoleAndNavigationModel>(null, null, "Vui lòng nhập Tên khác!", false, 0, 0, 0, 0));
        }

        if (existing.ListPayload != null &&
            existing.ListPayload.Any(x => x.Id != RoleDTO.Id &&
                                               !string.IsNullOrEmpty(x.RoleName) &&
                                               x.RoleName.Trim().ToLower() == RoleDTO.RoleName.Trim().ToLower()))
        {
            return Ok(new TemplateApi<RoleAndNavigationModel>(null, null, "Vui lòng nhập Tên khác!", false, 0, 0, 0, 0));
        }
        var result = await _unitOfWork.Role.UpdateRoleAndNavigationRole(RoleDTO,
            roleAndNavigationModel.listIdNavigation!, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpDelete: /api/Role/deleteRoleAndNavigation
    [HttpDelete("deleteRoleAndNavigation")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteRoleAndNavigation(List<Guid> idRole)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Role.DeleteRoleAndNavigationRole(idRole, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    #endregion
}