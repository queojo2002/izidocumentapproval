using IZI.DA.Application.Dto.Args.BusinessPlan.Actual;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;



[ApiController]
[Route("api/v1/businessPlanActual")]
public class BusinessPlanActualController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BusinessPlanActualController> _logger;
    private readonly string TEMPLATE_PATH;

    public BusinessPlanActualController(IUnitOfWork unitOfWork, ILogger<BusinessPlanActualController> logger, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "ReportBusinessActivityResult.xlsx");
    }

    [HttpGet]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetAllBusinessPlanActual(int pageNumber = 0, int pageSize = 0)
    {
        var templates = await _unitOfWork.BusinessPlanActual.GetAllAsync(pageNumber, pageSize);
        return Ok(templates);
    }

    [HttpGet("{id:guid}")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetBusinessPlanActualById(Guid id)
    {
        var template = await _unitOfWork.BusinessPlanActual.GetByIdAsync(id);
        if (template.Payload == null) return NotFound();
        return Ok(template);
    }

    [HttpPost("generate")]
    public async Task<IActionResult> GenerateBusinessPlanActual([FromBody] GenerateBusinessPlanActualArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.BusinessPlanActual.GenerateBusinessPlanActual(args, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }


    [HttpPut("saveBusinessPlanActual")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SaveBusinessPlanActual(SaveBusinessPlanActualArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.BusinessPlanActual.SaveBusinessPlanActual(args, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }

    [HttpGet("lockBusinessPlanActual")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> LockBusinessPlanActual(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.BusinessPlanActual.LockBusinessPlanActual(id, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }

    [HttpDelete("delete")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteBusinessPlanActual(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.BusinessPlanActual.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }

}

