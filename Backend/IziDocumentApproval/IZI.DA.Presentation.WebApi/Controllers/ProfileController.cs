using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Profile;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/profile")]
    public class ProfileController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProfileController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public ProfileController(IUnitOfWork unitOfWork, ILogger<ProfileController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListProfile")]
        public async Task<IActionResult> GetListProfile(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.Profile.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertProfile")]
        public async Task<IActionResult> InsertProfile(ProfileModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var ProfileDTO = model.Adapt<ProfileDTO>();
                ProfileDTO.Created = DateTime.Now;
                ProfileDTO.CreatedByFullName = nameUserCurrent;


                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Ok(new TemplateApi<ProfileDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }
                var existingProfile = await _unitOfWork.Profile.GetAllAsync(0, 0);

                if (existingProfile.ListPayload != null &&
                    existingProfile.ListPayload.Any(x => !string.IsNullOrEmpty(x.Code) && x.Code.Trim().ToLower() == ProfileDTO.Code))
                {
                    return Ok(new TemplateApi<ProfileDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                }

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.Profile.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<ProfileDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.Profile.InsertAsync(ProfileDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới Profile: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới Profile");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateProfile/{id}")]
        public async Task<IActionResult> UpdateProfile(Guid id, ProfileModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return Ok(new TemplateApi<ProfileDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingProfile = await _unitOfWork.AppField.GetAllAppFieldByProfileIdAsync(id);
            //bool isProfileUsed = false;
            //if (appFieldsUsingProfile.ListPayload != null)
            //{
            //    isProfileUsed = appFieldsUsingProfile.ListPayload.Any(x => x.ProfileId == id);
            //}

            //var ProfileInfo = await _unitOfWork.Profile.GetByIdAsync(id);
            //var currentProfile = ProfileInfo.Payload;

            //if (isProfileUsed && currentProfile != null)
            //{
            //    if (model.Name != currentProfile.Name)
            //    {
            //        return Ok(new TemplateApi<ProfileDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<ProfileDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.Profile.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<ProfileDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            model.Code = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower());
            string Code = model.Code.Trim().ToLower();

            var existingProfile = await _unitOfWork.Profile.GetAllAsync(0, 0);
            if (existingProfile.ListPayload != null &&
                existingProfile.ListPayload.Any(x => !string.IsNullOrEmpty(x.Code) && x.Code.Trim().ToLower() == Code && x.Id != id))
            {
                return Ok(new TemplateApi<ProfileDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            var ProfileDTO = model.Adapt<ProfileDTO>();
            ProfileDTO.Modified = DateTime.Now;
            ProfileDTO.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.Profile.UpdateAsync(ProfileDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật Profile: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteProfile")]
        public async Task<IActionResult> DeleteProfile([FromBody] List<Guid> idsProfile)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var ProfileId in idsProfile)
            //{
            //    var appFieldsUsingProfile = await _unitOfWork.AppField.GetAllAppFieldByProfileIdAsync(ProfileId);
            //    if (appFieldsUsingProfile.ListPayload != null && appFieldsUsingProfile.ListPayload.Any(x => x.ProfileId == ProfileId))
            //    {
            //        return Ok(new TemplateApi<ProfileDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.Profile.RemoveListAsync(idsProfile, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa Profile: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
