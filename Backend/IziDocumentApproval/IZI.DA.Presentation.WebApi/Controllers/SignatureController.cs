using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Signature;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/signature")]
    public class SignatureController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SignatureController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public SignatureController(IUnitOfWork unitOfWork, ILogger<SignatureController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ SignatureController ]=================================================================

        // GET: api/Signature/getListSignature
        [HttpGet("getListSignatureActive")]
        public async Task<IActionResult> GetListSignatureActive(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.Signature.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpGet("getListSignature")]
        public async Task<IActionResult> GetListSignature(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.Signature.GetAllSignature(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpGet("getListSignatureByUserId")]
        public async Task<IActionResult> GetListSignatureByUserId(Guid userId)
        {
            var templateApi = await _unitOfWork.Signature.GetListSignatureByUserId(userId);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertSignature")]
        public async Task<IActionResult> InsertSignature(SignatureModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var signatureDTO = model.Adapt<SignatureDTO>();
                signatureDTO.Created = DateTime.Now;
                signatureDTO.CreatedByFullName = nameUserCurrent;




                //// Tự động sinh mã SignatureCode từ PlName
                //SignatureDTO.SignatureCode = HelperUtilities.GenerateSqlTableName(SignatureDTO.PlName.Trim().ToLower());

                //string SignatureCode = SignatureDTO.SignatureCode.Trim().ToLower();

                //var existingSignature = await _unitOfWork.Signature.GetAllAsync(0, 0);

                //if (existingSignature.ListPayload != null &&
                //    existingSignature.ListPayload.Any(x => !string.IsNullOrEmpty(x.SignatureCode) && x.SignatureCode.Trim().ToLower() == SignatureCode))
                //{
                //    return Ok(new TemplateApi<SignatureDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                //var allCategories = await _unitOfWork.Signature.GetAllAsync(0, 0);

                //if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.PlName.Trim().ToLower() == model.PlName.Trim().ToLower()))
                //{
                //    return Ok(new TemplateApi<SignatureDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                //}

                var result = await _unitOfWork.Signature.InsertAsync(signatureDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới Signature: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới Signature");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateSignature/{id}")]
        public async Task<IActionResult> UpdateSignature(Guid id, SignatureModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;



            var signatureDTO = model.Adapt<SignatureDTO>();
            signatureDTO.Modified = DateTime.Now;
            signatureDTO.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.Signature.UpdateAsync(signatureDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật Signature: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteSignature")]
        public async Task<IActionResult> DeleteSignature([FromBody] List<Guid> idsSignature)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var SignatureId in idsSignature)
            //{
            //    var appFieldsUsingSignature = await _unitOfWork.AppField.GetAllAppFieldBySignatureIdAsync(SignatureId);
            //    if (appFieldsUsingSignature.ListPayload != null && appFieldsUsingSignature.ListPayload.Any(x => x.SignatureId == SignatureId))
            //    {
            //        return Ok(new TemplateApi<SignatureDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.Signature.RemoveListAsync(idsSignature, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa Signature: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteSignatureByUserId")]
        public async Task<IActionResult> DeleteSignatureByUserId([FromBody] List<Guid> userIds)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";


            var result = await _unitOfWork.Signature.RemoveByUserIdAsync(userIds, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa Signature: {message}", result.Message);
            return Ok(result);
        }

        [HttpGet("setDefaultSignature")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> SetDefaultSignature(Guid id)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Signature.SetDefaultSignature(id, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        #endregion
    }
}
