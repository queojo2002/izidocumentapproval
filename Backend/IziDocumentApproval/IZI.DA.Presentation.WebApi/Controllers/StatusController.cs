using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.Status;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/status")]
    public class StatusController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StatusController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public StatusController(IUnitOfWork unitOfWork, ILogger<StatusController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListStatus")]
        public async Task<IActionResult> GetListStatus(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.Status.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertStatus")]
        public async Task<IActionResult> InsertStatus(StatusModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var StatusDTO = model.Adapt<StatusDTO>();
                StatusDTO.Created = DateTime.Now;
                StatusDTO.CreatedByFullName = nameUserCurrent;

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Ok(new TemplateApi<StatusDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã StatusCode từ Name
                //StatusDTO.StatusCode = HelperUtilities.GenerateSqlTableName(StatusDTO.Name.Trim().ToLower());

                //string StatusCode = StatusDTO.StatusCode.Trim().ToLower();

                //var existingStatus = await _unitOfWork.Status.GetAllAsync(0, 0);

                //if (existingStatus.ListPayload != null &&
                //    existingStatus.ListPayload.Any(x => !string.IsNullOrEmpty(x.StatusCode) && x.StatusCode.Trim().ToLower() == StatusCode))
                //{
                //    return Ok(new TemplateApi<StatusDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.Status.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.Code.Trim().ToLower() == model.Code.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<StatusDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập mã khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.Status.InsertAsync(StatusDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới Status: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới Status");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateStatus/{id}")]
        public async Task<IActionResult> UpdateStatus(Guid id, StatusModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return Ok(new TemplateApi<StatusDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingStatus = await _unitOfWork.AppField.GetAllAppFieldByStatusIdAsync(id);
            //bool isStatusUsed = false;
            //if (appFieldsUsingStatus.ListPayload != null)
            //{
            //    isStatusUsed = appFieldsUsingStatus.ListPayload.Any(x => x.StatusId == id);
            //}

            //var StatusInfo = await _unitOfWork.Status.GetByIdAsync(id);
            //var currentStatus = StatusInfo.Payload;

            //if (isStatusUsed && currentStatus != null)
            //{
            //    if (model.Name != currentStatus.Name)
            //    {
            //        return Ok(new TemplateApi<StatusDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<StatusDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.Status.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<StatusDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            //model.StatusCode = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower());
            //string StatusCode = model..Trim().ToLower();

            //var existingStatus = await _unitOfWork.Status.GetAllAsync(0, 0);
            //if (existingStatus.ListPayload != null &&
            //    existingStatus.ListPayload.Any(x => !string.IsNullOrEmpty(x.StatusCode) && x.StatusCode.Trim().ToLower() == StatusCode && x.Id != id))
            //{
            //    return Ok(new TemplateApi<StatusDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            //}

            var StatusDTO = model.Adapt<StatusDTO>();
            StatusDTO.Modified = DateTime.Now;
            StatusDTO.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.Status.UpdateAsync(StatusDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật Status: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteStatus")]
        public async Task<IActionResult> DeleteStatus([FromBody] List<Guid> idsStatus)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var StatusId in idsStatus)
            //{
            //    var appFieldsUsingStatus = await _unitOfWork.AppField.GetAllAppFieldByStatusIdAsync(StatusId);
            //    if (appFieldsUsingStatus.ListPayload != null && appFieldsUsingStatus.ListPayload.Any(x => x.StatusId == StatusId))
            //    {
            //        return Ok(new TemplateApi<StatusDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.Status.RemoveListAsync(idsStatus, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa Status: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
