using IZI.DA.Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/AppLog")]
    [ApiController]
    public class AppLogController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AppLogController> _logger;

        #endregion
        #region ===[ Constructor ]=================================================================

        public AppLogController(IUnitOfWork unitOfWork, ILogger<AppLogController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion
        #region ===[ AppController ]=================================================================
        [HttpGet("getListAppLog")]
        public async Task<IActionResult> GetListAppLog(int pageNumber, int pageSize)
        {
            var result = await _unitOfWork.AppLog.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", result.Message);
            _logger.LogInformation("Kết quả trả về: {@result}", result);
            return Ok(result);
        }
        #endregion
    }
}
