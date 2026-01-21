using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/announcement")]
[ApiController]
public class AnnouncementController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AnnouncementController> _logger;

    public AnnouncementController(IUnitOfWork unitOfWork, ILogger<AnnouncementController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListAnnouncement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAnnouncement(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.Announcement.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getAnnouncementById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetAnnouncementById(Guid id)
    {
        var templateApi = await _unitOfWork.Announcement.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpPost("insertAnnouncement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertAnnouncement(AnnouncementDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Announcement.InsertAsync(model, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("updateAnnouncement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateAnnouncement(AnnouncementDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Announcement.UpdateAsync(model, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deleteAnnouncement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteAnnouncement(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Announcement.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

}

