using IZI.DA.Application.Dto.Args.BusinessPlan;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/v1/businessPlanTemplates")]
public class BusinessPlanTemplateController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BusinessPlanTemplateController> _logger;
    private readonly string TEMPLATE_PATH;

    public BusinessPlanTemplateController(IUnitOfWork unitOfWork, ILogger<BusinessPlanTemplateController> logger, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "ReportBusinessActivityResult.xlsx");
    }

    [HttpGet]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetAllBusinessPlanTemplate(int pageNumber = 1, int pageSize = 20)
    {
        var templates = await _unitOfWork.BusinessPlanTemplate.GetAllAsync(pageNumber, pageSize);
        return Ok(templates);
    }

    [HttpGet("{id:guid}")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetBusinessPlanTemplateById(Guid id)
    {
        var template = await _unitOfWork.BusinessPlanTemplate.GetByIdAsync(id);
        if (template.Payload == null) return NotFound();
        return Ok(template);
    }

    [HttpGet("{templateId:guid}/details/{detailId:guid}/formula")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetFormula(Guid templateId, Guid detailId)
    {
        var formula = await _unitOfWork.BusinessPlanTemplateDetails.GetByIdAsync(detailId);
        if (formula == null)
        {
            return BadRequest(formula);
        }
        return Ok(formula);
    }

    // PUT /api/v1/businessPlanTemplates/{templateId}/details/{detailId}/formula
    [HttpPut("{templateId:guid}/details/{detailId:guid}/formula")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpsertFormula(Guid templateId, Guid detailId, [FromBody] BusinessPlanTemplateDetailArgsV2 args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        if (detailId != args.Id) return BadRequest("Id không khớp với request body");

        var result = await _unitOfWork.BusinessPlanTemplateDetails.UpSertFormula(args, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }


    // PUT /api/v1/businessPlanTemplates/{templateId}/details
    [HttpPut("{templateId:guid}/details")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertBusinessPlanTemplate(Guid templateId, [FromBody] BusinessPlanTemplateArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        if (templateId != args.Id) return BadRequest("Id không khớp với request body");

        var result = await _unitOfWork.BusinessPlanTemplate.UpSertBusinessPlanTemplate(args, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    // POST /api/v1/businessPlanTemplates/{templateId}/clone
    [HttpPost("{templateId:guid}/clone")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> CloneBusinessPlanTemplate(Guid templateId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessPlanTemplate.CloneBusinessPlanTemplate(templateId, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    // DELETE /api/v1/businessPlanTemplates/{id}
    [HttpDelete("{id:guid}")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteBusinessPlanTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessPlanTemplate.DeleteBusinessPlanTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // PUT /api/v1/businessPlanTemplates/{id}/default
    [HttpPut("{id:guid}/default")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SetDefaultBusinessPlanTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessPlanTemplate.SetDefaultBusinessPlanTemplate(id, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Đặt mặc định thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    // DELETE /api/v1/businessPlanTemplates/{templateId}/details/{detailId}
    [HttpDelete("{templateId:guid}/details/{detailId}")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteBusinessPlanTemplateDetail(Guid templateId, Guid detailId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.BusinessPlanTemplateDetails.RemoveListAsync(new List<Guid> { detailId }, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }




    //// POST /api/v1/businessPlanTemplates
    //[HttpPost]
    //[Authorize(ListRole.Admin)]
    //public async Task<IActionResult> Create([FromBody] BusinessPlanTemplateDto dto)
    //{
    //    var result = await _unitOfWork.BusinessPlanTemplate.InsertAsync(dto);
    //    return CreatedAtAction(nameof(GetById), new { id = dto.Id }, result);
    //}

    //// PUT /api/v1/businessPlanTemplates/{id}
    //[HttpPut("{id:guid}")]
    //[Authorize(ListRole.Admin)]
    //public async Task<IActionResult> Update(Guid id, [FromBody] BusinessPlanTemplateDto dto)
    //{
    //    if (id != dto.Id) return BadRequest("Id không khớp");
    //    var result = await _unitOfWork.BusinessPlanTemplate.UpdateAsync(dto);
    //    return Ok(result);
    //}

    //// DELETE /api/v1/businessPlanTemplates/{id}
    //[HttpDelete("{id:guid}")]
    //[Authorize(ListRole.Admin)]
    //public async Task<IActionResult> Delete(Guid id)
    //{
    //    var result = await _unitOfWork.BusinessPlanTemplate.DeleteAsync(id);
    //    return Ok(result);
    //}

    // GET /api/v1/businessPlanTemplates/{templateId}/details
    //[HttpGet("{templateId:guid}/details")]
    //[Authorize(ListRole.User)]
    //public async Task<IActionResult> GetDetails(Guid templateId)
    //{
    //    var details = await _unitOfWork.BusinessPlanTemplateDetails.GetByIdAsync(templateId);
    //    return Ok(details);
    //}
}
