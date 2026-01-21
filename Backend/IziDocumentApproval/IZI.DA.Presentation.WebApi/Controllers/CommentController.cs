using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/comment")]
[ApiController]
public class CommentController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CommentController> _logger;

    public CommentController(IUnitOfWork unitOfWork, ILogger<CommentController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }


    [HttpGet("getListCommentByItemId")]
    public async Task<IActionResult> GetListCommentByItemId(Guid itemId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;


        var templateApi = await _unitOfWork.Comment.GetByItemIdAsync(itemId, idUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("toggleLike")]
    public async Task<IActionResult> ToggleLike(Guid commentId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

        var templateApi = await _unitOfWork.Comment.ToggleLikeAsync(commentId, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thêm mới Comment thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpPost("insertComment")]
    public async Task<IActionResult> InsertComment(CreateCommentDTO create)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

        var model = create.Adapt<CommentDTO>();

        var templateApi = await _unitOfWork.Comment.InsertAsync(model, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thêm mới Comment thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("updateComment")]
    public async Task<IActionResult> UpdateComment(EditCommentDTO edit)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

        var model = edit.Adapt<CommentDTO>();

        var templateApi = await _unitOfWork.Comment.UpdateAsync(model, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thêm mới Comment thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpDelete("deleteComment/{id}")]
    public async Task<IActionResult> DeleteComment(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

        var templateApi = await _unitOfWork.Comment.RemoveListAsync(new List<Guid> { id }, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thêm mới Comment thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


}

