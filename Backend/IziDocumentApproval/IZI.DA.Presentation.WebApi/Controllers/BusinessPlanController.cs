using IZI.DA.Application.Dto.Args.BusinessPlan;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace IZI.DA.Presentation.WebApi.Controllers;



[ApiController]
[Route("api/v1/businessPlan")]
public class BusinessPlanController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BusinessPlanController> _logger;
    private readonly string TEMPLATE_PATH;

    public BusinessPlanController(IUnitOfWork unitOfWork, ILogger<BusinessPlanController> logger, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "ReportBusinessActivityResult.xlsx");
    }

    [HttpGet]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetAllbusinessPlan(int pageNumber = 0, int pageSize = 0)
    {
        var templates = await _unitOfWork.BusinessPlan.GetAllAsync(pageNumber, pageSize);
        return Ok(templates);
    }

    [HttpGet("{id:guid}")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetBusinessPlanById(Guid id)
    {
        var template = await _unitOfWork.BusinessPlan.GetByIdAsync(id);
        if (template.Payload == null) return NotFound();
        return Ok(template);
    }

    [HttpPost("generate")]
    public async Task<IActionResult> GenerateBusinessPlan([FromBody] GenerateBusinessPlanArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.BusinessPlan.GenerateBusinessPlan(args, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }


    [HttpPut("saveBusinessPlan")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SaveBusinessPlan(SaveBusinessPlanArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.BusinessPlan.SaveBusinessPlan(args, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }

    [HttpGet("lockBusinessPlan")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> LockBusinessPlan(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.BusinessPlan.LockBusinessPlan(id, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }

    [HttpDelete("delete")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteBusinessPlan(List<Guid> ids)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.BusinessPlan.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }

    [HttpGet("exportBusinessPlan")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ExportBusinessPlan(Guid id)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var user = await _unitOfWork.User.GetByIdAsync(idUserCurrent);

            if (user.Payload == null)
                throw new Exception("Not found user");

            var unit = await _unitOfWork.Unit.GetByIdAsync(user.Payload.UnitId);

            if (unit.Payload == null)
                throw new Exception("Not found unit");


            var data = await _unitOfWork.BusinessPlan.GetByIdAsync(id);
            var uoms = await _unitOfWork.UnitOfMeasure.GetAllAsync(0, 0);
            var vatRates = await _unitOfWork.VatRate.GetAllAsync(0, 0);

            if (data.Payload == null)
                throw new Exception("Not found data");


            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("KHKD");

            int currentRow = 3;

            // ===== Helper function =====
            void SetCell(ExcelRange cell, object value, int fontSize = 12, bool bold = false, ExcelHorizontalAlignment align = ExcelHorizontalAlignment.Left, bool border = false, string numberFormat = null)
            {
                cell.Value = value;
                cell.Style.Font.Size = fontSize;
                cell.Style.Font.Bold = bold;
                cell.Style.HorizontalAlignment = align;
                if (border) cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                if (!string.IsNullOrEmpty(numberFormat)) cell.Style.Numberformat.Format = numberFormat;
            }

            currentRow += 2;

            // ===== Header =====
            string[] headers = { "STT", "Nội dung", "ĐVT", "VAT", "Tổng", "Bình quân", "Ghi chú", "SDĐK" };
            for (int col = 0; col < headers.Length; col++)
            {
                SetCell(ws.Cells[currentRow, col + 1], headers[col], 13, true, ExcelHorizontalAlignment.Center, true);
            }

            // Cột động (theo tháng)
            int dynamicCol = headers.Length + 1;
            foreach (var mv in data.Payload.BusinessPlanDetails.First().BusinessPlanDetailMonthlyValues)
            {
                SetCell(ws.Cells[currentRow, dynamicCol], $"{mv.Month}/{mv.Year}", 12, true, ExcelHorizontalAlignment.Center, true);
                dynamicCol++;
            }

            // ===== Dữ liệu =====
            currentRow++;
            foreach (var detail in data.Payload.BusinessPlanDetails)
            {
                int currentCol = 1;
                string nameUom = string.Empty;
                string nameVAT = string.Empty;

                if (detail.UomId != Guid.Empty && detail.UomId != null && uoms.ListPayload != null && uoms.ListPayload.Count() > 0)
                {
                    var getUom = uoms.ListPayload.Where(e => detail.UomId == e.Id).FirstOrDefault();

                    if (getUom != null) nameUom = getUom.Name;
                }

                if (detail.VatRateId != Guid.Empty && detail.VatRateId != null && uoms.ListPayload != null && vatRates.ListPayload.Count() > 0)
                {
                    var getVat = vatRates.ListPayload.Where(e => detail.VatRateId == e.Id).FirstOrDefault();

                    if (getVat != null) nameVAT = getVat.Code.ToString();
                }


                SetCell(ws.Cells[currentRow, currentCol++], detail.IndexCode, 12, false, ExcelHorizontalAlignment.Center, true);
                SetCell(ws.Cells[currentRow, currentCol++], detail.Name, 12, false, ExcelHorizontalAlignment.Left, true);
                SetCell(ws.Cells[currentRow, currentCol++], nameUom, 12, false, ExcelHorizontalAlignment.Center, true);
                SetCell(ws.Cells[currentRow, currentCol++], nameVAT, 12, false, ExcelHorizontalAlignment.Center, true);
                SetCell(ws.Cells[currentRow, currentCol++], detail.Total, 12, false, ExcelHorizontalAlignment.Center, true, "_(* #,##0,,_);[Red]_(* (#,##0,,);_(* \"\"??_);_(@_)");
                SetCell(ws.Cells[currentRow, currentCol++], detail.Average, 12, false, ExcelHorizontalAlignment.Center, true, "_(* #,##0,,_);[Red]_(* (#,##0,,);_(* \"\"??_);_(@_)");
                SetCell(ws.Cells[currentRow, currentCol++], detail.Description, 12, false, ExcelHorizontalAlignment.Center, true);
                SetCell(ws.Cells[currentRow, currentCol++], detail.Sddk, 12, false, ExcelHorizontalAlignment.Center, true);

                // Giá trị động từng tháng
                foreach (var mv in detail.BusinessPlanDetailMonthlyValues)
                {
                    SetCell(ws.Cells[currentRow, currentCol], mv.Value, 12, false, ExcelHorizontalAlignment.Center, true, "_(* #,##0,,_);[Red]_(* (#,##0,,);_(* \"\"??_);_(@_)");
                    currentCol++;
                }

                currentRow++;
            }

            // ===== Tiêu đề =====
            int totalCol = headers.Length + data.Payload.BusinessPlanDetails.First().BusinessPlanDetailMonthlyValues.Count();

            SetCell(ws.Cells[1, 1], unit.Payload.UnitName, 13, true, ExcelHorizontalAlignment.Center);
            ws.Cells[1, 1, 1, totalCol].Merge = true;

            SetCell(ws.Cells[2, 1], "KẾ HOẠCH KINH DOANH", 13, true, ExcelHorizontalAlignment.Center);
            ws.Cells[2, 1, 2, totalCol].Merge = true;

            SetCell(ws.Cells[3, 1], $"Từ tháng {data.Payload.FromDate.ToString("MM")}/{data.Payload.FromDate.Year} đến tháng {data.Payload.ToDate.ToString("MM")}/{data.Payload.ToDate.Year}", 13, true, ExcelHorizontalAlignment.Center);
            ws.Cells[3, 1, 3, totalCol].Merge = true;


            // ===== Dòng tổng cộng =====
            SetCell(ws.Cells[currentRow, 1], "TỔNG CỘNG", 12, true, ExcelHorizontalAlignment.Center, true);
            ws.Cells[currentRow, 1, currentRow, 4].Merge = true; // gộp từ STT đến VAT
            ws.Cells[currentRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

            SetCell(ws.Cells[currentRow, 5], data.Payload.BusinessPlanDetails.Sum(x => x.Total), 12, true, ExcelHorizontalAlignment.Center, true, "_(* #,##0,,_);[Red]_(* (#,##0,,);_(* \"\"??_);_(@_)");
            SetCell(ws.Cells[currentRow, 6], data.Payload.BusinessPlanDetails.Sum(x => x.Average), 12, true, ExcelHorizontalAlignment.Center, true, "_(* #,##0,,_);[Red]_(* (#,##0,,);_(* \"\"??_);_(@_)");

            // Ghi chú và SDDK để trống
            SetCell(ws.Cells[currentRow, 7], "", 12, false, ExcelHorizontalAlignment.Center, true);
            SetCell(ws.Cells[currentRow, 8], "", 12, false, ExcelHorizontalAlignment.Center, true);

            // Tổng động theo tháng
            int dynamicStartCol = 9;
            for (int j = 0; j < data.Payload.BusinessPlanDetails.First().BusinessPlanDetailMonthlyValues.Count; j++)
            {
                var sumMonth = data.Payload.BusinessPlanDetails.Sum(x => x.BusinessPlanDetailMonthlyValues.ElementAt(j).Value);
                SetCell(ws.Cells[currentRow, dynamicStartCol + j], sumMonth, 12, true, ExcelHorizontalAlignment.Center, true, "_(* #,##0,,_);[Red]_(* (#,##0,,);_(* \"\"??_);_(@_)");
            }


            // ===== AutoFit =====
            if (ws.Dimension != null)
            {
                ws.Cells[ws.Dimension.Address].AutoFitColumns();
            }

            // Cộng thêm padding để tránh mất chữ
            for (int col = 1; col <= ws.Dimension.End.Column; col++)
            {
                ws.Column(col).Width += 2;
            }

            // Cho phép wrap text cho tiêu đề
            ws.Cells[1, 1].Style.WrapText = true;
            ws.Cells[2, 1].Style.WrapText = true;
            ws.Cells[3, 1].Style.WrapText = true;

            // ===== Trả file =====
            var fileBytes = package.GetAsByteArray();
            var fileName = $"BusinessPlan_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError("Lỗi khi xuất báo cáo: {message}", ex.Message);
            return StatusCode(500, "Đã xảy ra lỗi khi xuất báo cáo.");
        }
    }


}

