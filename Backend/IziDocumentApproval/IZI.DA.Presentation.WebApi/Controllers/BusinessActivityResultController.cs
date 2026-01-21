using IZI.DA.Application.Dto.Args.BusinessActivityResults;
using IZI.DA.Application.Dto.Args.BusinessActivityResults.Generate;
using IZI.DA.Application.Dto.DTOs.BusinessActivityResults;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace IZI.DA.Presentation.WebApi.Controllers;


[ApiController]
[Route("api/v1/businessActivityResult")]

public class BusinessActivityResultController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BusinessActivityResultController> _logger;
    private readonly string TEMPLATE_PATH;


    #endregion

    #region ===[ Constructor ]=================================================================

    public BusinessActivityResultController(IUnitOfWork unitOfWork, ILogger<BusinessActivityResultController> logger, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "ReportBusinessActivityResult.xlsx");
    }

    #endregion


    [HttpGet("getListBusinessActivityResult")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListBusinessActivityResult(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResult.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getListBusinessActivityResultTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListBusinessActivityResultTemplate(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getBusinessActivityResultById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetBusinessActivityResultById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResult.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getBusinessActivityResultTemplateById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetBusinessActivityResultTemplateById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateId(Guid businessActivityResultTemplateId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.GetListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateId(businessActivityResultTemplateId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("upSertBusinessActivityResultTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertBusinessActivityResultTemplate(BusinessActivityResultTemplateArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.UpSertBusinessActivityResultTemplate(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpDelete("deleteBusinessActivityResultTemplateDetailById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteBusinessActivityResultTemplateDetailById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.DeleteBusinessActivityResultTemplateDetailById(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpDelete("deleteBusinessActivityResult")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteBusinessActivityResult(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResult.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("setDefaultBusinessActivityResultTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SetDefaultBusinessActivityResultTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.SetDefaultBusinessActivityResultTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("upSertFormulaOpeningBalance")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertFormulaOpeningBalance(BusinessActivityResultTemplateDetailArgsV2 args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.UpSertFormulaOpeningBalance(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("upSertFormulaClosingBalance")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertFormulaClosingBalance(BusinessActivityResultTemplateDetailArgsV2 args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.UpSertFormulaClosingBalance(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getFormulaOpeningBalanceByBusinessActivityResultTemplateDetailId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetFormulaOpeningBalanceByBusinessActivityResultTemplateDetailId(Guid businessActivityResultTemplateDetailId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.GetFormulaOpeningBalanceByBusinessActivityResultTemplateDetailId(businessActivityResultTemplateDetailId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getFormulaClosingBalanceByBusinessActivityResultTemplateDetailId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetFormulaClosingBalanceByBusinessActivityResultTemplateDetailId(Guid businessActivityResultTemplateDetailId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.GetFormulaClosingBalanceByBusinessActivityResultTemplateDetailId(businessActivityResultTemplateDetailId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("generateBusinessActivityResult")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GenerateBusinessActivityResult(GenerateBusinessActivityResultArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResult.GenerateBusinessActivityResult(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("insertAndUpdateBusinessActivityResult")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertAndUpdateBusinessActivityResult(GenerateBusinessActivityResultArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        BusinessActivityResultDTO sheetDTO = new BusinessActivityResultDTO
        {
            Id = args.Id.HasValue ? args.Id.Value : Guid.Empty,
            Name = args.Name,
            Year = args.Year,
            CompanyId = args.CompanyId.HasValue ? args.CompanyId.Value : Guid.Empty,
            BusinessActivityResultTemplateId = args.BusinessActivityResultTemplateId,
            Filter = JsonConvert.SerializeObject(args),
        };


        var result = await _unitOfWork.BusinessActivityResult.InsertAsync(sheetDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpGet("cloneBusinessActivityResultTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> CloneBusinessActivityResultTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.CloneBusinessActivityResultTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpDelete("deleteBusinessActivityResultTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteBusinessActivityResultTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.BusinessActivityResultTemplate.DeleteBusinessActivityResultTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("exportBusinessActivityResult")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ExportBusinessActivityResult(Guid Id)
    {
        var fileBytes = await _unitOfWork.BusinessActivityResult.ExportBusinessActivityResult(Id, TEMPLATE_PATH);

        var fileName = $"BaoCao_KetQuaKinhDoanh_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }
}

