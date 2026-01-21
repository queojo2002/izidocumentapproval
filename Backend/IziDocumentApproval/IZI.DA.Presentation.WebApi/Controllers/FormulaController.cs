using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.Formula;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/formula")]
    public class FormulaController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FormulaController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public FormulaController(IUnitOfWork unitOfWork, ILogger<FormulaController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ RoleController ]=================================================================

        // GET: api/Role/getListRole
        [HttpGet("getListFormula")]
        public async Task<IActionResult> GetListFormula(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.Formula.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertFormula")]
        public async Task<IActionResult> InsertFormula(FormulaModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var FormulaDTO = model.Adapt<FormulaDTO>();
                FormulaDTO.Created = DateTime.Now;


                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Ok(new TemplateApi<FormulaDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
                }

                //// Tự động sinh mã FormulaCode từ Name
                //FormulaDTO.FormulaCode = HelperUtilities.GenerateSqlTableName(FormulaDTO.Name.Trim().ToLower());

                //string FormulaCode = FormulaDTO.FormulaCode.Trim().ToLower();

                //var existingFormula = await _unitOfWork.Formula.GetAllAsync(0, 0);

                //if (existingFormula.ListPayload != null &&
                //    existingFormula.ListPayload.Any(x => !string.IsNullOrEmpty(x.FormulaCode) && x.FormulaCode.Trim().ToLower() == FormulaCode))
                //{
                //    return Ok(new TemplateApi<FormulaDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập khác.", false, 0, 0, 0, 0));
                //}

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.Formula.GetAllAsync(0, 0);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<FormulaDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.Formula.InsertAsync(FormulaDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới Formula: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới Formula");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPut("updateFormula/{id}")]
        public async Task<IActionResult> UpdateFormula(Guid id, FormulaModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return Ok(new TemplateApi<FormulaDTO>(null, null, "Tên không được để trống.", false, 0, 0, 0, 0));
            }

            //var appFieldsUsingFormula = await _unitOfWork.AppField.GetAllAppFieldByFormulaIdAsync(id);
            //bool isFormulaUsed = false;
            //if (appFieldsUsingFormula.ListPayload != null)
            //{
            //    isFormulaUsed = appFieldsUsingFormula.ListPayload.Any(x => x.FormulaId == id);
            //}

            //var FormulaInfo = await _unitOfWork.Formula.GetByIdAsync(id);
            //var currentFormula = FormulaInfo.Payload;

            //if (isFormulaUsed && currentFormula != null)
            //{
            //    if (model.Name != currentFormula.Name)
            //    {
            //        return Ok(new TemplateApi<FormulaDTO>(null, null, "Không thể thay đổi TÊN của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //    else
            //    {
            //        return Ok(new TemplateApi<FormulaDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var allCategories = await _unitOfWork.Formula.GetAllAsync(0, 0);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<FormulaDTO>(null, null, "Tên đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            //model.FormulaCode = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower());
            //string FormulaCode = model..Trim().ToLower();

            //var existingFormula = await _unitOfWork.Formula.GetAllAsync(0, 0);
            //if (existingFormula.ListPayload != null &&
            //    existingFormula.ListPayload.Any(x => !string.IsNullOrEmpty(x.FormulaCode) && x.FormulaCode.Trim().ToLower() == FormulaCode && x.Id != id))
            //{
            //    return Ok(new TemplateApi<FormulaDTO>(null, null, "Mã đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            //}

            var FormulaDTO = model.Adapt<FormulaDTO>();
            FormulaDTO.Modified = DateTime.Now;

            var result = await _unitOfWork.Formula.UpdateAsync(FormulaDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật Formula: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteFormula")]
        public async Task<IActionResult> DeleteFormula([FromBody] List<Guid> idsFormula)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            //foreach (var FormulaId in idsFormula)
            //{
            //    var appFieldsUsingFormula = await _unitOfWork.AppField.GetAllAppFieldByFormulaIdAsync(FormulaId);
            //    if (appFieldsUsingFormula.ListPayload != null && appFieldsUsingFormula.ListPayload.Any(x => x.FormulaId == FormulaId))
            //    {
            //        return Ok(new TemplateApi<FormulaDTO>(null, null, "Không thể xóa đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
            //    }
            //}

            var result = await _unitOfWork.Formula.RemoveListAsync(idsFormula, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa Formula: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
