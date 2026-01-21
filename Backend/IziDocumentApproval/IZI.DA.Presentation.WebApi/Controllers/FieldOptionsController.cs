using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.FieldOption;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/FieldOptions")]
    [ApiController]
    public class FieldOptionsController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FieldOptionsController> _logger;

        #endregion
        #region ===[ Constructor ]=================================================================

        public FieldOptionsController(IUnitOfWork unitOfWork, ILogger<FieldOptionsController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion
        #region ===[ FieldOptionsController ]=================================================================
        [HttpGet("getListFieldOptions")]
        public async Task<IActionResult> GetListFieldOptions(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.FieldOption.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // GET: api/FieldOptions/getFieldOptionsById
        [HttpGet("getFieldOptionsById")]
        public async Task<IActionResult> GetFieldOptionsById(Guid idFieldOptions)
        {
            var templateApi = await _unitOfWork.FieldOption.GetByIdAsync(idFieldOptions);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getFieldOptionsByIdField")]
        public async Task<IActionResult> GetFieldOptionsByIdField(Guid idField)
        {
            var templateApi = await _unitOfWork.FieldOption.GetByIdField(idField);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        // HttpPost: /api/FieldOptions/insertFieldOptions
        [HttpPost("insertFieldOptions")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertFieldOptions(FieldOptionModel FieldOptionsModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var FieldOptionsDTO = FieldOptionsModel.Adapt<FieldOptionDTO>();

            FieldOptionsDTO.Id = Guid.NewGuid();

            var result = await _unitOfWork.FieldOption.InsertAsync(FieldOptionsDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        // HttpPut: api/FieldOptions/updateFieldOptions
        [HttpPut("updateFieldOptions")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateFieldOptions(FieldOptionModel FieldOptionsModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var FieldOptionsDTO = FieldOptionsModel.Adapt<FieldOptionDTO>();

            var result = await _unitOfWork.FieldOption.UpdateAsync(FieldOptionsDTO, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        // HttpDelete: /api/FieldOptions/deleteFieldOptions
        [HttpDelete("deleteFieldOptions")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteFieldOptions(List<Guid> idFieldOptions)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var result = await _unitOfWork.FieldOption.RemoveListAsync(idFieldOptions, idUserCurrent, nameUserCurrent);
            return Ok(result);
        }
        #endregion
    }
}
