using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Navigation;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[ApiController]
[Route("api/v1/navigation")]
public class NavigationController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<NavigationController> _logger;

    #endregion

    #region ===[ Constructor ]=================================================================

    public NavigationController(IUnitOfWork unitOfWork, ILogger<NavigationController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    #endregion

    #region ===[ NavigationController ]=================================================================

    // GET: api/Navigation/getListNavigationByToken
    [HttpGet("getListNavigationByToken")]
    [Authorize("USER")]
    public async Task<IActionResult> GetListNavigationByToken(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var templateApi = await _unitOfWork.Navigation.GetNavigationByIdUser(idUserCurrent, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
    [HttpGet("getListMappingMenuByUser")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListMappingMenuByUser()
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Navigation.GetListMappingMenuByUserAsync(idUserCurrent, nameUserCurrent);
        return Ok(result);
    }
    [HttpGet("getListAllMappingMenu")]
    public async Task<IActionResult> GetListAllMappingMenu()
    {

        var result = await _unitOfWork.Navigation.GetListAllMappingMenuByUserAsync();
        return Ok(result);
    }
    // GET: api/Navigation/getListNavigation
    [HttpGet("getListNavigation")]
    public async Task<IActionResult> GetListNavigation(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.Navigation.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getListNavigationByIdParent")]
    public async Task<IActionResult> GetListNavigationByIdParent(Guid id, int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.Navigation.GetAllByIdParent(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // GET: api/Navigation/getNavigationById
    [HttpGet("getNavigationById")]
    public async Task<IActionResult> GetNavigationById(Guid idNavigation)
    {
        var templateApi = await _unitOfWork.Navigation.GetByIdAsync(idNavigation);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // HttpPost: /api/Navigation/insertNavigation
    [HttpPost("insertNavigation")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertNavigation(NavigationModel navigationModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var NavigationDTO = navigationModel.Adapt<NavigationDTO>();

        NavigationDTO.Id = Guid.NewGuid();
        NavigationDTO.CreatedDate = DateTime.Now;
        NavigationDTO.Status = 0;

        var result = await _unitOfWork.Navigation.InsertAsync(NavigationDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpPut: api/Navigation/updateNavigation
    [HttpPut("updateNavigation")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateNavigation(NavigationModel navigationModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var NavigationDTO = navigationModel.Adapt<NavigationDTO>();

        var result = await _unitOfWork.Navigation.UpdateAsync(NavigationDTO, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpDelete: /api/Navigation/deleteNavigation
    [HttpDelete("deleteNavigation")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteNavigation(List<Guid> idNavigation)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Navigation.RemoveListAsync(idNavigation, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }
    void SortChildren(List<MappingMenuDTO> menus)
    {
        menus.Sort((a, b) => (a.Sort ?? int.MaxValue).CompareTo(b.Sort ?? int.MaxValue));
        foreach (var m in menus)
        {
            if (m.Children != null && m.Children.Count > 0)
                SortChildren(m.Children);
        }
    }
    #endregion
}