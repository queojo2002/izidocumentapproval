using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.UnitOfMeasure;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/unitOfMeasure")]
    public class UnitOfMeasureController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UnitOfMeasureController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public UnitOfMeasureController(IUnitOfWork unitOfWork, ILogger<UnitOfMeasureController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListUnitOfMeasure")]
        public async Task<IActionResult> GetListUnitOfMeasure(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.UnitOfMeasure.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertUnitOfMeasure")]
        public async Task<IActionResult> InsertUnitOfMeasure(UnitOfMeasureModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var UnitOfMeasureDTO = model.Adapt<UnitOfMeasureDTO>();
                UnitOfMeasureDTO.Created = DateTime.Now;

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Ok(new TemplateApi<UnitOfMeasureDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã UnitOfMeasureCode từ Name
                //UnitOfMeasureDTO.UnitOfMeasureCode = HelperUtilities.GenerateSqlTableName(UnitOfMeasureDTO.Name.Trim().ToLower());

                //string UnitOfMeasureCode = UnitOfMeasureDTO.UnitOfMeasureCode.Trim().ToLower();

                //var existingUnitOfMeasure = await _unitOfWork.UnitOfMeasure.GetAllAsync(0, 0);

                //if (existingUnitOfMeasure.ListPayload != null &&
                //    existingUnitOfMeasure.ListPayload.Any(x => !string.IsNullOrEmpty(x.UnitOfMeasureCode) && x.UnitOfMeasureCode.Trim().ToLower() == UnitOfMeasureCode))
                //{
                //    return Ok(new TemplateApi<UnitOfMeasureDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.UnitOfMeasure.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<UnitOfMeasureDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.UnitOfMeasure.InsertAsync(UnitOfMeasureDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới UnitOfMeasure: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới UnitOfMeasure");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateUnitOfMeasure/{id}")]
        public async Task<IActionResult> UpdateUnitOfMeasure(Guid id, UnitOfMeasureModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return Ok(new TemplateApi<UnitOfMeasureDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingUnitOfMeasure = await _unitOfWork.AppField.GetAllAppFieldByUnitOfMeasureIdAsync(id);
            //bool isUnitOfMeasureUsed = false;
            //if (appFieldsUsingUnitOfMeasure.ListPayload != null)
            //{
            //    isUnitOfMeasureUsed = appFieldsUsingUnitOfMeasure.ListPayload.Any(x => x.UnitOfMeasureId == id);
            //}

            //var UnitOfMeasureInfo = await _unitOfWork.UnitOfMeasure.GetByIdAsync(id);
            //var currentUnitOfMeasure = UnitOfMeasureInfo.Payload;

            //if (isUnitOfMeasureUsed && currentUnitOfMeasure != null)
            //{
            //    if (model.Name != currentUnitOfMeasure.Name)
            //    {
            //        return Ok(new TemplateApi<UnitOfMeasureDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<UnitOfMeasureDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.UnitOfMeasure.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<UnitOfMeasureDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            //model.UnitOfMeasureCode = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower());
            //string UnitOfMeasureCode = model..Trim().ToLower();

            //var existingUnitOfMeasure = await _unitOfWork.UnitOfMeasure.GetAllAsync(0, 0);
            //if (existingUnitOfMeasure.ListPayload != null &&
            //    existingUnitOfMeasure.ListPayload.Any(x => !string.IsNullOrEmpty(x.UnitOfMeasureCode) && x.UnitOfMeasureCode.Trim().ToLower() == UnitOfMeasureCode && x.Id != id))
            //{
            //    return Ok(new TemplateApi<UnitOfMeasureDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            //}

            var UnitOfMeasureDTO = model.Adapt<UnitOfMeasureDTO>();
            UnitOfMeasureDTO.Modified = DateTime.Now;

            var result = await _unitOfWork.UnitOfMeasure.UpdateAsync(UnitOfMeasureDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật UnitOfMeasure: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteUnitOfMeasure")]
        public async Task<IActionResult> DeleteUnitOfMeasure([FromBody] List<Guid> idsUnitOfMeasure)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var UnitOfMeasureId in idsUnitOfMeasure)
            //{
            //    var appFieldsUsingUnitOfMeasure = await _unitOfWork.AppField.GetAllAppFieldByUnitOfMeasureIdAsync(UnitOfMeasureId);
            //    if (appFieldsUsingUnitOfMeasure.ListPayload != null && appFieldsUsingUnitOfMeasure.ListPayload.Any(x => x.UnitOfMeasureId == UnitOfMeasureId))
            //    {
            //        return Ok(new TemplateApi<UnitOfMeasureDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.UnitOfMeasure.RemoveListAsync(idsUnitOfMeasure, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa UnitOfMeasure: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
