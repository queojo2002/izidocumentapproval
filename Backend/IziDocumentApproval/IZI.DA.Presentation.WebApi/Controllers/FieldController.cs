using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using FieldModel = IZI.DA.Presentation.Validation.Models.Field.FieldModel;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/field")]
    [ApiController]
    public class FieldController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FieldController> _logger;

        #endregion
        #region ===[ Constructor ]=================================================================

        public FieldController(IUnitOfWork unitOfWork, ILogger<FieldController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion
        #region ===[ FieldController ]=================================================================
        [HttpGet("getListField")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListField(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.Field.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // GET: api/Field/getFieldById
        [HttpGet("getFieldById")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetFieldById(Guid idField)
        {
            var templateApi = await _unitOfWork.Field.GetByIdAsync(idField);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // HttpPost: /api/Field/insertField
        [HttpPost("insertField")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertField(FieldModel fieldModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var fieldDTO = fieldModel.Adapt<FieldDTO>();

            fieldDTO.Id = Guid.NewGuid();
            fieldDTO.CreatedAt = DateTime.Now;
            fieldDTO.UpdatedAt = DateTime.Now;
            fieldDTO.Status = 1;

            var fields = await _unitOfWork.Field.GetAllAsync(0, 0);

            var normalizedName = fieldDTO.Name?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(normalizedName))
            {
                return Ok(new TemplateApi<FieldDTO>(null, null, "Tên hiển thị không hợp lệ.", false, 0, 0, 0, 0));
            }
            else if (fields != null && fields.ListPayload != null &&
                fields.ListPayload.Any(x => x.Name?.Trim().ToLower() == normalizedName))
            {
                return Ok(new TemplateApi<FieldDTO>(null, null, "Tên trường dữ liệu này đã tồn tại.", false, 0, 0, 0, 0));
            }
            else if (fields != null && fields.ListPayload != null &&
                fields.ListPayload.Any(x => x.Type == fieldDTO.Type))
            {
                return Ok(new TemplateApi<FieldDTO>(null, null, "Loại trường dữ liệu này đã tồn tại.", false, 0, 0, 0, 0));
            }


            var result = await _unitOfWork.Field.InsertAsync(fieldDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        // HttpPut: api/Field/updateField
        [HttpPut("updateField")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateField(FieldModel FieldModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var fieldDTO = FieldModel.Adapt<FieldDTO>();
            Guid idField = fieldDTO.Id;

            var normalizedName = fieldDTO.Name?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(normalizedName))
            {
                return Ok(new TemplateApi<FieldDTO>(null, null, "Tên hiển thị không hợp lệ.", false, 0, 0, 0, 0));
            }

            var fields = await _unitOfWork.Field.GetAllAsync(0, 0);

            if (fields == null || fields.ListPayload == null || !fields.ListPayload.Any(x => x.Id == idField))
            {
                return Ok(new TemplateApi<FieldDTO>(null, null, "Trường dữ liệu không tồn tại.", false, 0, 0, 0, 0));
            }
            else if (fields.ListPayload.Any(x => x.Name?.Trim().ToLower() == normalizedName && x.Id != idField))
            {
                return Ok(new TemplateApi<FieldDTO>(null, null, "Tên trường dữ liệu này đã tồn tại.", false, 0, 0, 0, 0));
            }
            else if (fields != null && fields.ListPayload != null &&
                fields.ListPayload.Any(x => x.Type == fieldDTO.Type))
            {
                return Ok(new TemplateApi<FieldDTO>(null, null, "Loại trường dữ liệu này đã tồn tại.", false, 0, 0, 0, 0));
            }


            var result = await _unitOfWork.Field.UpdateAsync(fieldDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        // HttpDelete: /api/Field/deleteField
        [HttpDelete("deleteField")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteField(List<Guid> idsField)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            if (idsField == null || !idsField.Any())
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Dữ liệu xóa không hợp lệ.", true, 0, 0, 0, 0));
            }

            var appFields = await _unitOfWork.AppField.GetAllAsync(0, 0);

            if (appFields != null && appFields.ListPayload != null)
            {
                foreach (var idField in idsField)
                {
                    var field = await _unitOfWork.Field.GetByIdAsync(idField);

                    var appField = appFields.ListPayload.FirstOrDefault(x => x.FieldId == idField);

                    if (field == null || field.Payload == null)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, $@"Trường dữ liệu với ID {idField} không tồn tại.", false, 0, 0, 0, 0));
                    }
                    else if (appField != null)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, $@"{field.Payload.Name} đã tồn tại dữ liệu trong hệ thống nên không thể xóa.", false, 0, 0, 0, 0));
                    }
                }
            }

            var result = await _unitOfWork.Field.RemoveListAsync(idsField, idUserCurrent, nameUserCurrent);

            return Ok(result);
        }
        #endregion
    }
}
