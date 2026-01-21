using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.AccrualBalanceSheet;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;



namespace IZI.DA.Presentation.WebApi.Controllers;


[ApiController]
[Route("api/v1/accrualBalanceSheet")]
public class AccrualBalanceSheetController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AccrualBalanceSheetController> _logger;
    private readonly string TEMPLATE_PATH;
    private readonly string TEMPLATE_PATH_ALL;

    public AccrualBalanceSheetController(IConfiguration configuration, IUnitOfWork unitOfWork, ILogger<AccrualBalanceSheetController> logger, IWebHostEnvironment env, ICloudinaryService cloudinaryService)
    {
        _configuration = configuration;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _cloudinaryService = cloudinaryService;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "ReportAccrualBalanceSheet.xlsx");
        TEMPLATE_PATH_ALL = Path.Combine(env.ContentRootPath, "Templates", "ReportAll.xlsx");
    }

    [HttpGet("getListAccrualBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAccrualBalanceSheet(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccrualBalanceSheet.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getAccrualBalanceSheetById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetAccrualBalanceSheetById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.AccrualBalanceSheet.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpPost("generateAccrualBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GenerateAccrualBalanceSheet(UpdateAccrualBalanceSheetArgsModel args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        (DateTime curStart, DateTime curEnd) = _unitOfWork.AccrualBalanceSheet.GetCurrentRange(JsonConvert.SerializeObject(args));

        var templateApi = await _unitOfWork.AccrualBalanceSheet.GenerateAccrualBalanceSheet(curStart, curEnd, null);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpPost("insertAccrualBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertAccrualBalanceSheet(UpdateAccrualBalanceSheetArgsModel args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        AccrualBalanceSheetDTO sheetDTO = new AccrualBalanceSheetDTO
        {
            Name = args.Name,
            Year = args.Year,
            CompanyId = args.CompanyId,
            Filter = JsonConvert.SerializeObject(args),
        };


        var result = await _unitOfWork.AccrualBalanceSheet.InsertAsync(sheetDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("updateAccrualBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateAccrualBalanceSheet(UpdateAccrualBalanceSheetArgsModel args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        AccrualBalanceSheetDTO sheetDTO = new AccrualBalanceSheetDTO
        {
            Id = args.Id,
            Name = args.Name,
            Year = args.Year,
            CompanyId = args.CompanyId,
            Filter = JsonConvert.SerializeObject(args),
        };


        var result = await _unitOfWork.AccrualBalanceSheet.UpdateAsync(sheetDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deleteAccrualBalanceSheet")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteAccrualBalanceSheet(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.AccrualBalanceSheet.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }


    [HttpGet("downloadReport")]
    [Authorize(ListRole.User)]
    public IActionResult DownloadReport(string fileName)
    {
        var reportsFolder = @"C:\Reports";
        var filePath = Path.Combine(reportsFolder, fileName);

        if (!System.IO.File.Exists(filePath))
            return NotFound($"Không tìm thấy file {fileName}");

        var fileBytes = System.IO.File.ReadAllBytes(filePath);

        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    [HttpGet("getUrlExcelAccrualBalanceSheetExcel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetUrlExcelAccrualBalanceSheetExcel(Guid Id, [FromQuery] List<string> accountNos)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        try
        {

            var exportData = await _unitOfWork.AccrualBalanceSheet.ExportAccrualBalanceSheet(Id, accountNos, TEMPLATE_PATH, idUserCurrent);


            using (var templateStream = new FileStream(TEMPLATE_PATH, FileMode.Open, FileAccess.Read))
            {
                using (var package = new ExcelPackage(templateStream))
                {
                    var ws = package.Workbook.Worksheets[0]; // Lấy sheet đầu tiên hoặc tên sheet cụ thể

                    // ==== Table ====
                    var table = (List<Dictionary<string, object>>)exportData["Table"];
                    var totalOpenDebit = (string)exportData["TotalOpenDebit"];
                    var totalOpenCredit = (string)exportData["TotalOpenCredit"];
                    var totalDebitInPeriod = (string)exportData["TotalDebitInPeriod"];
                    var totalCreditInPeriod = (string)exportData["TotalCreditInPeriod"];
                    var totalEndDebit = (string)exportData["TotalEndDebit"];
                    var totalEndCredit = (string)exportData["TotalEndCredit"];
                    var companyName = (string)exportData["CompanyName"];
                    var companyAddress = (string)exportData["CompanyAddress"];
                    var type = (string)exportData["Type"];
                    int startRow = 9;
                    int currentRow = 1;


                    ws.Cells[1, 1].Value = companyName;
                    ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[1, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[2, 1].Value = companyAddress;
                    ws.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[2, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[5, 1].Value = type;
                    ws.Cells[5, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[5, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    for (int i = 0; i < table.Count; i++)
                    {
                        var row = table[i];
                        currentRow = startRow + i;

                        ws.Cells[currentRow, 1].Value = row["AccountNo"];
                        ws.Cells[currentRow, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 2].Value = row["AccountName"];
                        ws.Cells[currentRow, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        ws.Cells[currentRow, 3].Value = row["OpenDebit"];
                        ws.Cells[currentRow, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        ws.Cells[currentRow, 4].Value = row["OpenCredit"];
                        ws.Cells[currentRow, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        ws.Cells[currentRow, 5].Value = row["DebitInPeriod"];
                        ws.Cells[currentRow, 5].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        ws.Cells[currentRow, 6].Value = row["CreditInPeriod"];
                        ws.Cells[currentRow, 6].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        ws.Cells[currentRow, 7].Value = row["EndDebit"];
                        ws.Cells[currentRow, 7].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        ws.Cells[currentRow, 8].Value = row["EndCredit"];
                        ws.Cells[currentRow, 8].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    }

                    currentRow++;
                    ws.Cells[currentRow, 1, currentRow, 2].Merge = true;
                    ws.Cells[currentRow, 1].Value = "Tổng cộng";
                    ws.Cells[currentRow, 1, currentRow, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[currentRow, 1, currentRow, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[currentRow, 1, currentRow, 2].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[currentRow, 1, currentRow, 2].Style.Font.Bold = true;
                    ws.Cells[currentRow, 3].Value = totalOpenDebit;
                    ws.Cells[currentRow, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[currentRow, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    ws.Cells[currentRow, 3].Style.Font.Bold = true;
                    ws.Cells[currentRow, 4].Value = totalOpenCredit;
                    ws.Cells[currentRow, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[currentRow, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    ws.Cells[currentRow, 4].Style.Font.Bold = true;
                    ws.Cells[currentRow, 5].Value = totalDebitInPeriod;
                    ws.Cells[currentRow, 5].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[currentRow, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    ws.Cells[currentRow, 5].Style.Font.Bold = true;
                    ws.Cells[currentRow, 6].Value = totalCreditInPeriod;
                    ws.Cells[currentRow, 6].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[currentRow, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    ws.Cells[currentRow, 6].Style.Font.Bold = true;
                    ws.Cells[currentRow, 7].Value = totalEndDebit;
                    ws.Cells[currentRow, 7].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[currentRow, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    ws.Cells[currentRow, 7].Style.Font.Bold = true;
                    ws.Cells[currentRow, 8].Value = totalEndCredit;
                    ws.Cells[currentRow, 8].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[currentRow, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    ws.Cells[currentRow, 8].Style.Font.Bold = true;

                    currentRow += 2;
                    ws.Cells[currentRow, 6, currentRow, 8].Merge = true;
                    ws.Cells[currentRow, 6].Value = $"......, Ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}";
                    ws.Cells[currentRow, 6, currentRow, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[currentRow, 6, currentRow, 8].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                    currentRow++;
                    ws.Cells[currentRow, 7].Value = "Tổng Giám Đốc";
                    ws.Cells[currentRow, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[currentRow, 7].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[currentRow, 7].Style.Font.Bold = true;


                    // Xuất file
                    using (var stream = new MemoryStream())
                    {
                        package.SaveAs(stream);
                        stream.Position = 0;

                        var uploadResult = await _cloudinaryService.UploadExcelAsync(stream, $"AccrualBalanceSheet_{DateTime.Now:yyyyMMddHHmmss}.xlsx", "reports/accrual-balance-sheet");

                        var result = new ExportFileResultDto
                        {
                            Url = uploadResult.SecureUrl?.ToString() ?? string.Empty
                        };

                        return Ok(new TemplateApi<ExportFileResultDto>(result, null, "Xuất dữ liệu thành công", true, 0, 0, 0, 0));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Lỗi khi xuất báo cáo: {message}", ex.Message);
            return StatusCode(500, "Đã xảy ra lỗi khi xuất báo cáo.");
        }
    }


    [HttpPost("exportAccrualBalanceSheetAll")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ExportAccrualBalanceSheetAll(Guid id, [FromBody] AccrualBalanceSheetExportAllRequest request)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var fileName = $"BaoCao_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

        (DateTime curStart, DateTime curEnd) = _unitOfWork.AccrualBalanceSheet.GetCurrentRange(JsonConvert.SerializeObject(request.AccrualBalanceSheet));

        var getAccrualBalanceSheetExportData = await _unitOfWork.AccrualBalanceSheet.GetAccrualBalanceSheetExportData(request.AccountNos, curStart, curEnd, idUserCurrent, null);
        var getAccountingBalanceSheetData = await _unitOfWork.AccountingBalanceSheet.GetAccountingBalanceSheetData(curStart, curEnd, idUserCurrent, null);
        var getCashFlowData = await _unitOfWork.CashFlow.GetCashFlowData(curStart, curEnd, idUserCurrent, null);
        var getBusinessActivityResultData = await _unitOfWork.BusinessActivityResult.GetBusinessActivityResultData(curStart, curEnd, idUserCurrent, null);

        var sheets = new Dictionary<string, Dictionary<string, dynamic>>
        {
            { "CDKT", getAccountingBalanceSheetData },
            { "LCTT", getCashFlowData },
            { "KQKD", getBusinessActivityResultData }
        };

        var fileBytes = ExcelUtil.ExportToExcelBytesWithMultipleSheets(TEMPLATE_PATH_ALL, sheets);

        byte[] accrualBytes;

        using (var package = new ExcelPackage(new MemoryStream(fileBytes)))
        {
            var ws = package.Workbook.Worksheets[0];

            // ==== Table ====
            var table = (List<Dictionary<string, object>>)getAccrualBalanceSheetExportData["Table"];
            var totalOpenDebit = (string)getAccrualBalanceSheetExportData["TotalOpenDebit"];
            var totalOpenCredit = (string)getAccrualBalanceSheetExportData["TotalOpenCredit"];
            var totalDebitInPeriod = (string)getAccrualBalanceSheetExportData["TotalDebitInPeriod"];
            var totalCreditInPeriod = (string)getAccrualBalanceSheetExportData["TotalCreditInPeriod"];
            var totalEndDebit = (string)getAccrualBalanceSheetExportData["TotalEndDebit"];
            var totalEndCredit = (string)getAccrualBalanceSheetExportData["TotalEndCredit"];
            var companyName = (string)getAccrualBalanceSheetExportData["CompanyName"];
            var companyAddress = (string)getAccrualBalanceSheetExportData["CompanyAddress"];
            var type = (string)getAccrualBalanceSheetExportData["Type"];
            int startRow = 9;
            int currentRow = 1;


            ws.Cells[1, 1].Value = companyName;
            ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[1, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            ws.Cells[2, 1].Value = companyAddress;
            ws.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[2, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            ws.Cells[5, 1].Value = type;
            ws.Cells[5, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[5, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            for (int i = 0; i < table.Count; i++)
            {
                var row = table[i];
                currentRow = startRow + i;

                ws.Cells[currentRow, 1].Value = row["AccountNo"];
                ws.Cells[currentRow, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[currentRow, 2].Value = row["AccountName"];
                ws.Cells[currentRow, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[currentRow, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[currentRow, 3].Value = row["OpenDebit"];
                ws.Cells[currentRow, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[currentRow, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[currentRow, 4].Value = row["OpenCredit"];
                ws.Cells[currentRow, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[currentRow, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[currentRow, 5].Value = row["DebitInPeriod"];
                ws.Cells[currentRow, 5].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[currentRow, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[currentRow, 6].Value = row["CreditInPeriod"];
                ws.Cells[currentRow, 6].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[currentRow, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[currentRow, 7].Value = row["EndDebit"];
                ws.Cells[currentRow, 7].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[currentRow, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[currentRow, 8].Value = row["EndCredit"];
                ws.Cells[currentRow, 8].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[currentRow, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            }

            currentRow++;
            ws.Cells[currentRow, 1, currentRow, 2].Merge = true;
            ws.Cells[currentRow, 1].Value = "Tổng cộng";
            ws.Cells[currentRow, 1, currentRow, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            ws.Cells[currentRow, 1, currentRow, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[currentRow, 1, currentRow, 2].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            ws.Cells[currentRow, 1, currentRow, 2].Style.Font.Bold = true;
            ws.Cells[currentRow, 3].Value = totalOpenDebit;
            ws.Cells[currentRow, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            ws.Cells[currentRow, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            ws.Cells[currentRow, 3].Style.Font.Bold = true;
            ws.Cells[currentRow, 4].Value = totalOpenCredit;
            ws.Cells[currentRow, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            ws.Cells[currentRow, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            ws.Cells[currentRow, 5].Style.Font.Bold = true;
            ws.Cells[currentRow, 5].Value = totalDebitInPeriod;
            ws.Cells[currentRow, 5].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            ws.Cells[currentRow, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            ws.Cells[currentRow, 5].Style.Font.Bold = true;
            ws.Cells[currentRow, 6].Value = totalCreditInPeriod;
            ws.Cells[currentRow, 6].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            ws.Cells[currentRow, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            ws.Cells[currentRow, 6].Style.Font.Bold = true;
            ws.Cells[currentRow, 7].Value = totalEndDebit;
            ws.Cells[currentRow, 7].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            ws.Cells[currentRow, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            ws.Cells[currentRow, 7].Style.Font.Bold = true;
            ws.Cells[currentRow, 8].Value = totalEndCredit;
            ws.Cells[currentRow, 8].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            ws.Cells[currentRow, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            ws.Cells[currentRow, 8].Style.Font.Bold = true;

            currentRow += 2;
            ws.Cells[currentRow, 6, currentRow, 8].Merge = true;
            ws.Cells[currentRow, 6].Value = $"......, Ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}";
            ws.Cells[currentRow, 6, currentRow, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[currentRow, 6, currentRow, 8].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

            currentRow++;
            ws.Cells[currentRow, 7].Value = "Tổng Giám Đốc";
            ws.Cells[currentRow, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[currentRow, 7].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            ws.Cells[currentRow, 7].Style.Font.Bold = true;


            // Xuất file
            using (var stream = new MemoryStream())
            {
                package.SaveAs(stream);
                stream.Position = 0;
                accrualBytes = stream.ToArray();
            }
        }



        var finalBytes = await _unitOfWork.Explanation.ExportExplanations(id, accrualBytes, idUserCurrent);

        return File(finalBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

}

