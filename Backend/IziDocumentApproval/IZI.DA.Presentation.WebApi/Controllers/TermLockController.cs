using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.TermLock;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/termLock")]
    public class TermLockController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TermLockController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public TermLockController(IUnitOfWork unitOfWork, ILogger<TermLockController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListTermLock")]
        public async Task<IActionResult> GetListTermLock(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.TermLock.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertTermLock")]
        public async Task<IActionResult> InsertTermLock(TermLockModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var TermLockDTO = model.Adapt<TermLockDTO>();
                TermLockDTO.Created = DateTime.Now;


                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Ok(new TemplateApi<TermLockDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã TermLockCode từ Name
                //TermLockDTO.TermLockCode = HelperUtilities.GenerateSqlTableName(TermLockDTO.Name.Trim().ToLower());

                //string TermLockCode = TermLockDTO.TermLockCode.Trim().ToLower();

                //var existingTermLock = await _unitOfWork.TermLock.GetAllAsync(0, 0);

                //if (existingTermLock.ListPayload != null &&
                //    existingTermLock.ListPayload.Any(x => !string.IsNullOrEmpty(x.TermLockCode) && x.TermLockCode.Trim().ToLower() == TermLockCode))
                //{
                //    return Ok(new TemplateApi<TermLockDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.TermLock.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<TermLockDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.TermLock.InsertAsync(TermLockDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới TermLock: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới TermLock");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateTermLock/{id}")]
        public async Task<IActionResult> UpdateTermLock(Guid id, TermLockModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return Ok(new TemplateApi<TermLockDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingTermLock = await _unitOfWork.AppField.GetAllAppFieldByTermLockIdAsync(id);
            //bool isTermLockUsed = false;
            //if (appFieldsUsingTermLock.ListPayload != null)
            //{
            //    isTermLockUsed = appFieldsUsingTermLock.ListPayload.Any(x => x.TermLockId == id);
            //}

            //var TermLockInfo = await _unitOfWork.TermLock.GetByIdAsync(id);
            //var currentTermLock = TermLockInfo.Payload;

            //if (isTermLockUsed && currentTermLock != null)
            //{
            //    if (model.Name != currentTermLock.Name)
            //    {
            //        return Ok(new TemplateApi<TermLockDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<TermLockDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.TermLock.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<TermLockDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            //model.TermLockCode = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower());
            //string TermLockCode = model..Trim().ToLower();

            //var existingTermLock = await _unitOfWork.TermLock.GetAllAsync(0, 0);
            //if (existingTermLock.ListPayload != null &&
            //    existingTermLock.ListPayload.Any(x => !string.IsNullOrEmpty(x.TermLockCode) && x.TermLockCode.Trim().ToLower() == TermLockCode && x.Id != id))
            //{
            //    return Ok(new TemplateApi<TermLockDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            //}

            var TermLockDTO = model.Adapt<TermLockDTO>();
            TermLockDTO.Modified = DateTime.Now;

            var result = await _unitOfWork.TermLock.UpdateAsync(TermLockDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật TermLock: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteTermLock")]
        public async Task<IActionResult> DeleteTermLock([FromBody] List<Guid> idsTermLock)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var TermLockId in idsTermLock)
            //{
            //    var appFieldsUsingTermLock = await _unitOfWork.AppField.GetAllAppFieldByTermLockIdAsync(TermLockId);
            //    if (appFieldsUsingTermLock.ListPayload != null && appFieldsUsingTermLock.ListPayload.Any(x => x.TermLockId == TermLockId))
            //    {
            //        return Ok(new TemplateApi<TermLockDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.TermLock.RemoveListAsync(idsTermLock, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa TermLock: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
