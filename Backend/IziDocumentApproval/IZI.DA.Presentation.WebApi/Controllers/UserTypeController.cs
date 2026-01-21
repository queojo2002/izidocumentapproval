using DPD.HR.Infrastructure.Validation.Models.UserType;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[ApiController]
[Route("api/v1/userType")]
public class UserTypeController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UserTypeController> _logger;

    #endregion

    #region ===[ Constructor ]=================================================================

    public UserTypeController(IUnitOfWork unitOfWork, ILogger<UserTypeController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    #endregion

    #region ===[ UserTypeController ]=================================================================

    // GET: api/UserType/getListUserType
    [HttpGet("getListUserType")]
    public async Task<IActionResult> GetListUserType(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.UserType.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // GET: api/UserType/getUserTypeById
    [HttpGet("getUserTypeById")]
    public async Task<IActionResult> GetUserTypeById(Guid idUserType)
    {
        var templateApi = await _unitOfWork.UserType.GetByIdAsync(idUserType);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
    // GET: api/UserType/GetUserTypeByUnitId
    [HttpGet("GetUserTypeByUnitId")]
    public async Task<IActionResult> GetUserTypeByUnitId(Guid unitId, int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.UserType.GetUserTypeByUnitId(unitId, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
    // HttpPost: /api/UserType/insertUserType
    [HttpPost("insertUserType")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertUserType(UserTypeModel userTypeModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var idUnit = (Guid)Request.HttpContext.Items["UnitId"]!;
        var UserTypeDTO = userTypeModel.Adapt<UserTypeDTO>();

        if (UserTypeDTO.TypeName.Trim() == "")
        {
            return Ok(new TemplateApi<UserTypeDTO>(null, null, "Tên chức vụ, chức danh không được bỏ trống !", false, 0, 0, 0, 0));
        }

        UserTypeDTO.Id = Guid.NewGuid();
        UserTypeDTO.CreatedDate = DateTime.Now;
        UserTypeDTO.Status = 0;
        UserTypeDTO.CreateBy = idUserCurrent;
        UserTypeDTO.TypeCode = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString();
        UserTypeDTO.UnitId = idUnit;
        UserTypeDTO.TypeName = UserTypeDTO.TypeName.Trim();

        var getUserType = await _unitOfWork.UserType.GetAllAsync(0, 0);

        if (getUserType.ListPayload != null && getUserType.ListPayload.Length > 0)
        {
            if (getUserType.ListPayload.Any(x => x.TypeName.Trim().ToLower() == UserTypeDTO.TypeName.Trim().ToLower()))
            {
                return Ok(new TemplateApi<UserTypeDTO>(null, null, "Tên loại người dùng đã tồn tại", false, 0, 0, 0, 0));
            }
        }

        var result = await _unitOfWork.UserType.InsertAsync(UserTypeDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpPut: api/UserType/updateUserType
    [HttpPut("updateUserType")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateUserType(UserTypeModel userTypeModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var UserTypeDTO = userTypeModel.Adapt<UserTypeDTO>();

        if (UserTypeDTO.TypeName.Trim() == "")
        {
            return Ok(new TemplateApi<UserTypeDTO>(null, null, "Tên chức vụ, chức danh không được bỏ trống !", false, 0, 0, 0, 0));
        }

        var tmp = await _unitOfWork.User.GetAllAsync(0, 0);

        var listUserTypeId = tmp?.ListPayload?
            .Where(x => !x.IsLocked && !x.IsDeleted)
            .Select(x => x.UserTypeId)
            .ToHashSet() ?? new HashSet<Guid>();

        // Kiểm tra nhanh với HashSet
        /*if (listUserTypeId.Contains(UserTypeDTO.Id))
        {
            return Ok(new TemplateApi<UserTypeDTO>(null, null, "Chức vụ này đã phát sinh trên 1 số người dùng, không thể chỉnh sửa!", false, 0, 0, 0, 0));
        }
*/

        var getUserType = await _unitOfWork.UserType.GetByIdAsync(UserTypeDTO.Id);

        if (getUserType.Payload == null)
        {
            return Ok(new TemplateApi<UserTypeDTO>(null, null, "Loại người dùng này không tồn tại", false, 0, 0, 0, 0));
        }

        var getUserTypeList = await _unitOfWork.UserType.GetAllAsync(0, 0);

        if (getUserTypeList.ListPayload != null && getUserTypeList.ListPayload.Length > 0)
        {
            if (getUserTypeList.ListPayload.Any(x => x.TypeName.Trim().ToLower() == UserTypeDTO.TypeName.Trim().ToLower() && x.Id != UserTypeDTO.Id))
            {
                return Ok(new TemplateApi<UserTypeDTO>(null, null, "Tên loại người dùng đã tồn tại", false, 0, 0, 0, 0));
            }
        }


        var result = await _unitOfWork.UserType.UpdateAsync(UserTypeDTO, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpDelete: /api/UserType/deleteUserType
    [HttpDelete("deleteUserType")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteUserType(List<Guid> idUserType)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var userTypeId = (Guid)Request.HttpContext.Items["UserTypeId"]!;

        var userType = await _unitOfWork.UserType.GetByIdAsync(userTypeId);


        var tmp = await _unitOfWork.User.GetAllAsync(0, 0);

        var listUserTypeId = tmp?.ListPayload?
            .Where(x => !x.IsLocked && !x.IsDeleted)
            .Select(x => x.UserTypeId)
            .ToHashSet() ?? new HashSet<Guid>();

        if (idUserType.Any(listUserTypeId.Contains))
        {
            return Ok(new TemplateApi<UserTypeDTO>(null, null, "Chức vụ này đã phát sinh trên 1 số người dùng, không thể xóa!", false, 0, 0, 0, 0));
        }

        var result = await _unitOfWork.UserType.RemoveListAsync(idUserType, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    #endregion
}