using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Delegate;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/delegate")]
    [ApiController]
    public class DelegateController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DelegateController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public DelegateController(IUnitOfWork unitOfWork, ILogger<DelegateController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll(int pageNumber, int pageSize)
        {
            var result = await _unitOfWork.Delegate.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("GetAll Delegate: {message}", result.Message);
            return Ok(result);
        }

        /// <summary>
        /// Lấy danh sách ủy quyền của user (FromUserId)
        /// </summary>
        [HttpGet("getByUserId")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var result = await _unitOfWork.Delegate.GetListDelegateByUserId(userId);
            _logger.LogInformation("Get Delegate By UserId: {message}", result.Message);
            return Ok(result);
        }

        /// <summary>
        /// Lấy chi tiết 1 bản ghi ủy quyền
        /// </summary>
        [HttpGet("getById")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _unitOfWork.Delegate.GetByIdAsync(id);
            _logger.LogInformation("Get Delegate By Id: {message}", result.Message);
            return Ok(result);
        }

        /// <summary>
        /// Thêm mới ủy quyền
        /// </summary>
        [HttpPost("insert")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> Insert(DelegateModel model)
        {
            try
            {
                var idUserCurrent = HttpContext.Items.ContainsKey("UserId")
                    ? (Guid)HttpContext.Items["UserId"]!
                    : Guid.Empty;

                var nameUserCurrent = HttpContext.Items.ContainsKey("UserName")
                    ? (string)HttpContext.Items["UserName"]!
                    : "system";

                var dto = model.Adapt<DelegateDTO>();
                dto.Created = DateTimeOffset.Now;
                dto.CreatedByFullName = nameUserCurrent;

                var result = await _unitOfWork.Delegate.InsertAsync(
                    dto,
                    idUserCurrent,
                    nameUserCurrent);

                _logger.LogInformation("Insert Delegate: {message}", result.Message);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới Delegate");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = ex.Message,
                    Detail = ex.StackTrace
                });
            }
        }

        /// <summary>
        /// Cập nhật ủy quyền
        /// </summary>
        [HttpPut("update/{id}")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> Update(Guid id, DelegateModel model)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId")
                ? (Guid)HttpContext.Items["UserId"]!
                : Guid.Empty;

            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName")
                ? (string)HttpContext.Items["UserName"]!
                : "system";

            model.Id = id;

            var dto = model.Adapt<DelegateDTO>();
            dto.Modified = DateTimeOffset.Now;
            dto.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.Delegate.UpdateAsync(
                dto,
                idUserCurrent,
                nameUserCurrent);

            _logger.LogInformation("Update Delegate: {message}", result.Message);
            return Ok(result);
        }

        #region ===[ DelegateController ]===========================================================

        /// <summary>
        /// Xóa danh sách ủy quyền
        /// </summary>
        [HttpDelete("delete")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> Delete([FromBody] List<Guid> ids)
        {
            var idUserCurrent = HttpContext.Items.ContainsKey("UserId")
                ? (Guid)HttpContext.Items["UserId"]!
                : Guid.Empty;

            var nameUserCurrent = HttpContext.Items.ContainsKey("UserName")
                ? (string)HttpContext.Items["UserName"]!
                : "system";

            var result = await _unitOfWork.Delegate.RemoveListAsync(
                ids,
                idUserCurrent,
                nameUserCurrent);

            _logger.LogInformation("Delete Delegate: {message}", result.Message);
            return Ok(result);
        }

        #endregion
    }
}
