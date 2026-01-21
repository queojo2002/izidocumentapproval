using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Presentation.Validation.Models.GeneralInformation;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/generalInformation")]
    public class GeneralInformationController : Controller
    {

        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GeneralInformationController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public GeneralInformationController(IUnitOfWork unitOfWork, ILogger<GeneralInformationController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ GeneralInformationController ]=================================================================

        // GET: api/GeneralInformation/getListGeneralInformation
        //[HttpGet("getListGeneralInformationActive")]
        //public async Task<IActionResult> GetListGeneralInformationActive(int pageNumber, int pageSize)
        //{
        //    var templateApi = await _unitOfWork.GeneralInformation.GetAllAsync(pageNumber, pageSize);
        //    _logger.LogInformation("Thành công : {message}", templateApi.Message);
        //    return Ok(templateApi);
        //}

        //[HttpGet("getListGeneralInformation")]
        //public async Task<IActionResult> GetListGeneralInformation(int pageNumber, int pageSize)
        //{
        //    var templateApi = await _unitOfWork.GeneralInformation.GetAllGeneralInformation(pageNumber, pageSize);
        //    _logger.LogInformation("Thành công : {message}", templateApi.Message);
        //    return Ok(templateApi);
        //}

        [HttpGet("getGeneralInformationById")]
        public async Task<IActionResult> GetGeneralInformationById()
        {
            var templateApi = await _unitOfWork.GeneralInformation.GetByIdAsync();
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        //[HttpPost("insertGeneralInformation")]
        //public async Task<IActionResult> InsertGeneralInformation(GeneralInformationModel model)
        //{
        //    try
        //    {
        //        var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
        //        var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
        //        var GeneralInformationDTO = model.Adapt<GeneralInformationDTO>();
        //        GeneralInformationDTO.Created = DateTime.Now;
        //        GeneralInformationDTO.CreatedByFullName = nameUserCurrent;




        //        //// Tự động sinh mã GeneralInformationCode từ PlName
        //        //GeneralInformationDTO.GeneralInformationCode = HelperUtilities.GenerateSqlTableName(GeneralInformationDTO.PlName.Trim().ToLower());

        //        //string GeneralInformationCode = GeneralInformationDTO.GeneralInformationCode.Trim().ToLower();

        //        //var existingGeneralInformation = await _unitOfWork.GeneralInformation.GetAllAsync(0, 0);

        //        //if (existingGeneralInformation.ListPayload != null &&
        //        //    existingGeneralInformation.ListPayload.Any(x => !string.IsNullOrEmpty(x.GeneralInformationCode) && x.GeneralInformationCode.Trim().ToLower() == GeneralInformationCode))
        //        //{
        //        //    return Ok(new TemplateApi<GeneralInformationDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
        //        //}

        //        // Kiểm tra trùng tên (nếu cần)
        //        //var allCategories = await _unitOfWork.GeneralInformation.GetAllAsync(0, 0);

        //        //if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.PlName.Trim().ToLower() == model.PlName.Trim().ToLower()))
        //        //{
        //        //    return Ok(new TemplateApi<GeneralInformationDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
        //        //}

        //        var result = await _unitOfWork.GeneralInformation.InsertAsync(GeneralInformationDTO, idUserCurrent, nameUserCurrent);
        //        _logger.LogInformation("Thêm mới GeneralInformation: {message}", result.Message);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Lỗi khi thêm mới GeneralInformation");
        //        return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
        //    }
        //}

        [HttpPut("updateGeneralInformation/{id}")]
        public async Task<IActionResult> UpdateGeneralInformation(Guid id, GeneralInformationModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;



            var GeneralInformationDTO = model.Adapt<GeneralInformationDTO>();
            GeneralInformationDTO.Modified = DateTime.Now;
            GeneralInformationDTO.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.GeneralInformation.UpdateAsync(GeneralInformationDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật GeneralInformation: {message}", result.Message);
            return Ok(result);
        }
        #endregion

    }
}
