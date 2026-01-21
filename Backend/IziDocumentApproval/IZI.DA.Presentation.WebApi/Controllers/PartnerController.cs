using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/partner")]
[ApiController]
public class PartnerController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PartnerController> _logger;

    public PartnerController(IUnitOfWork unitOfWork, ILogger<PartnerController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("getListPartner")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListPartner(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.Partner.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getPartnerById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetPartnerById(Guid id)
    {
        var templateApi = await _unitOfWork.Partner.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpPost("insertPartner")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertPartner(PartnerDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Partner.InsertAsync(model, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("updatePartner")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdatePartner(PartnerDTO model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Partner.UpdateAsync(model, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deletePartner")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeletePartner(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Partner.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

}

