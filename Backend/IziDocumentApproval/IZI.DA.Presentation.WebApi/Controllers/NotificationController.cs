using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Notification;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[ApiController]
[Route("api/v1/Notification")]
public class NotificationController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<NotificationController> _logger;
    private readonly INotificationRepository _notificationRepository;

    #endregion

    #region ===[ Constructor ]=================================================================

    public NotificationController(IUnitOfWork unitOfWork, ILogger<NotificationController> logger, INotificationRepository notificationRepository)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _notificationRepository = notificationRepository;
    }

    #endregion

    #region ===[ WorkflowAppController ]======================================================

    [HttpGet("getListNotificationByUserId")]
    public async Task<IActionResult> GetListNotificationByUserId(Guid userId, int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.Notification.GetAll(userId, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
    [HttpGet("getListNotification")]
    public async Task<IActionResult> GetListNotification(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.Notification.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getNotificationById")]
    public async Task<IActionResult> GetNotificationById(Guid id)
    {
        var templateApi = await _unitOfWork.Notification.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPut("updateNotification")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateNotification([FromBody] NotificationRequestModel notificationRequestModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var notificationDto = notificationRequestModel.Adapt<NotificationDTO>();

        var result = await _unitOfWork.Notification.UpdateAsync(notificationDto, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("removeListNotification")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> RemoveListNotification(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var result = await _unitOfWork.Notification.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("removeAllNotification")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> RemoveAllNotification()
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var result = await _unitOfWork.Notification.RemoveListByUserId(idUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("readAllNotification")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ReadAllNotification()
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var result = await _unitOfWork.Notification.UpdateSeenAllByUserId(idUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }


    #endregion
}
