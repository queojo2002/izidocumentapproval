using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.ObjectMaster;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/objectMaster")]

    public class ObjectMasterController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ObjectMasterController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public ObjectMasterController(IUnitOfWork unitOfWork, ILogger<ObjectMasterController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListObjectMaster")]
        public async Task<IActionResult> GetListObjectMaster(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.ObjectMaster.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertObjectMaster")]
        public async Task<IActionResult> InsertObjectMaster(ObjectMasterModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var ObjectMasterDTO = model.Adapt<ObjectMasterDTO>();
                ObjectMasterDTO.Created = DateTime.Now;
                ObjectMasterDTO.CreatedByFullName = nameUserCurrent;


                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Ok(new TemplateApi<ObjectMasterDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã ObjectMasterCode từ Name
                //ObjectMasterDTO.ObjectMasterCode = HelperUtilities.GenerateSqlTableName(ObjectMasterDTO.Name.Trim().ToLower());

                //string ObjectMasterCode = ObjectMasterDTO.ObjectMasterCode.Trim().ToLower();

                //var existingObjectMaster = await _unitOfWork.ObjectMaster.GetAllAsync(0, 0);

                //if (existingObjectMaster.ListPayload != null &&
                //    existingObjectMaster.ListPayload.Any(x => !string.IsNullOrEmpty(x.ObjectMasterCode) && x.ObjectMasterCode.Trim().ToLower() == ObjectMasterCode))
                //{
                //    return Ok(new TemplateApi<ObjectMasterDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.ObjectMaster.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<ObjectMasterDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.ObjectMaster.InsertAsync(ObjectMasterDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới ObjectMaster: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới ObjectMaster");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateObjectMaster/{id}")]
        public async Task<IActionResult> UpdateObjectMaster(Guid id, ObjectMasterModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return Ok(new TemplateApi<ObjectMasterDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingObjectMaster = await _unitOfWork.AppField.GetAllAppFieldByObjectMasterIdAsync(id);
            //bool isObjectMasterUsed = false;
            //if (appFieldsUsingObjectMaster.ListPayload != null)
            //{
            //    isObjectMasterUsed = appFieldsUsingObjectMaster.ListPayload.Any(x => x.ObjectMasterId == id);
            //}

            //var ObjectMasterInfo = await _unitOfWork.ObjectMaster.GetByIdAsync(id);
            //var currentObjectMaster = ObjectMasterInfo.Payload;

            //if (isObjectMasterUsed && currentObjectMaster != null)
            //{
            //    if (model.Name != currentObjectMaster.Name)
            //    {
            //        return Ok(new TemplateApi<ObjectMasterDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<ObjectMasterDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.ObjectMaster.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<ObjectMasterDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            //model.ObjectMasterCode = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower());
            //string ObjectMasterCode = model..Trim().ToLower();

            //var existingObjectMaster = await _unitOfWork.ObjectMaster.GetAllAsync(0, 0);
            //if (existingObjectMaster.ListPayload != null &&
            //    existingObjectMaster.ListPayload.Any(x => !string.IsNullOrEmpty(x.ObjectMasterCode) && x.ObjectMasterCode.Trim().ToLower() == ObjectMasterCode && x.Id != id))
            //{
            //    return Ok(new TemplateApi<ObjectMasterDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            //}

            var ObjectMasterDTO = model.Adapt<ObjectMasterDTO>();
            ObjectMasterDTO.Modified = DateTime.Now;
            ObjectMasterDTO.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.ObjectMaster.UpdateAsync(ObjectMasterDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật ObjectMaster: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteObjectMaster")]
        public async Task<IActionResult> DeleteObjectMaster([FromBody] List<Guid> idsObjectMaster)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var ObjectMasterId in idsObjectMaster)
            //{
            //    var appFieldsUsingObjectMaster = await _unitOfWork.AppField.GetAllAppFieldByObjectMasterIdAsync(ObjectMasterId);
            //    if (appFieldsUsingObjectMaster.ListPayload != null && appFieldsUsingObjectMaster.ListPayload.Any(x => x.ObjectMasterId == ObjectMasterId))
            //    {
            //        return Ok(new TemplateApi<ObjectMasterDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.ObjectMaster.RemoveListAsync(idsObjectMaster, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa ObjectMaster: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
