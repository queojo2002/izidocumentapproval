using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.PLMasterData;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/pLMasterData")]
    public class PLMasterDataController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PLMasterDataController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public PLMasterDataController(IUnitOfWork unitOfWork, ILogger<PLMasterDataController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListPLMasterData")]
        public async Task<IActionResult> GetListPLMasterData(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.PLMasterData.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertPLMasterData")]
        public async Task<IActionResult> InsertPLMasterData(PLMasterDataModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var PLMasterDataDTO = model.Adapt<PLMasterDataDTO>();
                PLMasterDataDTO.Created = DateTime.Now;
                PLMasterDataDTO.CreatedByFullName = nameUserCurrent;


                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.PlName))
                {
                    return Ok(new TemplateApi<PLMasterDataDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã PLMasterDataCode từ PlName
                //PLMasterDataDTO.PLMasterDataCode = HelperUtilities.GenerateSqlTableName(PLMasterDataDTO.PlName.Trim().ToLower());

                //string PLMasterDataCode = PLMasterDataDTO.PLMasterDataCode.Trim().ToLower();

                //var existingPLMasterData = await _unitOfWork.PLMasterData.GetAllAsync(0, 0);

                //if (existingPLMasterData.ListPayload != null &&
                //    existingPLMasterData.ListPayload.Any(x => !string.IsNullOrEmpty(x.PLMasterDataCode) && x.PLMasterDataCode.Trim().ToLower() == PLMasterDataCode))
                //{
                //    return Ok(new TemplateApi<PLMasterDataDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.PLMasterData.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.PlName.Trim().ToLower() == model.PlName.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<PLMasterDataDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.PLMasterData.InsertAsync(PLMasterDataDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới PLMasterData: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới PLMasterData");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updatePLMasterData/{id}")]
        public async Task<IActionResult> UpdatePLMasterData(Guid id, PLMasterDataModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.PlName))
            {
                return Ok(new TemplateApi<PLMasterDataDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingPLMasterData = await _unitOfWork.AppField.GetAllAppFieldByPLMasterDataIdAsync(id);
            //bool isPLMasterDataUsed = false;
            //if (appFieldsUsingPLMasterData.ListPayload != null)
            //{
            //    isPLMasterDataUsed = appFieldsUsingPLMasterData.ListPayload.Any(x => x.PLMasterDataId == id);
            //}

            //var PLMasterDataInfo = await _unitOfWork.PLMasterData.GetByIdAsync(id);
            //var currentPLMasterData = PLMasterDataInfo.Payload;

            //if (isPLMasterDataUsed && currentPLMasterData != null)
            //{
            //    if (model.PlName != currentPLMasterData.PlName)
            //    {
            //        return Ok(new TemplateApi<PLMasterDataDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<PLMasterDataDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.PLMasterData.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.PlName.Trim().ToLower() == model.PlName.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<PLMasterDataDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            //model.PLMasterDataCode = HelperUtilities.GenerateSqlTableName(model.PlName.Trim().ToLower());
            //string PLMasterDataCode = model..Trim().ToLower();

            //var existingPLMasterData = await _unitOfWork.PLMasterData.GetAllAsync(0, 0);
            //if (existingPLMasterData.ListPayload != null &&
            //    existingPLMasterData.ListPayload.Any(x => !string.IsNullOrEmpty(x.PLMasterDataCode) && x.PLMasterDataCode.Trim().ToLower() == PLMasterDataCode && x.Id != id))
            //{
            //    return Ok(new TemplateApi<PLMasterDataDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            //}

            var PLMasterDataDTO = model.Adapt<PLMasterDataDTO>();
            PLMasterDataDTO.Modified = DateTime.Now;
            PLMasterDataDTO.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.PLMasterData.UpdateAsync(PLMasterDataDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật PLMasterData: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deletePLMasterData")]
        public async Task<IActionResult> DeletePLMasterData([FromBody] List<Guid> idsPLMasterData)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var PLMasterDataId in idsPLMasterData)
            //{
            //    var appFieldsUsingPLMasterData = await _unitOfWork.AppField.GetAllAppFieldByPLMasterDataIdAsync(PLMasterDataId);
            //    if (appFieldsUsingPLMasterData.ListPayload != null && appFieldsUsingPLMasterData.ListPayload.Any(x => x.PLMasterDataId == PLMasterDataId))
            //    {
            //        return Ok(new TemplateApi<PLMasterDataDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.PLMasterData.RemoveListAsync(idsPLMasterData, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa PLMasterData: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
