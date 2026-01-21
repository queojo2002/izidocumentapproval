using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.GeneralJournalType;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/generalJournalType")]
    public class GeneralJournalTypeController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GeneralJournalTypeController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public GeneralJournalTypeController(IUnitOfWork unitOfWork, ILogger<GeneralJournalTypeController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ GeneralJournalTypeController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListGeneralJournalType")]
        public async Task<IActionResult> GetListGeneralJournalType(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.GeneralJournalType.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertGeneralJournalType")]
        public async Task<IActionResult> InsertGeneralJournalType(GeneralJournalTypeModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var GeneralJournalTypeDTO = model.Adapt<GeneralJournalTypeDTO>();
                GeneralJournalTypeDTO.Created = DateTime.Now;
                GeneralJournalTypeDTO.CreatedByFullName = nameUserCurrent;


                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Ok(new TemplateApi<GeneralJournalTypeDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã GeneralJournalTypeCode từ Name
                //GeneralJournalTypeDTO.GeneralJournalTypeCode = HelperUtilities.GenerateSqlTableName(GeneralJournalTypeDTO.Name.Trim().ToLower());

                //string GeneralJournalTypeCode = GeneralJournalTypeDTO.GeneralJournalTypeCode.Trim().ToLower();

                //var existingGeneralJournalType = await _unitOfWork.GeneralJournalType.GetAllAsync(0, 0);

                //if (existingGeneralJournalType.ListPayload != null &&
                //    existingGeneralJournalType.ListPayload.Any(x => !string.IsNullOrEmpty(x.GeneralJournalTypeCode) && x.GeneralJournalTypeCode.Trim().ToLower() == GeneralJournalTypeCode))
                //{
                //    return Ok(new TemplateApi<GeneralJournalTypeDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.GeneralJournalType.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.Code.Trim().ToLower() == model.Code.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<GeneralJournalTypeDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập mã khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.GeneralJournalType.InsertAsync(GeneralJournalTypeDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới GeneralJournalType: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới GeneralJournalType");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateGeneralJournalType/{id}")]
        public async Task<IActionResult> UpdateGeneralJournalType(Guid id, GeneralJournalTypeModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return Ok(new TemplateApi<GeneralJournalTypeDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingGeneralJournalType = await _unitOfWork.AppField.GetAllAppFieldByGeneralJournalTypeIdAsync(id);
            //bool isGeneralJournalTypeUsed = false;
            //if (appFieldsUsingGeneralJournalType.ListPayload != null)
            //{
            //    isGeneralJournalTypeUsed = appFieldsUsingGeneralJournalType.ListPayload.Any(x => x.GeneralJournalTypeId == id);
            //}

            //var GeneralJournalTypeInfo = await _unitOfWork.GeneralJournalType.GetByIdAsync(id);
            //var currentGeneralJournalType = GeneralJournalTypeInfo.Payload;

            //if (isGeneralJournalTypeUsed && currentGeneralJournalType != null)
            //{
            //    if (model.Name != currentGeneralJournalType.Name)
            //    {
            //        return Ok(new TemplateApi<GeneralJournalTypeDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<GeneralJournalTypeDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.GeneralJournalType.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<GeneralJournalTypeDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            //model.GeneralJournalTypeCode = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower());
            //string GeneralJournalTypeCode = model..Trim().ToLower();

            //var existingGeneralJournalType = await _unitOfWork.GeneralJournalType.GetAllAsync(0, 0);
            //if (existingGeneralJournalType.ListPayload != null &&
            //    existingGeneralJournalType.ListPayload.Any(x => !string.IsNullOrEmpty(x.GeneralJournalTypeCode) && x.GeneralJournalTypeCode.Trim().ToLower() == GeneralJournalTypeCode && x.Id != id))
            //{
            //    return Ok(new TemplateApi<GeneralJournalTypeDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            //}

            var GeneralJournalTypeDTO = model.Adapt<GeneralJournalTypeDTO>();
            GeneralJournalTypeDTO.Modified = DateTime.Now;
            GeneralJournalTypeDTO.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.GeneralJournalType.UpdateAsync(GeneralJournalTypeDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật GeneralJournalType: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteGeneralJournalType")]
        public async Task<IActionResult> DeleteGeneralJournalType([FromBody] List<Guid> idsGeneralJournalType)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var GeneralJournalTypeId in idsGeneralJournalType)
            //{
            //    var appFieldsUsingGeneralJournalType = await _unitOfWork.AppField.GetAllAppFieldByGeneralJournalTypeIdAsync(GeneralJournalTypeId);
            //    if (appFieldsUsingGeneralJournalType.ListPayload != null && appFieldsUsingGeneralJournalType.ListPayload.Any(x => x.GeneralJournalTypeId == GeneralJournalTypeId))
            //    {
            //        return Ok(new TemplateApi<GeneralJournalTypeDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.GeneralJournalType.RemoveListAsync(idsGeneralJournalType, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa GeneralJournalType: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
