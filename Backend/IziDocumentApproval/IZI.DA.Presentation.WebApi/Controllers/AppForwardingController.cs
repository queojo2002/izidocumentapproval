using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.AppForwarding;
using IZI.DA.Presentation.Validation.Models.DocumentForwarding;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/AppForwarding")]
    [ApiController]
    public class AppForwardingController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AppForwardingController> _logger;

        public AppForwardingController(IUnitOfWork unitOfWork, ILogger<AppForwardingController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        [HttpGet("getListAppForwarding")]
        public async Task<IActionResult> GetListDocumentForwarding(int pageNumber, int pageSize)
        {
            var result = await _unitOfWork.AppForwarding.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Lấy danh sách Category: {message}", result.Message);
            return Ok(result);
        }
        [HttpGet("getListAppForwardingByAppId")]
        public async Task<IActionResult> GetListAppForwardingByAppId(int pageNumber, int pageSize, Guid appId, Guid idTableNew)
        {
            var result = await _unitOfWork.AppForwarding.GetAllByAppIdAsync(pageNumber, pageSize,appId,idTableNew);
            _logger.LogInformation("Lấy danh sách Category: {message}", result.Message);
            return Ok(result);
        }

        [HttpPost("insertAppForwarding")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertDocumentForwarding(AppForwardingModel appForwardingModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
          
            var dto = appForwardingModel.Adapt<AppForwardingDTO>();
            
            var result = await _unitOfWork.AppForwarding.InsertAsync(dto, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        [HttpDelete("deleteAppForwarding")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteAppForwarding(List<Guid> ids)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
           
            var result = await _unitOfWork.AppForwarding.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);
            return Ok(result);
        }
        [HttpGet("getListAppForwardingLog")]
        public async Task<IActionResult> GetListAppForwardingLog(Guid itemId)
        {
            var result = await _unitOfWork.AppForWardingLog.GetAppLogByItemId(itemId);
            _logger.LogInformation("Thành công : {message}", result.Message);
            _logger.LogInformation("Kết quả trả về: {@result}", result);
            return Ok(result);
        }
    }
}
