using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.VatRate;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/vatRate")]
    public class VatRateController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<VatRateController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public VatRateController(IUnitOfWork unitOfWork, ILogger<VatRateController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListVatRate")]
        public async Task<IActionResult> GetListVatRate(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.VatRate.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertVatRate")]
        public async Task<IActionResult> InsertVatRate(VatRateModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var VatRateDTO = model.Adapt<VatRateDTO>();
                VatRateDTO.Created = DateTime.Now;

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Code))
                {
                    return Ok(new TemplateApi<VatRateDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã VatRateCode từ Name
                //VatRateDTO.VatRateCode = HelperUtilities.GenerateSqlTableName(VatRateDTO.Name.Trim().ToLower());

                //string VatRateCode = VatRateDTO.VatRateCode.Trim().ToLower();

                //var existingVatRate = await _unitOfWork.VatRate.GetAllAsync(0, 0);

                //if (existingVatRate.ListPayload != null &&
                //    existingVatRate.ListPayload.Any(x => !string.IsNullOrEmpty(x.VatRateCode) && x.VatRateCode.Trim().ToLower() == VatRateCode))
                //{
                //    return Ok(new TemplateApi<VatRateDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.VatRate.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.Code.Trim().ToLower() == model.Code.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<VatRateDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.VatRate.InsertAsync(VatRateDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới VatRate: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới VatRate");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateVatRate/{id}")]
        public async Task<IActionResult> UpdateVatRate(Guid id, VatRateModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.Code))
            {
                return Ok(new TemplateApi<VatRateDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingVatRate = await _unitOfWork.AppField.GetAllAppFieldByVatRateIdAsync(id);
            //bool isVatRateUsed = false;
            //if (appFieldsUsingVatRate.ListPayload != null)
            //{
            //    isVatRateUsed = appFieldsUsingVatRate.ListPayload.Any(x => x.VatRateId == id);
            //}

            //var VatRateInfo = await _unitOfWork.VatRate.GetByIdAsync(id);
            //var currentVatRate = VatRateInfo.Payload;

            //if (isVatRateUsed && currentVatRate != null)
            //{
            //    if (model.Name != currentVatRate.Name)
            //    {
            //        return Ok(new TemplateApi<VatRateDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<VatRateDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.VatRate.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.Code.Trim().ToLower() == model.Code.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<VatRateDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            //model.VatRateCode = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower());
            //string VatRateCode = model..Trim().ToLower();

            //var existingVatRate = await _unitOfWork.VatRate.GetAllAsync(0, 0);
            //if (existingVatRate.ListPayload != null &&
            //    existingVatRate.ListPayload.Any(x => !string.IsNullOrEmpty(x.VatRateCode) && x.VatRateCode.Trim().ToLower() == VatRateCode && x.Id != id))
            //{
            //    return Ok(new TemplateApi<VatRateDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            //}

            var VatRateDTO = model.Adapt<VatRateDTO>();
            VatRateDTO.Modified = DateTime.Now;

            var result = await _unitOfWork.VatRate.UpdateAsync(VatRateDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật VatRate: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteVatRate")]
        public async Task<IActionResult> DeleteVatRate([FromBody] List<Guid> idsVatRate)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var VatRateId in idsVatRate)
            //{
            //    var appFieldsUsingVatRate = await _unitOfWork.AppField.GetAllAppFieldByVatRateIdAsync(VatRateId);
            //    if (appFieldsUsingVatRate.ListPayload != null && appFieldsUsingVatRate.ListPayload.Any(x => x.VatRateId == VatRateId))
            //    {
            //        return Ok(new TemplateApi<VatRateDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.VatRate.RemoveListAsync(idsVatRate, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa VatRate: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
