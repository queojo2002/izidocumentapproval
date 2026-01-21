using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Category;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(IUnitOfWork unitOfWork, ILogger<CategoryController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpGet("getListCategories")]
        public async Task<IActionResult> GetListCategories([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? searchTerm = null)
        {
            var result = await _unitOfWork.Category.GetAllAsync(pageNumber, pageSize, searchTerm);
            _logger.LogInformation("Lấy danh sách Category: {message}", result.Message);
            return Ok(result);
        }

        [HttpPost("insertCategory")]
        public async Task<IActionResult> InsertCategory(CategoryModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var CategoryDTO = model.Adapt<CategoryDTO>();

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.CategoryName))
                {
                    return Ok(new TemplateApi<CategoryDTO>(null, null, "Tên danh mục không được để trống.", false, 0, 0, 0, 0));
                }

                // Tự động sinh mã CategoryCode từ CategoryName
                CategoryDTO.CategoryCode = HelperUtilities.GenerateSqlTableName(CategoryDTO.CategoryName.Trim().ToLower());

                string categoryCode = CategoryDTO.CategoryCode.Trim().ToLower();

                var existingCategory = await _unitOfWork.Category.GetAllAsync(0, 0);

                if (existingCategory.ListPayload != null &&
                    existingCategory.ListPayload.Any(x => !string.IsNullOrEmpty(x.CategoryCode) && x.CategoryCode.Trim().ToLower() == categoryCode))
                {
                    return Ok(new TemplateApi<CategoryDTO>(null, null, "Mã danh mục đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                // Kiểm tra trùng tên (nếu cần)
                var allCategories = await _unitOfWork.Category.GetAllAsync(0, 0, null);

                if (allCategories.ListPayload != null && allCategories.ListPayload.Any(x => x.CategoryName.Trim().ToLower() == model.CategoryName.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<CategoryDTO>(null, null, "Tên danh mục đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                var result = await _unitOfWork.Category.InsertAsync(CategoryDTO, idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới Category: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới Category");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        [HttpPost("activeListCategory")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> ActiveListCategory(List<Guid> idsCategory)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;


            var templateApi = await _unitOfWork.Category.ActiveListCategory(idsCategory, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);

            return Ok(templateApi);
        }

        [HttpPut("updateCategory/{id}")]
        public async Task<IActionResult> UpdateCategory(Guid id, CategoryModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            model.Id = id;

            if (string.IsNullOrWhiteSpace(model.CategoryName))
            {
                return Ok(new TemplateApi<CategoryDTO>(null, null, "Tên danh mục không được để trống.", false, 0, 0, 0, 0));
            }

            var appFieldsUsingCategory = await _unitOfWork.AppField.GetAllAppFieldByCategoryIdAsync(id);
            bool isCategoryUsed = false;
            if (appFieldsUsingCategory.ListPayload != null)
            {
                isCategoryUsed = appFieldsUsingCategory.ListPayload.Any(x => x.CategoryId == id);
            }

            var categoryInfo = await _unitOfWork.Category.GetByIdAsync(id);
            var currentCategory = categoryInfo.Payload;

            if (isCategoryUsed && currentCategory != null)
            {
                if (model.CategoryName != currentCategory.CategoryName)
                {
                    return Ok(new TemplateApi<CategoryDTO>(null, null, "Không thể thay đổi TÊN của danh mục đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
                }
                else
                {
                    return Ok(new TemplateApi<CategoryDTO>(null, null, "Không thể thay đổi TRẠNG THÁI của danh mục đã được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
                }
            }

            var allCategories = await _unitOfWork.Category.GetAllAsync(0, 0, null);
            if (allCategories.ListPayload != null &&
                allCategories.ListPayload.Any(x => x.CategoryName.Trim().ToLower() == model.CategoryName.Trim().ToLower() && x.Id != id))
            {
                return Ok(new TemplateApi<CategoryDTO>(null, null, "Tên danh mục đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            model.CategoryCode = HelperUtilities.GenerateSqlTableName(model.CategoryName.Trim().ToLower());
            string categoryCode = model.CategoryCode.Trim().ToLower();

            var existingCategory = await _unitOfWork.Category.GetAllAsync(0, 0);
            if (existingCategory.ListPayload != null &&
                existingCategory.ListPayload.Any(x => !string.IsNullOrEmpty(x.CategoryCode) && x.CategoryCode.Trim().ToLower() == categoryCode && x.Id != id))
            {
                return Ok(new TemplateApi<CategoryDTO>(null, null, "Mã danh mục đã tồn tại. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            var categoryDTO = model.Adapt<CategoryDTO>();

            var result = await _unitOfWork.Category.UpdateAsync(categoryDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Cập nhật Category: {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteCategory")]
        public async Task<IActionResult> DeleteCategory([FromBody] List<Guid> idsCategory)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            foreach (var categoryId in idsCategory)
            {
                var appFieldsUsingCategory = await _unitOfWork.AppField.GetAllAppFieldByCategoryIdAsync(categoryId);
                if (appFieldsUsingCategory.ListPayload != null && appFieldsUsingCategory.ListPayload.Any(x => x.CategoryId == categoryId))
                {
                    return Ok(new TemplateApi<CategoryDTO>(null, null, "Không thể xóa danh mục đang được sử dụng trong ứng dụng.", false, 0, 0, 0, 0));
                }
            }

            var result = await _unitOfWork.Category.RemoveListAsync(idsCategory, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa Category: {message}", result.Message);
            return Ok(result);
        }
    }
}