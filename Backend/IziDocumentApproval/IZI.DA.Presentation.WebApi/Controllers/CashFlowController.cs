using IZI.DA.Application.Dto.Args.CashFlow;
using IZI.DA.Application.Dto.Args.CashFlow.Generate;
using IZI.DA.Application.Dto.DTOs.CashFlow;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace IZI.DA.Presentation.WebApi.Controllers;


[ApiController]
[Route("api/v1/cashFlow")]
public class CashFlowController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CashFlowController> _logger;
    private readonly string TEMPLATE_PATH;


    #endregion

    #region ===[ Constructor ]=================================================================

    public CashFlowController(IUnitOfWork unitOfWork, ILogger<CashFlowController> logger, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "ReportCashFlow.xlsx");
    }

    #endregion

    [HttpGet("getListCashFlow")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListCashFlow(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlow.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getListCashFlowTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListCashFlowTemplate(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getCashFlowById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetCashFlowById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlow.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getCashFlowTemplateById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetCashFlowTemplateById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getListCashFlowTemplateDetailByCashFlowTemplateId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListCashFlowTemplateDetailByCashFlowTemplateId(Guid cashFlowTemplateId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.GetListCashFlowTemplateDetailByCashFlowTemplateId(cashFlowTemplateId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("upSertCashFlowTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertCashFlowTemplate(CashFlowTemplateArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.UpSertCashFlowTemplate(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpDelete("deleteCashFlowTemplateDetailById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteCashFlowTemplateDetailById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.DeleteCashFlowTemplateDetailById(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpDelete("deleteCashFlow")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteCashFlow(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.CashFlow.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpGet("setDefaultCashFlowTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SetDefaultCashFlowTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.SetDefaultCashFlowTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("upSertFormulaCurrentYear")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertFormulaCurrentYear(CashFlowTemplateDetailArgsV2 args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.UpSertFormulaCurrentYear(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("upSertFormulaPreviousYear")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertFormulaPreviousYear(CashFlowTemplateDetailArgsV2 args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.UpSertFormulaPreviousYear(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getFormulaCurrentYearByCashFlowTemplateDetailId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetFormulaCurrentYearByCashFlowTemplateDetailId(Guid cashFlowTemplateDetailId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.GetFormulaCurrentYearByCashFlowTemplateDetailId(cashFlowTemplateDetailId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getFormulaPreviousYearByCashFlowTemplateDetailId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetFormulaPreviousYearByCashFlowTemplateDetailId(Guid cashFlowTemplateDetailId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.GetFormulaPreviousYearByCashFlowTemplateDetailId(cashFlowTemplateDetailId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("generateCashFlow")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GenerateAccountingBalanceSheet(GenerateCashFlowArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlow.GenerateCashFlow(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("insertAndUpdateCashFlow")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertAndUpdateCashFlow(GenerateCashFlowArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        CashFlowDTO sheetDTO = new CashFlowDTO
        {
            Id = args.Id.HasValue ? args.Id.Value : Guid.Empty,
            Name = args.Name,
            Year = args.Year,
            CompanyId = args.CompanyId.HasValue ? args.CompanyId.Value : Guid.Empty,
            CashFlowTemplateId = args.CashFlowTemplateId,
            Filter = JsonConvert.SerializeObject(args),
        };


        var result = await _unitOfWork.CashFlow.InsertAsync(sheetDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpGet("cloneCashFlowTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> CloneCashFlowTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.CloneCashFlowTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpDelete("deleteCashFlowTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteCashFlowTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.CashFlowTemplate.DeleteCashFlowTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("exportCashFlow")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ExportCashFlow(Guid Id)
    {
        var fileBytes = await _unitOfWork.CashFlow.ExportCashFlow(Id, TEMPLATE_PATH);

        var fileName = $"BaoCao_LuuChuyenTienTe_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }
}

