using IZI.DA.Application.Dto.Args;
using IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace IZI.DA.Presentation.WebApi.Controllers;


[ApiController]
[Route("api/v1/accountingBalanceSheet")]
public class AccountingBalanceSheetController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AccountingBalanceSheetController> _logger;
    private readonly string TEMPLATE_PATH;


    #endregion

    #region ===[ Constructor ]=================================================================

    public AccountingBalanceSheetController(IUnitOfWork unitOfWork, ILogger<AccountingBalanceSheetController> logger, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "ReportAccountingBalanceSheet.xlsx");
    }

    #endregion


    [HttpGet("getListAccountingBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAccountingBalanceSheet(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpGet("getListAccountingBalanceSheetTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAccountingBalanceSheetTemplate(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.GetListAccountingBalanceSheetTemplate(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getAccountingBalanceSheetTemplateById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetAccountingBalanceSheetTemplateById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.GetAccountingBalanceSheetTemplateById(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getAccountingBalanceSheetById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetAccountingBalanceSheetById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);


    }
    [HttpGet("getTemplateDetailsByTemplateId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetTemplateDetailsByTemplateId(Guid accountingBalanceSheetId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.GetListAccountingBalanceSheetTemplateDetails(accountingBalanceSheetId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpGet("getListAccountingBalanceSheetTemplateDetailByType")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAccountingBalanceSheetTemplateDetailByType(Guid accountingBalanceSheetId, string type)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.GetListAccountingBalanceSheetTemplateDetailByType(accountingBalanceSheetId, type);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailId(Guid accountingBalanceSheetTemplateDetailId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.GetFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailId(accountingBalanceSheetTemplateDetailId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailId")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailId(Guid accountingBalanceSheetTemplateDetailId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.GetFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailId(accountingBalanceSheetTemplateDetailId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("upSertFormulaOpeningBalance")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertFormulaOpeningBalance(AccountingBalanceSheetTemplateDetailArgsV2 args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.UpSertFormulaOpeningBalance(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("upSertFormulaClosingBalance")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertFormulaClosingBalance(AccountingBalanceSheetTemplateDetailArgsV2 args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.UpSertFormulaClosingBalance(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("upSertAccountingBalanceSheetTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpSertAccountingBalanceSheetTemplate(AccountingBalanceSheetTemplateArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.UpSertAccountingBalanceSheetTemplate(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpDelete("deleteAccountingBalanceSheetTemplateById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteAccountingBalanceSheetTemplateById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.DeleteAccountingBalanceSheetTemplateByDetailId(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("generateAccountingBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GenerateAccountingBalanceSheet(GenerateAccountingBalanceSheetArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.GenerateAccountingBalanceSheet(args, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpPost("insertAndUpdateAccountingBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertAndUpdateAccountingBalanceSheet(GenerateAccountingBalanceSheetArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        AccountingBalanceSheetDTO sheetDTO = new AccountingBalanceSheetDTO
        {
            Id = args.Id.HasValue ? args.Id.Value : Guid.Empty,
            Name = args.Name,
            Year = args.Year,
            CompanyId = args.CompanyId,
            AccountingBalanceSheetTemplateId = args.AccountingBalanceSheetTemplateId,
            Filter = JsonConvert.SerializeObject(args),
        };


        var result = await _unitOfWork.AccountingBalanceSheet.InsertAsync(sheetDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deleteAccountingBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteAccountingBalanceSheet(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.AccountingBalanceSheet.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }


    [HttpGet("exportAccountingBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ExportAccountingBalanceSheet(Guid Id)
    {
        var fileBytes = await _unitOfWork.AccountingBalanceSheet.ExportAccountingBalanceSheet(Id, TEMPLATE_PATH);

        var fileName = $"BaoCao_CanDoiKeToan_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

    }

    [HttpGet("cloneAccountingBalanceSheetTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> CloneAccountingBalanceSheetTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.CloneAccountingBalanceSheetTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("setDefaultAccountBalanceSheetTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SetDefaultAccountBalanceSheetTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.SetDefaultAccountBalanceSheetTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpDelete("deleteAccountingBalanceSheetTemplate")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteAccountingBalanceSheetTemplate(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccountingBalanceSheet.DeleteAccountingBalanceSheetTemplate(id, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
}

