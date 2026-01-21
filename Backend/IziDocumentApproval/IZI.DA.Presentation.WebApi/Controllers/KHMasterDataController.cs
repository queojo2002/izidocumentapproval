using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.KHMasterData;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/kHMasterData")]
    public class KHMasterDataController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<KHMasterDataController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public KHMasterDataController(IUnitOfWork unitOfWork, ILogger<KHMasterDataController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListKHMasterData")]
        public async Task<IActionResult> GetListKHMasterData(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.KHMasterData.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertKHMasterData")]
        public async Task<IActionResult> InsertKHMasterData(KHMasterDataModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var KHMasterDataDTO = model.Adapt<KHMasterDataDTO>();
                KHMasterDataDTO.Created = DateTime.Now;
                KHMasterDataDTO.CreatedByFullName = nameUserCurrent;

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Ok(new TemplateApi<KHMasterDataDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }
                else if (string.IsNullOrWhiteSpace(model.Code))
                {
                    return Ok(new TemplateApi<KHMasterDataDTO>(null, null, "Mã không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã KHMasterDataCode từ KhName
                //KHMasterDataDTO.KHMasterDataCode = HelperUtilities.GenerateSqlTableName(KHMasterDataDTO.KhName.Trim().ToLower());

                //string KHMasterDataCode = KHMasterDataDTO.KHMasterDataCode.Trim().ToLower();

                //var existingKHMasterData = await _unitOfWork.KHMasterData.GetAllAsync(0, 0);

                //if (existingKHMasterData.ListPayload != null &&
                //    existingKHMasterData.ListPayload.Any(x => !string.IsNullOrEmpty(x.KHMasterDataCode) && x.KHMasterDataCode.Trim().ToLower() == KHMasterDataCode))
                //{
                //    return Ok(new TemplateApi<KHMasterDataDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.KHMasterData.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => !string.IsNullOrEmpty(x.Code) && x.Code.Trim().ToLower() == model.Code.Trim().ToLower() && x.PLId == model.PLId))
                {
                    return Ok(new TemplateApi<KHMasterDataDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập mã khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.KHMasterData.InsertAsync(KHMasterDataDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới KHMasterData: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới KHMasterData");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateKHMasterData/{id}")]
        public async Task<IActionResult> UpdateKHMasterData(Guid id, KHMasterDataModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return Ok(new TemplateApi<KHMasterDataDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }
            else if (string.IsNullOrWhiteSpace(model.Code))
            {
                return Ok(new TemplateApi<KHMasterDataDTO>(null, null, "Mã không được để trống.", false, 0, 0, 0, 0));
            }

            var allCategories = await _unitOfWork.KHMasterData.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => !string.IsNullOrEmpty(x.Code) && x.Code.Trim().ToLower() == model.Code.Trim().ToLower() && x.PLId == model.PLId && x.Id != id))
            {
                return Ok(new TemplateApi<KHMasterDataDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập mã khác.", false, 0, 0, 0, 0));
            }

            var KHMasterDataDTO = model.Adapt<KHMasterDataDTO>();
            KHMasterDataDTO.Modified = DateTime.Now;
            KHMasterDataDTO.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.KHMasterData.UpdateAsync(KHMasterDataDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật KHMasterData: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteKHMasterData")]
        public async Task<IActionResult> DeleteKHMasterData([FromBody] List<Guid> idsKHMasterData)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var KHMasterDataId in idsKHMasterData)
            //{
            //    var appFieldsUsingKHMasterData = await _unitOfWork.AppField.GetAllAppFieldByKHMasterDataIdAsync(KHMasterDataId);
            //    if (appFieldsUsingKHMasterData.ListPayload != null && appFieldsUsingKHMasterData.ListPayload.Any(x => x.KHMasterDataId == KHMasterDataId))
            //    {
            //        return Ok(new TemplateApi<KHMasterDataDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.KHMasterData.RemoveListAsync(idsKHMasterData, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa KHMasterData: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
