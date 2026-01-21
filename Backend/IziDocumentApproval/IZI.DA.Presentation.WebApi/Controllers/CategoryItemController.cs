using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Category;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/categories/{categoryId}/items")]
    public class CategoryItemController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryItemRepository _categoryItemRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<CategoryItemController> _logger;

        public CategoryItemController(
            IUnitOfWork unitOfWork,
            ICategoryItemRepository categoryItemRepository,
            ICategoryRepository categoryRepository,
            ILogger<CategoryItemController> logger)
        {
            _unitOfWork = unitOfWork;
            _categoryItemRepository = categoryItemRepository;
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        // GET /categories/{categoryId}/items
        [HttpGet("getListCategoryItem")]
        public async Task<IActionResult> GetListCategoryItem(Guid categoryId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _categoryItemRepository.GetByCategoryIdAsync(categoryId, pageNumber, pageSize);
            _logger.LogInformation("Lấy danh sách item: {message}", result.Message);
            return Ok(result);
        }

        // POST /categories/{categoryId}/items
        [HttpPost("insertCategoryItem")]
        public async Task<IActionResult> InsertCategoryItem(Guid categoryId, CategoryItemModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
                var CategoryItemDTO = model.Adapt<CategoryItemDTO>();

                model.CategoryId = categoryId;

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(model.Name))
                    return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Tên giá trị không được để trống.", false, 0, 0, 0, 0));


                // Tự động sinh mã Code từ Name
                model.Code = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower(), "CG_");
                string code = model.Code.Trim().ToLower();

                // Kiểm tra category tồn tại
                var category = await _categoryRepository.GetByIdAsync(categoryId);
                if (category.Payload == null)
                    return Ok(new TemplateApi<CategoryDTO>(null, null, "Danh mục này không tồn tại.", false, 0, 0, 0, 0));

                // Kiểm tra trùng mã (code) trong cùng category
                var allItems = await _categoryItemRepository.GetByCategoryIdAsync(categoryId, 0, 0);
                if (allItems.ListPayload != null &&
                    allItems.ListPayload.Any(x => !string.IsNullOrEmpty(x.Code) && x.Code.Trim().ToLower() == code))
                {
                    return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Mã giá trị này đã tồn tại trong danh mục này. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                // Kiểm tra trùng tên trong cùng category
                if (allItems.ListPayload != null &&
                    allItems.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Tên giá trị này đã tồn tại trong danh mục này. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
                }

                // Kiểm tra trùng value trong cùng category
                if (allItems.ListPayload != null &&
                    allItems.ListPayload.Any(x => x.Value.Trim().ToLower() == model.Value.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Giá trị này đã tồn tại trong danh mục này. Vui lòng nhập value khác.", false, 0, 0, 0, 0));
                }

                model.Id = Guid.NewGuid();
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                var result = await _categoryItemRepository.InsertAsync(model.Adapt<CategoryItemDTO>(), idUserCurrent, nameUserCurrent);
                _logger.LogInformation("Thêm mới item: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới CategoryItem");
                return StatusCode(500, new { Success = false, Message = ex.Message, Detail = ex.StackTrace });
            }
        }

        // PUT /categories/{categoryId}/items/{itemId}
        [HttpPut("updateCategoryItem/{itemId}")]
        public async Task<IActionResult> UpdateCategoryItem(Guid categoryId, Guid itemId, CategoryItemModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";
            var CategoryItemDTO = model.Adapt<CategoryItemDTO>();

            model.Id = itemId;
            model.CategoryId = categoryId;

            if (string.IsNullOrWhiteSpace(model.Name))
                return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Tên giá trị không được để trống.", false, 0, 0, 0, 0));


            // Tự động sinh mã Code từ Name
            model.Code = HelperUtilities.GenerateSqlTableName(model.Name.Trim().ToLower());
            string code = model.Code.Trim().ToLower();

            // Kiểm tra category tồn tại
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category.Payload == null)
                return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Danh mục này đã tồn tại.", false, 0, 0, 0, 0));


            // Kiểm tra item tồn tại
            var item = await _categoryItemRepository.GetByIdAsync(itemId);
            if (item.Payload == null)
                return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Giá trị này đã tồn tại", false, 0, 0, 0, 0));

            // Kiểm tra trùng mã (code) trong cùng category (trừ chính nó)
            var allItems = await _categoryItemRepository.GetByCategoryIdAsync(categoryId, 0, 0);
            if (allItems.ListPayload != null &&
                allItems.ListPayload.Any(x => !string.IsNullOrEmpty(x.Code) && x.Code.Trim().ToLower() == code && x.Id != itemId))
            {
                return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Mã này đã tồn tại trong danh mục này. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));

            }

            // Kiểm tra trùng tên trong cùng category (trừ chính nó)
            if (allItems.ListPayload != null &&
                allItems.ListPayload.Any(x => x.Name.Trim().ToLower() == model.Name.Trim().ToLower() && x.Id != itemId))
            {
                return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Tên này đã tồn tại trong danh mục này. Vui lòng nhập tên khác.", false, 0, 0, 0, 0));
            }

            // Kiểm tra trùng value trong cùng category
            if (allItems.ListPayload != null &&
                allItems.ListPayload.Any(x => x.Value.Trim().ToLower() == model.Value.Trim().ToLower() && x.Id != itemId))
            {
                return Ok(new TemplateApi<CategoryItemDTO>(null, null, "Giá trị này đã tồn tại trong danh mục này. Vui lòng nhập value khác.", false, 0, 0, 0, 0));
            }

            model.UpdatedAt = DateTime.Now;

            var result = await _categoryItemRepository.UpdateAsync(model.Adapt<CategoryItemDTO>(), idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Cập nhật item: {message}", result.Message);
            return Ok(result);
        }

        // DELETE /categories/{categoryId}/items/{itemId}
        [HttpDelete("deleteCategoryItem/{itemId}")]
        public async Task<IActionResult> DeleteCategoryItem(Guid categoryId, Guid itemId)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

            string appCode = string.Empty;

            var appField = await _unitOfWork.AppField.GetByIdCategoryAsync(categoryId);

            if (appField != null && appField.Payload != null)
            {
                var app = await _unitOfWork.App.GetByIdAsync(appField.Payload.AppId);

                if (app != null && app.Payload != null && !string.IsNullOrEmpty(app.Payload.AppCode))
                {
                    appCode = app.Payload.AppCode;
                }
            }

            var result = await _categoryItemRepository.RemoveListByAppAsync(new List<Guid> { itemId }, appCode, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Xóa item: {message}", result.Message);

            return Ok(result);
        }
    }
}