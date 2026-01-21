using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.CompanyInfo;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/companyInfo")]
    public class CompanyInfoController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CompanyInfoController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public CompanyInfoController(IUnitOfWork unitOfWork, ILogger<CompanyInfoController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListCompanyInfo")]
        public async Task<IActionResult> GetListCompanyInfo(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.CompanyInfo.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertCompanyInfo")]
        public async Task<IActionResult> InsertCompanyInfo(CompanyInfoModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var CompanyInfoDTO = model.Adapt<CompanyInfoDTO>();
                CompanyInfoDTO.Created = DateTime.Now;
                CompanyInfoDTO.CreatedByFullName = nameUserCurrent;


                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.CompanyName))
                {
                    return Ok(new TemplateApi<CompanyInfoDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã CompanyInfoCode từ CompanyName
                //CompanyInfoDTO.CompanyInfoCode = HelperUtilities.GenerateSqlTableName(CompanyInfoDTO.CompanyName.Trim().ToLower());

                //string CompanyInfoCode = CompanyInfoDTO.CompanyInfoCode.Trim().ToLower();

                //var existingCompanyInfo = await _unitOfWork.CompanyInfo.GetAllAsync(0, 0);

                //if (existingCompanyInfo.ListPayload != null &&
                //    existingCompanyInfo.ListPayload.Any(x => !string.IsNullOrEmpty(x.CompanyInfoCode) && x.CompanyInfoCode.Trim().ToLower() == CompanyInfoCode))
                //{
                //    return Ok(new TemplateApi<CompanyInfoDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.CompanyInfo.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.CompanyName.Trim().ToLower() == model.CompanyName.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<CompanyInfoDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.CompanyInfo.InsertAsync(CompanyInfoDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới CompanyInfo: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới CompanyInfo");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateCompanyInfo/{id}")]
        public async Task<IActionResult> UpdateCompanyInfo(Guid id, CompanyInfoModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.CompanyName))
            {
                return Ok(new TemplateApi<CompanyInfoDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingCompanyInfo = await _unitOfWork.AppField.GetAllAppFieldByCompanyInfoIdAsync(id);
            //bool isCompanyInfoUsed = false;
            //if (appFieldsUsingCompanyInfo.ListPayload != null)
            //{
            //    isCompanyInfoUsed = appFieldsUsingCompanyInfo.ListPayload.Any(x => x.CompanyInfoId == id);
            //}

            //var CompanyInfoInfo = await _unitOfWork.CompanyInfo.GetByIdAsync(id);
            //var currentCompanyInfo = CompanyInfoInfo.Payload;

            //if (isCompanyInfoUsed && currentCompanyInfo != null)
            //{
            //    if (model.CompanyName != currentCompanyInfo.CompanyName)
            //    {
            //        return Ok(new TemplateApi<CompanyInfoDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<CompanyInfoDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.CompanyInfo.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.CompanyName.Trim().ToLower() == model.CompanyName.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<CompanyInfoDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            //model.CompanyInfoCode = HelperUtilities.GenerateSqlTableName(model.CompanyName.Trim().ToLower());
            //string CompanyInfoCode = model..Trim().ToLower();

            //var existingCompanyInfo = await _unitOfWork.CompanyInfo.GetAllAsync(0, 0);
            //if (existingCompanyInfo.ListPayload != null &&
            //    existingCompanyInfo.ListPayload.Any(x => !string.IsNullOrEmpty(x.CompanyInfoCode) && x.CompanyInfoCode.Trim().ToLower() == CompanyInfoCode && x.Id != id))
            //{
            //    return Ok(new TemplateApi<CompanyInfoDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            //}

            var CompanyInfoDTO = model.Adapt<CompanyInfoDTO>();
            CompanyInfoDTO.Modified = DateTime.Now;
            CompanyInfoDTO.ModifiedByFullName = nameUserCurrent; 

            var result = await _unitOfWork.CompanyInfo.UpdateAsync(CompanyInfoDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật CompanyInfo: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteCompanyInfo")]
        public async Task<IActionResult> DeleteCompanyInfo([FromBody] List<Guid> idsCompanyInfo)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var CompanyInfoId in idsCompanyInfo)
            //{
            //    var appFieldsUsingCompanyInfo = await _unitOfWork.AppField.GetAllAppFieldByCompanyInfoIdAsync(CompanyInfoId);
            //    if (appFieldsUsingCompanyInfo.ListPayload != null && appFieldsUsingCompanyInfo.ListPayload.Any(x => x.CompanyInfoId == CompanyInfoId))
            //    {
            //        return Ok(new TemplateApi<CompanyInfoDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.CompanyInfo.RemoveListAsync(idsCompanyInfo, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa CompanyInfo: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
