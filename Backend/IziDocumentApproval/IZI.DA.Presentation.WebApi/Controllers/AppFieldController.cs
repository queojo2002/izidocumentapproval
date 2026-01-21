using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.App;
using IZI.DA.Presentation.Validation.Models.AppField;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/AppField")]
    [ApiController]
    public class AppFieldController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AppFieldController> _logger;
        #endregion

        #region ===[ Constructor ]=================================================================

        public AppFieldController(IUnitOfWork unitOfWork, ILogger<AppFieldController> logger, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _configuration = configuration;
        }

        #endregion
        #region ===[ AppFieldController ]=================================================================
        [HttpGet("getListAppField")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListAppField(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.AppField.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // GET: api/AppField/getAppFieldById
        [HttpGet("getAppFieldById")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetAppFieldById(Guid idAppField)
        {
            var templateApi = await _unitOfWork.AppField.GetByIdAsync(idAppField);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpGet("getAppFieldByAppCode")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetAppFieldByAppCode(string? appCode, int typeGet)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.AppField.GetAppFieldByAppCode(appCode, idUserCurrent, typeGet);

            return Ok(templateApi);
        }


        [HttpGet("getAppFieldByAppCodeHistory")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetAppFieldByAppCodeHistory(string? appCode)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.AppField.GetAppFieldByAppCodeHistory(appCode, idUserCurrent);

            return Ok(templateApi);
        }

        // GET: api/AppField/getCustomAppFieldByAppId
        [HttpGet("getCustomAppFieldByAppId")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetCustomAppFieldByAppId(Guid appId)
        {
            var templateApi = await _unitOfWork.AppField.GetCustomAppFieldByAppIdAsync(appId);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // GET: api/AppField/getAppFieldByAppId
        [HttpGet("getAppFieldByAppId")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetAppFieldByAppId(Guid appId)
        {
            var templateApi = await _unitOfWork.AppField.GetByAppIdAsync(appId);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // HttpPost: /api/AppField/insertAppField
        [HttpPost("insertAppField")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertAppField(AppFieldModel AppFieldModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            try
            {
                var appFieldDTO = AppFieldModel.Adapt<AppFieldDTO>();
                appFieldDTO.Id = Guid.NewGuid();
                appFieldDTO.CreatedAt = DateTime.Now;
                appFieldDTO.UpdatedAt = DateTime.Now;
                appFieldDTO.IsDelete = 0;

                if (appFieldDTO.AppId == Guid.Empty || appFieldDTO.FieldId == Guid.Empty)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng, trường dữ liệu không được để trống", false, 0, 0, 0, 0));
                }
                else if (string.IsNullOrEmpty(appFieldDTO.Name) || string.IsNullOrWhiteSpace(appFieldDTO.Name))
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Tên hiển thị của trường dữ liệu không được để trống", false, 0, 0, 0, 0));
                }
                else if (appFieldDTO.Sort < 0)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Thứ tự phải lớn hơn hoặc bằng 0", false, 0, 0, 0, 0));
                }

                appFieldDTO.Key = HelperUtilities.GenerateSqlColumnName(appFieldDTO.Name.Trim().ToLower());

                var appFields = await _unitOfWork.AppField.GetByAppIdAsync(appFieldDTO.AppId);

                var app = await _unitOfWork.App.GetByIdAsync(AppFieldModel.AppId);

                var field = await _unitOfWork.Field.GetByIdAsync(AppFieldModel.FieldId);

                if (field.Payload == null)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Trường dữ liệu không tồn tại", false, 0, 0, 0, 0));
                }
                else if (app.Payload == null)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng không tồn tại", false, 0, 0, 0, 0));
                }


                if (appFields.ListPayload != null && appFields.ListPayload.Where(x => x.Sort == AppFieldModel.Sort && x.AppId == appFieldDTO.AppId).ToList().Count != 0)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Vui lòng nhập số tự khác !", false, 0, 0, 0, 0));
                }
                else if (appFields.ListPayload?.Any(x => x.AppId == AppFieldModel.AppId && string.Equals(x.Key, AppFieldModel.Key, StringComparison.OrdinalIgnoreCase)) == true)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Vui lòng nhập Tên hiển thị khác !", false, 0, 0, 0, 0));
                }


                if (AppFieldModel.Sort == 0)
                {
                    if (appFields.ListPayload == null || appFields.ListPayload.Length <= 0)
                    {
                        appFieldDTO.Sort = 1;
                    }
                    else
                    {
                        var appField = appFields.ListPayload.Where(e => e.AppId == appFieldDTO.AppId).ToList();

                        appFieldDTO.Sort = appField.Count == 0 ? 1 : appField.Max(e => e.Sort) + 1;
                    }
                }



                if (field.Payload.Type == FieldTypeDTO.Dropdown || field.Payload.Type == FieldTypeDTO.Radio || field.Payload.Type == FieldTypeDTO.Checkbox)
                {
                    if (appFieldDTO.Options != null && appFieldDTO.Options.Any())
                    {
                        // Kiểm tra trùng Value
                        var duplicateValues = appFieldDTO.Options
                            .GroupBy(o => o.Value.Trim().ToLower())
                            .Where(g => g.Count() > 1)
                            .Select(g => g.Key)
                            .ToList();

                        if (duplicateValues.Any())
                        {
                            return Ok(new TemplateApi<AppFieldDTO>(
                                null,
                                null,
                                $"Không được có giá trị trùng lặp trong các lựa chọn, giá trị trùng lặp là: {string.Join(", ", duplicateValues)}",
                                false,
                                0, 0, 0, 0));
                        }

                        foreach (var opt in appFieldDTO.Options)
                        {
                            var fieldOption = new FieldOptionDTO
                            {
                                Id = Guid.NewGuid(),
                                AppFieldId = appFieldDTO.Id,
                                Label = opt.Label,
                                Value = opt.Value,
                                SortOrder = opt.SortOrder,
                                UpdatedAt = DateTime.Now,
                                CreatedAt = DateTime.Now
                            };

                            await _unitOfWork.FieldOption.InsertAsync(fieldOption, idUserCurrent, nameUserCurrent);
                        }
                    }
                    else
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Vui lòng thêm các lựa chọn cho trường dữ liệu này.", false, 0, 0, 0, 0));
                    }
                }
                else if (field.Payload.Type == FieldTypeDTO.Number)
                {
                    if (appFieldDTO.Min != null && appFieldDTO.Max != null)
                    {
                        try
                        {
                            int min = Convert.ToInt32(appFieldDTO.Min);
                            int max = Convert.ToInt32(appFieldDTO.Max);

                            if (min > max)
                            {
                                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Giá trị tối thiểu không được lớn hơn giá trị tối đa", false, 0, 0, 0, 0));
                            }
                        }
                        catch (OverflowException)
                        {
                            return Ok(new TemplateApi<AppFieldDTO>(null, null, "Giá trị vượt quá phạm vi số nguyên (±2,147,483,647)", false, 0, 0, 0, 0));
                        }
                        catch (FormatException)
                        {
                            return Ok(new TemplateApi<AppFieldDTO>(null, null, "Giá trị tối thiểu và tối đa phải là số nguyên hợp lệ", false, 0, 0, 0, 0));
                        }
                    }
                }
                else if (field.Payload.Type == FieldTypeDTO.Text || field.Payload.Type == FieldTypeDTO.TextArea)
                {
                    if (appFieldDTO.MaxLength < 0)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Số ký tự tối đa không được nhỏ hơn 0", false, 0, 0, 0, 0));
                    }
                    else if (appFieldDTO.Max > 3999)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Số ký tự tối đa không được vượt qua 4000", false, 0, 0, 0, 0));
                    }
                }
                else if (field.Payload.Type == FieldTypeDTO.Decimal)
                {
                    int precision = appFieldDTO.Precision ?? 18;
                    int scale = appFieldDTO.Scale ?? 2;

                    if (precision < scale || precision < 1 || scale < 0)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Độ chính xác và độ thập phân không hợp lệ !", false, 0, 0, 0, 0));
                    }
                    else if (precision > 38 || scale > 38)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Độ chính xác và độ thập phân không được vượt quá 38 !", false, 0, 0, 0, 0));
                    }
                }
                else if (field.Payload.Type == FieldTypeDTO.Calculate)
                {
                    if (string.IsNullOrEmpty(appFieldDTO.Expression) || string.IsNullOrWhiteSpace(appFieldDTO.Expression))
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Biểu thức tính toán không được để trống", false, 0, 0, 0, 0));
                    }

                    var resultExpression = HelperUtilities.ParseFormula(appFieldDTO.Expression);

                    if (!resultExpression.IsValid)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Biểu thức tính toán không hợp lệ", false, 0, 0, 0, 0));
                    }

                    foreach (var key in resultExpression.Columns)
                    {
                        var checkField = await _unitOfWork.AppField.IsCalculableFieldAsync(key);

                        if (!checkField)
                        {
                            return Ok(new TemplateApi<AppFieldDTO>(null, null, $"Trường dữ liệu [{key}] không hỗ trợ tính toán", false, 0, 0, 0, 0));
                        }
                    }
                }
                else if (field.Payload.Type == FieldTypeDTO.Details)
                {
                    if (!appFieldDTO.AppIdDetails.HasValue)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng chi tiết không được để trống", false, 0, 0, 0, 0));
                    }

                    var detailApp = await _unitOfWork.App.GetByIdAsync(appFieldDTO.AppIdDetails.Value);

                    if (detailApp.Payload == null)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng chi tiết không tồn tại", false, 0, 0, 0, 0));
                    }
                    else if (detailApp.Payload.AppCode == app.Payload.AppCode)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng chi tiết không được trùng với ứng dụng chính", false, 0, 0, 0, 0));
                    }
                }
                else if (field.Payload.Type == FieldTypeDTO.Lookup)
                {
                    if (appFieldDTO.AppIdLookup.HasValue && appFieldDTO.AppIdLookup.Value == appFieldDTO.AppId)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng đích không được trùng với ứng dụng hiện tại", false, 0, 0, 0, 0));
                    }
                }
                else if (field.Payload.Type == FieldTypeDTO.Category)
                {
                    if (!appFieldDTO.CategoryId.HasValue)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Vui lòng chọn danh mục cần sử dụng.", false, 0, 0, 0, 0));
                    }

                    var categorys = await _unitOfWork.Category.GetByIdAsync(appFieldDTO.CategoryId.Value);

                    if (categorys == null)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Danh mục không tồn tại trong hệ thống.", false, 0, 0, 0, 0));
                    }
                }

                var result = await _unitOfWork.AppField.InsertAsync(appFieldDTO, idUserCurrent, nameUserCurrent);

                _logger.LogInformation("Thành công : {message}", result.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi insert AppField");

                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Có lỗi xảy ra khi thêm trường dữ liệu.", false, 0, 0, 0, 0));
            }
        }

        // HttpPut: api/AppField/updateAppField
        [HttpPut("updateAppField")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateAppField(AppFieldModel AppFieldModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var appFieldDTO = AppFieldModel.Adapt<AppFieldDTO>();
            appFieldDTO.UpdatedAt = DateTime.Now;
            appFieldDTO.IsDelete = 0;

            var app = await _unitOfWork.App.GetByIdAsync(appFieldDTO.AppId);

            var field = await _unitOfWork.Field.GetByIdAsync(appFieldDTO.FieldId);

            var appFields = await _unitOfWork.AppField.GetByIdAsync(appFieldDTO.Id);

            if (field.Payload == null)
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Trường dữ liệu không tồn tại", false, 0, 0, 0, 0));
            }
            else if (app.Payload == null)
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng không tồn tại", false, 0, 0, 0, 0));
            }
            else if (appFields.Payload == null)
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Trường dữ liệu không tồn tại", false, 0, 0, 0, 0));
            }

            if (field.Payload.Type == FieldTypeDTO.Dropdown || field.Payload.Type == FieldTypeDTO.Radio || field.Payload.Type == FieldTypeDTO.Checkbox)
            {
                if (appFieldDTO.Options != null && appFieldDTO.Options.Any())
                {
                    var duplicateValues = appFieldDTO.Options.GroupBy(o => o.Value.Trim().ToLower()).Where(g => g.Count() > 1).Select(g => g.Key).ToList();

                    if (duplicateValues.Any())
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, $"Không được có giá trị trùng lặp trong các lựa chọn, giá trị trùng lặp là: {string.Join(", ", duplicateValues)}", false, 0, 0, 0, 0));
                    }
                }
                else
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Vui lòng thêm các lựa chọn cho trường dữ liệu này.", false, 0, 0, 0, 0));
                }
            }
            else if (field.Payload.Type == FieldTypeDTO.Number)
            {
                if (appFieldDTO.Min != null && appFieldDTO.Max != null)
                {
                    try
                    {
                        int min = Convert.ToInt32(appFieldDTO.Min);
                        int max = Convert.ToInt32(appFieldDTO.Max);

                        if (min > max)
                        {
                            return Ok(new TemplateApi<AppFieldDTO>(null, null, "Giá trị tối thiểu không được lớn hơn giá trị tối đa", false, 0, 0, 0, 0));
                        }
                    }
                    catch (OverflowException)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Giá trị vượt quá phạm vi số nguyên (±2,147,483,647)", false, 0, 0, 0, 0));
                    }
                    catch (FormatException)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Giá trị tối thiểu và tối đa phải là số nguyên hợp lệ", false, 0, 0, 0, 0));
                    }
                }
            }
            else if (field.Payload.Type == FieldTypeDTO.Text || field.Payload.Type == FieldTypeDTO.TextArea || field.Payload.Type == FieldTypeDTO.Email)
            {
                if (appFieldDTO.MaxLength < 0)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Số ký tự tối đa không được nhỏ hơn 0", false, 0, 0, 0, 0));
                }
                else if (appFieldDTO.Max > 3999)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Số ký tự tối đa không được vượt qua 4000", false, 0, 0, 0, 0));
                }
            }
            else if (field.Payload.Type == FieldTypeDTO.Decimal)
            {
                int precision = appFieldDTO.Precision ?? 18;
                int scale = appFieldDTO.Scale ?? 2;

                if (precision < scale || precision < 1 || scale < 0)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Độ chính xác và độ thập phân không hợp lệ !", false, 0, 0, 0, 0));
                }
                else if (precision > 38 || scale > 38)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Độ chính xác và độ thập phân không được vượt quá 38 !", false, 0, 0, 0, 0));
                }
            }
            else if (field.Payload.Type == FieldTypeDTO.Calculate)
            {
                if (string.IsNullOrEmpty(appFieldDTO.Expression) || string.IsNullOrWhiteSpace(appFieldDTO.Expression))
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Biểu thức tính toán không được để trống", false, 0, 0, 0, 0));
                }

                var resultExpression = HelperUtilities.ParseFormula(appFieldDTO.Expression);

                if (!resultExpression.IsValid)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Biểu thức tính toán không hợp lệ", false, 0, 0, 0, 0));
                }

                foreach (var key in resultExpression.Columns)
                {
                    var checkField = await _unitOfWork.AppField.IsCalculableFieldAsync(key);

                    if (!checkField)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, $"Trường dữ liệu [{key}] không hỗ trợ tính toán", false, 0, 0, 0, 0));
                    }
                }
            }
            else if (field.Payload.Type == FieldTypeDTO.Lookup)
            {
                if (appFieldDTO.AppIdLookup.HasValue && appFieldDTO.AppIdLookup.Value == appFieldDTO.AppId)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng đích không được trùng với ứng dụng hiện tại", false, 0, 0, 0, 0));
                }
            }
            else if (field.Payload.Type == FieldTypeDTO.Category)
            {
                if (!appFieldDTO.CategoryId.HasValue)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Vui lòng chọn danh mục cần sử dụng.", false, 0, 0, 0, 0));
                }

                var categorys = await _unitOfWork.Category.GetByIdAsync(appFieldDTO.CategoryId.Value);

                if (categorys == null)
                {
                    return Ok(new TemplateApi<AppFieldDTO>(null, null, "Danh mục không tồn tại trong hệ thống.", false, 0, 0, 0, 0));
                }
            }

            var result = await _unitOfWork.AppField.UpdateAsync(appFieldDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);

            return Ok(result);
        }

        // HttpDelete: /api/AppField/deleteAppField
        [HttpDelete("deleteAppField")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteAppField(List<Guid> idsAppField)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var appFieldSectionFields = await _unitOfWork.AppFieldSectionField.GetAllAsync(0, 0);

            List<AppLogDTO> appLogs = new List<AppLogDTO>();

            foreach (var idAppField in idsAppField)
            {
                var appField = await _unitOfWork.AppField.GetByIdAsync(idAppField);

                if (appField.Payload == null) continue;

                var app = await _unitOfWork.App.GetByIdAsync(appField.Payload.AppId);

                var field = await _unitOfWork.Field.GetByIdAsync(appField.Payload.FieldId);

                if (field.Payload == null) continue;

                if (app?.Payload == null) continue;


                if (appFieldSectionFields.ListPayload != null && appFieldSectionFields.ListPayload.Count() > 0)
                {
                    var appFieldSectionField = appFieldSectionFields.ListPayload.Where(e => e.AppFieldId == appField.Payload.Id).FirstOrDefault();

                    if (appFieldSectionField != null)
                    {
                        return Ok(new TemplateApi<AppFieldDTO>(null, null, "Có trường dữ liệu đang được chia phần nên không thể xóa !", false, 0, 0, 0, 0));
                    }
                }
            }

            var result = await _unitOfWork.AppField.RemoveListAsync(idsAppField, idUserCurrent, nameUserCurrent);

            return Ok(result);
        }


        [HttpPost("insertData")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertData([FromBody] InsertDataRequest request)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            var listUser = _unitOfWork.User.GetByIdAsync(idUserCurrent).Result;
            var result = request.Data;

            foreach (var kvp in result)
            {
                result[kvp.Key] = HelperUtilities.ConvertJsonElementToObject(kvp.Value);
            }


            if (!result.ContainsKey("appId") || string.IsNullOrWhiteSpace(result["appId"]?.ToString()))
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng không hợp lệ!", false, 0, 0, 0, 0));
            }

            if (!Guid.TryParse(result["appId"]?.ToString(), out Guid appId))
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng không hợp lệ!", false, 0, 0, 0, 0));
            }

            var app = await _unitOfWork.App.GetByIdAsync(appId);
            var generalJournalsDraftMapping = await _unitOfWork.GeneralJournalsDraftMapping.GetByAppId(appId);
            List<object> detailList = new();
            var detailField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Details" && x.AppId == appId);
            if (detailField != null && result.TryGetValue(detailField.AppFiledKey ?? "", out var detailListObj) && detailListObj is List<object> list)
            {
                detailList = list;
            }
            if (app == null || app.Payload == null)
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng không tồn tại.", false, 0, 0, 0, 0));
            }

            var appField = await _unitOfWork.AppField.GetByAppIdAsync(appId);

            var appFieldTemp = await _unitOfWork.AppFieldSectionField.GetAllAppFieldSectionFieldByAppId(appId);

            if (appField.ListPayload == null)
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Chưa cấu hình trường dữ liệu cho ứng dụng này. Vui lòng thêm các trường dữ liệu trước.", false, 0, 0, 0, 0));
            }
            else if (appFieldTemp.ListPayload == null)
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Chưa chia phần cho các trường dữ liệu. Vui lòng thực hiện chia phần trước.", false, 0, 0, 0, 0));
            }

            if (appField.ListPayload.Count() != appFieldTemp.ListPayload.Count())
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Một số trường dữ liệu chưa được đưa vào phần hiển thị. Vui lòng kiểm tra và đảm bảo tất cả trường đã được chia phần.", false, 0, 0, 0, 0));
            }

            try
            {

                var resultInsertDataInApp = await _unitOfWork.App.InsertDataInAppAsync(result, app.Payload, idUserCurrent, nameUserCurrent);

                if (!resultInsertDataInApp.Success)
                {
                    _logger.LogError("Có lỗi khi thêm mới dữ liệu vào ứng dụng. Vui lòng liên hệ Admin. Item Id: " + result["Id"].ToString());

                    return Ok(new TemplateApi<AppFieldDTO>(null, null, resultInsertDataInApp.Message, false, 0, 0, 0, 0));
                }

                var itemId = resultInsertDataInApp?.Payload?.Data["Id"].ToString();

                if (app?.Payload?.IsMapping == true)
                {
                    var documentNoField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentNo" && x.AppId == appId);
                    var descriptionField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Description" && x.AppId == appId);
                    var documentDateField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentDate" && x.AppId == appId);
                    var dateOfPeriodField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DateOfPeriod" && x.AppId == appId);
                    var totalAmountField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "TotalAmount" && x.AppId == appId);
                    var vatPercentField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "VATPercent" && x.AppId == appId);

                    var mapping = new GeneralJournalsDraftDTO
                    {
                        Id = Guid.NewGuid(),
                        AppId = appId,
                        DocumentNo = documentNoField != null && result.ContainsKey(documentNoField.AppFiledKey ?? "")
                            ? result[documentNoField.AppFiledKey ?? ""]?.ToString() : "",
                        Description = descriptionField != null && result.ContainsKey(descriptionField.AppFiledKey ?? "")
                            ? result[descriptionField.AppFiledKey ?? ""]?.ToString() : "",

                        DocumentDate = documentDateField != null && result.ContainsKey(documentDateField.AppFiledKey ?? "")
                            ? DateTime.TryParse(result[documentDateField.AppFiledKey ?? ""]?.ToString(), out var docDate) ? docDate : DateTime.Now
                            : DateTime.Now,

                        DateOfPeriod = dateOfPeriodField != null && result.ContainsKey(dateOfPeriodField.AppFiledKey ?? "")
                            ? DateTime.TryParse(result[dateOfPeriodField.AppFiledKey ?? ""]?.ToString(), out var datePeriod) ? datePeriod : DateTime.Now
                            : DateTime.Now,
                        TotalAmount = totalAmountField != null && result.ContainsKey(totalAmountField.AppFiledKey ?? "")
                        ? decimal.TryParse(result[totalAmountField.AppFiledKey ?? ""]?.ToString(), out var totalAmt) ? totalAmt : 0 : 0,
                        VATPercent = vatPercentField != null && result.ContainsKey(vatPercentField.AppFiledKey ?? "")
                        ? decimal.TryParse(result[vatPercentField.AppFiledKey ?? ""]?.ToString(), out var vat) ? vat : 0 : 0,
                        KhId = null,
                        DepartmentId = listUser.Payload.UnitId,
                        Created = DateTime.Now,
                        Modified = DateTime.Now,
                        CreatedById = idUserCurrent,
                        ModifiedById = idUserCurrent,
                        CreatedBy = nameUserCurrent,
                        ModifiedBy = nameUserCurrent,
                        CreatedByFullName = nameUserCurrent,
                        ModifiedByFullName = nameUserCurrent,
                        Status = 0,
                        IdTableNew = itemId != null ? new Guid(itemId) : Guid.Empty,
                    };

                    if (detailField != null)
                    {
                        var listApp = await _unitOfWork.AppField.GetAllAsync(0, 0);
                        var idAppDetail = listApp?.ListPayload?.FirstOrDefault(x => x.Key?.Equals(detailField.AppFiledKey, StringComparison.OrdinalIgnoreCase) == true);
                        var generalJournalsDraftMappingDetail = await _unitOfWork.GeneralJournalsDraftMapping.GetByAppId(idAppDetail.AppIdDetails ?? Guid.Empty);
                        var documentNoDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentNo" && x.AppId == idAppDetail?.AppIdDetails);
                        var descriptionDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Description" && x.AppId == idAppDetail?.AppIdDetails);
                        var documentDateDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentDate" && x.AppId == idAppDetail?.AppIdDetails);
                        var dateOfPeriodDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DateOfPeriod" && x.AppId == idAppDetail?.AppIdDetails);
                        var AmountDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Amount" && x.AppId == idAppDetail?.AppIdDetails);

                        foreach (var item in detailList)
                        {
                            var json = JsonSerializer.Serialize(item);
                            var detailDict = JsonSerializer.Deserialize<Dictionary<string, object>>(json);

                            if (detailDict == null) continue;

                            var mappingDetail = new GeneralJournalDraftDetailsDTO
                            {
                                Id = Guid.NewGuid(),
                                GeneralJournalId = mapping.Id,
                                DocumentNo = documentNoDetail != null && detailDict.ContainsKey(documentNoDetail.AppFiledKey ?? "")
                                    ? detailDict[documentNoDetail.AppFiledKey ?? ""]?.ToString() : "",
                                Description = descriptionDetail != null && detailDict.ContainsKey(descriptionDetail.AppFiledKey ?? "")
                                    ? detailDict[descriptionDetail.AppFiledKey ?? ""]?.ToString() : "",
                                DocumentDate = documentDateDetail != null && detailDict.ContainsKey(documentDateDetail.AppFiledKey ?? "") &&
                                               DateTime.TryParse(detailDict[documentDateDetail.AppFiledKey ?? ""]?.ToString(), out var docDate1)
                                               ? docDate1 : DateTime.Now,
                                DateOfPeriod = dateOfPeriodDetail != null && detailDict.ContainsKey(dateOfPeriodDetail.AppFiledKey ?? "") &&
                                               DateTime.TryParse(detailDict[dateOfPeriodDetail.AppFiledKey ?? ""]?.ToString(), out var datePeriod1)
                                               ? datePeriod1 : DateTime.Now,
                                Amount = AmountDetail != null && detailDict.ContainsKey(AmountDetail.AppFiledKey ?? "") &&
                                         decimal.TryParse(detailDict[AmountDetail.AppFiledKey ?? ""]?.ToString(), out var amt)
                                         ? amt : 0,
                                KhId = mapping.KhId,
                                IsDeleted = false,
                                DepartmentId = listUser.Payload.UnitId,
                                Created = DateTime.Now,
                                Modified = DateTime.Now,
                                CreatedById = idUserCurrent,
                                CreatedBy = nameUserCurrent,
                                CreatedByFullName = nameUserCurrent,
                            };

                            await _unitOfWork.GeneralJournalDraftDetails.InsertAsync(mappingDetail, idUserCurrent, nameUserCurrent);
                        }
                    }

                    await _unitOfWork.GeneralJournalsDraftr.InsertAsync(mapping, idUserCurrent, nameUserCurrent);
                }

                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Thêm dữ liệu thành công", true, 0, 0, 0, 0));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi insert dữ liệu động");

                return Ok(new TemplateApi<AppFieldDTO>(null, null, ex.Message, false, 0, 0, 0, 0));
            }
        }

        [HttpPost("updateData")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateData([FromBody] InsertDataRequest request)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            var listUser = _unitOfWork.User.GetByIdAsync(idUserCurrent).Result;
            var result = request.Data;

            foreach (var kvp in result)
            {
                result[kvp.Key] = HelperUtilities.ConvertJsonElementToObject(kvp.Value);
            }

            if (!result.ContainsKey("appId") || string.IsNullOrWhiteSpace(result["appId"]?.ToString()))
            {
                return BadRequest("Thiếu hoặc sai định dạng appId");
            }

            if (!Guid.TryParse(result["appId"]?.ToString(), out Guid appId))
            {
                return BadRequest("appId không hợp lệ");
            }
            var idTableNew = result["idTableNew"]?.ToString();
            var listAppForwarding = await _unitOfWork.AppForwarding.GetAllByAppIdAsync(0, 0, appId, new Guid(idTableNew ?? ""));
            var app = await _unitOfWork.App.GetByIdAsync(appId);
            if (listAppForwarding?.ListPayload != null && listAppForwarding.ListPayload.Any(x => x.ToUserId == idUserCurrent))
            {
                return Ok(new TemplateApi<AppForwardingDTO>(null, null, "Người dùng không có quyền chỉnh sửa!", false, 0, 0, 0, 0));
            }


            //if (app?.Payload?.IsMapping == true)
            //{
            //    var generalJournalsDraftMapping = await _unitOfWork.GeneralJournalsDraftMapping.GetByAppId(appId);

            //    var listByIdTableNew = await _unitOfWork.GeneralJournalsDraftr.GetByByIdTableNew(new Guid(idTableNew ?? ""));
            //    var documentNoField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentNo" && x.AppId == appId);
            //    var descriptionField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Description" && x.AppId == appId);
            //    var documentDateField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentDate" && x.AppId == appId);
            //    var dateOfPeriodField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DateOfPeriod" && x.AppId == appId);
            //    var totalAmountField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "TotalAmount" && x.AppId == appId);
            //    var vatPercentField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "VATPercent" && x.AppId == appId);
            //    var khIdField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "KhId" && x.AppId == appId);
            //    var detailField = generalJournalsDraftMapping.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Details" && x.AppId == appId);
            //    var mapping = new GeneralJournalsDraftDTO
            //    {
            //        IdTableNew = new Guid(idTableNew ?? ""),
            //        DocumentNo = documentNoField != null && result.ContainsKey(documentNoField.AppFiledKey ?? "")
            //            ? result[documentNoField.AppFiledKey ?? ""]?.ToString() : "",
            //        Description = descriptionField != null && result.ContainsKey(descriptionField.AppFiledKey ?? "")
            //            ? result[descriptionField.AppFiledKey ?? ""]?.ToString() : "",

            //        DocumentDate = documentDateField != null && result.ContainsKey(documentDateField.AppFiledKey ?? "")
            //            ? DateTime.TryParse(result[documentDateField.AppFiledKey ?? ""]?.ToString(), out var docDate) ? docDate : DateTime.Now
            //            : DateTime.Now,

            //        DateOfPeriod = dateOfPeriodField != null && result.ContainsKey(dateOfPeriodField.AppFiledKey ?? "")
            //            ? DateTime.TryParse(result[dateOfPeriodField.AppFiledKey ?? ""]?.ToString(), out var datePeriod) ? datePeriod : DateTime.Now
            //            : DateTime.Now,
            //        TotalAmount = totalAmountField != null && result.ContainsKey(totalAmountField.AppFiledKey ?? "")
            //        ? decimal.TryParse(result[totalAmountField.AppFiledKey ?? ""]?.ToString(), out var totalAmt) ? totalAmt : 0 : 0,
            //        VATPercent = vatPercentField != null && result.ContainsKey(vatPercentField.AppFiledKey ?? "")
            //        ? decimal.TryParse(result[vatPercentField.AppFiledKey ?? ""]?.ToString(), out var vat) ? vat : 0 : 0,
            //        KhId = khIdField != null && result.ContainsKey(khIdField.AppFiledKey ?? "")
            //            ? Guid.TryParse(result[khIdField.AppFiledKey ?? ""]?.ToString(), out var khId) ? khId : Guid.Empty : Guid.Empty,
            //    };
            //    if (detailField != null
            //     && !string.IsNullOrEmpty(detailField.AppFiledKey)
            //     && result.TryGetValue(detailField.AppFiledKey, out var detailListObj)
            //     && detailListObj is List<object> detailList)
            //    {
            //        var listApp = await _unitOfWork.AppField.GetAllAsync(0, 0);
            //        var idAppDetail = listApp?.ListPayload?.FirstOrDefault(x => x.Key?.Equals(detailField.AppFiledKey, StringComparison.OrdinalIgnoreCase) == true);
            //        var generalJournalsDraftMappingDetail = await _unitOfWork.GeneralJournalsDraftMapping.GetByAppId(idAppDetail.AppIdDetails ?? Guid.Empty);
            //        var documentNoDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentNo" && x.AppId == idAppDetail?.AppIdDetails);
            //        var descriptionDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Description" && x.AppId == idAppDetail?.AppIdDetails);
            //        var documentDateDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DocumentDate" && x.AppId == idAppDetail?.AppIdDetails);
            //        var dateOfPeriodDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "DateOfPeriod" && x.AppId == idAppDetail?.AppIdDetails);
            //        var AmountDetail = generalJournalsDraftMappingDetail.ListPayload.FirstOrDefault(x => x.GeneralJournalsDraftByFieldCode == "Amount" && x.AppId == idAppDetail?.AppIdDetails);
            //        foreach (var item in detailList)
            //        {
            //            var json = JsonSerializer.Serialize(item);
            //            var detailDict = JsonSerializer.Deserialize<Dictionary<string, object>>(json);

            //            if (detailDict == null) continue;
            //            Guid? itemId = null;
            //            if (detailDict.ContainsKey("Id") &&
            //                Guid.TryParse(detailDict["Id"]?.ToString(), out var parsedId) &&
            //                parsedId != Guid.Empty)
            //            {
            //                itemId = parsedId;
            //            }
            //            var mappingDetail = new GeneralJournalDraftDetailsDTO
            //            {
            //                Id = Guid.NewGuid(),
            //                GeneralJournalId = listByIdTableNew.Payload.Id,
            //                DocumentNo = documentNoDetail != null && detailDict.ContainsKey(documentNoDetail.AppFiledKey ?? "") ? detailDict[documentNoDetail.AppFiledKey ?? ""]?.ToString() : "",
            //                Description = descriptionDetail != null && detailDict.ContainsKey(descriptionDetail.AppFiledKey ?? "") ? detailDict[descriptionDetail.AppFiledKey ?? ""]?.ToString() : "",
            //                DocumentDate = documentDateDetail != null && detailDict.ContainsKey(documentDateDetail.AppFiledKey ?? "") && DateTime.TryParse(detailDict[documentDateDetail.AppFiledKey ?? ""]?.ToString(), out var docDate1) ? docDate1 : DateTime.Now,
            //                DateOfPeriod = dateOfPeriodDetail != null && detailDict.ContainsKey(dateOfPeriodDetail.AppFiledKey ?? "") && DateTime.TryParse(detailDict[dateOfPeriodDetail.AppFiledKey ?? ""]?.ToString(), out var datePeriod1) ? datePeriod1 : DateTime.Now,
            //                Amount = AmountDetail != null && detailDict.ContainsKey(AmountDetail.AppFiledKey ?? "") && decimal.TryParse(detailDict[AmountDetail.AppFiledKey ?? ""]?.ToString(), out var amt) ? amt : 0,
            //                KhId = mapping.KhId,
            //                DepartmentId = listUser.Payload.UnitId,
            //                Created = DateTime.Now,
            //                Modified = DateTime.Now,
            //                ModifiedById = idUserCurrent,
            //                ModifiedBy = nameUserCurrent,
            //                CreatedByFullName = nameUserCurrent,
            //            };
            //            if (itemId.HasValue)
            //            {
            //                await _unitOfWork.GeneralJournalDraftDetails.UpdateByGeneralJournalIdAsync(mappingDetail, idUserCurrent, nameUserCurrent);
            //            }
            //            else
            //            {
            //                await _unitOfWork.GeneralJournalDraftDetails.InsertAsync(mappingDetail, idUserCurrent, nameUserCurrent);
            //            }
            //        }

            //    }
            //    await _unitOfWork.GeneralJournalsDraftr.UpdateByTableNewAsync(mapping, idUserCurrent, nameUserCurrent);
            //}


            if (app == null || app.Payload == null)
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Ứng dụng không tồn tại.", false, 0, 0, 0, 0));
            }

            var appField = await _unitOfWork.AppField.GetByAppIdAsync(appId);

            var appFieldTemp = await _unitOfWork.AppFieldSectionField.GetAllAppFieldSectionFieldByAppId(appId);

            if (appField.ListPayload == null)
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Chưa cấu hình trường dữ liệu cho ứng dụng này. Vui lòng thêm các trường dữ liệu trước.", false, 0, 0, 0, 0));
            }
            else if (appFieldTemp.ListPayload == null)
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Chưa chia phần cho các trường dữ liệu. Vui lòng thực hiện chia phần trước.", false, 0, 0, 0, 0));
            }

            if (appField.ListPayload.Count() != appFieldTemp.ListPayload.Count())
            {
                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Một số trường dữ liệu chưa được đưa vào phần hiển thị. Vui lòng kiểm tra và đảm bảo tất cả trường đã được chia phần.", false, 0, 0, 0, 0));
            }


            try
            {

                var resultUpdateDataInApp = await _unitOfWork.App.UpdateDataInAppAsync(result, app.Payload, idUserCurrent, nameUserCurrent);
                if (!resultUpdateDataInApp.Success)
                {
                    _logger.LogError("Có lỗi khi cập nhật dữ liệu vào ứng dụng. Vui lòng liên hệ Admin. Item Id: " + result["idTableNew"].ToString());

                    return Ok(new TemplateApi<AppFieldDTO>(null, null, resultUpdateDataInApp.Message, false, 0, 0, 0, 0));
                }

                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Chỉnh sửa dữ liệu thành công", true, 0, 0, 0, 0));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật dữ liệu động");

                return Ok(new TemplateApi<AppFieldDTO>(null, null, "Chỉnh sửa dữ liệu không thành công", false, 0, 0, 0, 0));
            }
        }

        [HttpGet("getAllProvincesWithWards")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetAllProvincesWithWards()
        {
            var result = await _unitOfWork.AppField.GetAllProvincesWithWardsAsync();
            return Ok(result);
        }



        [HttpGet]
        [Route("getFileByAppField")]
        public IActionResult GetFileByAppField(string? fileNameId, string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileNameId))
            {
                return BadRequest("Thiếu tên file.");
            }

            var filePath = Path.Combine(AppSettings.ServerFile, fileNameId);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Không tìm thấy file.");
            }

            var fileExtension = Path.GetExtension(fileNameId).TrimStart('.').ToLower();

            var fileBytes = System.IO.File.ReadAllBytes(filePath);

            var contentType = GetMimeType(fileExtension) ?? "application/octet-stream";

            var downloadFileName = string.IsNullOrWhiteSpace(fileName) ? Path.GetFileName(fileNameId) : fileName;

            var sanitizedFileName = string.Concat(downloadFileName.Normalize(NormalizationForm.FormD)
                .Where(c => char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark))
                .Replace(" ", "_");

            Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{sanitizedFileName}\"");

            return File(fileBytes, contentType);
        }

        [HttpGet("getAllUsers")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _unitOfWork.User.GetAllAsync(0, 0);
            return Ok(users);
        }

        private string? GetMimeType(string extension)
        {
            return extension switch
            {
                "jpg" or "jpeg" => "image/jpeg",
                "png" => "image/png",
                "gif" => "image/gif",
                "bmp" => "image/bmp",
                "svg" => "image/svg+xml",
                "pdf" => "application/pdf",
                "doc" => "application/msword",
                "docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "xls" => "application/vnd.ms-excel",
                "xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "ppt" => "application/vnd.ms-powerpoint",
                "pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                "txt" => "text/plain",
                "csv" => "text/csv",
                "json" => "application/json",
                "xml" => "application/xml",
                "zip" => "application/zip",
                "rar" => "application/vnd.rar",
                "7z" => "application/x-7z-compressed",
                "vsdx" => "application/vnd.ms-visio.drawing",
                _ => null
            };
        }



        #endregion
    }
}
