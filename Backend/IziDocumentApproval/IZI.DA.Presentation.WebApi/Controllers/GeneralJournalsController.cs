using IZI.DA.Application.Dto.Args;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.GeneralJournals;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Globalization;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/generalJournals")]
[ApiController]
public class GeneralJournalsController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GeneralJournalsController> _logger;
    private readonly string TEMPLATE_PATH;
    private readonly IAuditService _auditService;



    #endregion

    #region ===[ Constructor ]=================================================================

    public GeneralJournalsController(IUnitOfWork unitOfWork, ILogger<GeneralJournalsController> logger, IWebHostEnvironment env, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "General.xlsx");
        _auditService = auditService;
    }

    #endregion

    #region ===[ GeneralJournalsController ]=================================================================

    [HttpGet("getListGeneralJournals")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListGeneralJournals(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.GeneralJournal.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getGeneralJournalsById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetGeneralJournalsById(Guid id)
    {
        var templateApi = await _unitOfWork.GeneralJournal.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getListGeneralJournalDetails")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListGeneralJournalDetails(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.GeneralJournal.GetListGeneralJournalDetails(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("searchGeneralJournalDetails")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SearchGeneralJournalDetails([FromBody] GeneralJournalDetailSearchArgs args)
    {
        var templateApi = await _unitOfWork.GeneralJournalDetail.SearchAsync(args);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getGeneralJournalDetailById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetGeneralJournalDetailById(Guid id)
    {
        var templateApi = await _unitOfWork.GeneralJournal.GetGeneralJournalDetailsById(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("insertAndUpdateGeneralJournals")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertAndUpdateGeneralJournals(GeneralJournalsRequestAddModel model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var generalJournal = model.Adapt<GeneralJournalsRequestAdd>();

        if (!model.Id.HasValue) generalJournal.IsEdit = false;
        else generalJournal.IsEdit = true;

        var result = await _unitOfWork.GeneralJournal.InsertAndUpdateAsync(generalJournal, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpGet("exportGeneralJournalsDetail")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ExportGeneralJournalsDetail()
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        try
        {
            var user = await _unitOfWork.User.GetByIdAsync(idUserCurrent);

            if (user.Payload == null)
            {
                throw new Exception("User not found");
            }

            var unit = await _unitOfWork.Unit.GetByIdAsync(user.Payload.UnitId);

            if (unit.Payload == null)
            {
                throw new Exception("Unit not found");
            }


            var exportData = await _unitOfWork.GeneralJournalDetail.GetAllAsync(0, 0);

            if (exportData.ListPayload == null || exportData.ListPayload.Count() == 0)
            {
                throw new Exception("No data available for export");
            }

            var financialAccounts = await _unitOfWork.FinancialAccount.GetAllAsync(0, 0);

            using (var templateStream = new FileStream(TEMPLATE_PATH, FileMode.Open, FileAccess.Read))
            {
                using (var package = new ExcelPackage(templateStream))
                {
                    var ws = package.Workbook.Worksheets[0];

                    int startRow = 10;
                    int currentRow = 1;
                    decimal totalAmount = 0;

                    ws.Cells[1, 1].Value = unit.Payload.UnitName;
                    ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[1, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[2, 1].Value = "";
                    ws.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[2, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[5, 2].Value = "Toàn bộ dữ liệu";
                    ws.Cells[5, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[5, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                    exportData.ListPayload = exportData.ListPayload.OrderBy(e => e.DocumentDate).ThenBy(e => e.DocumentNo).ThenBy(e => e.DateOfPeriod).ThenBy(e => e.Description).ToArray();
                    for (int i = 0; i < exportData.ListPayload.Count(); i++)
                    {
                        var debit = financialAccounts.ListPayload?.FirstOrDefault(f => f.Id == exportData.ListPayload[i].DebitAccountId);
                        var creadit = financialAccounts.ListPayload?.FirstOrDefault(f => f.Id == exportData.ListPayload[i].CreditAccountId);

                        if (debit == null)
                        {
                            continue;
                        }
                        else if (creadit == null)
                        {
                            continue;
                        }

                        var row = exportData.ListPayload[i];
                        currentRow = startRow + i;

                        ws.Cells[currentRow, 2].Value = i + 1;
                        ws.Cells[currentRow, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 3].Value = row.DocumentDate.Date.ToString("MM/dd/yyyy");
                        ws.Cells[currentRow, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 4].Value = row.DocumentNo;
                        ws.Cells[currentRow, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 5].Value = row.DateOfPeriod.Date.ToString("MM/dd/yyyy");
                        ws.Cells[currentRow, 5].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 6].Value = !string.IsNullOrEmpty(row.Description) ? row.Description.Trim() : "";
                        ws.Cells[currentRow, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        ws.Cells[currentRow, 6].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 7].Value = debit.AccountNo;
                        ws.Cells[currentRow, 7].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 8].Value = creadit.AccountNo;
                        ws.Cells[currentRow, 8].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 9].Value = row.Amount;
                        ws.Cells[currentRow, 9].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[currentRow, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        ws.Cells[currentRow, 9].Style.Numberformat.Format = "_(* #,##0_);_(* (#,##0);_(* \"-\"??_);_(@_)";

                        totalAmount += row.Amount;
                    }

                    currentRow++;

                    for (int i = 2; i <= 9; i++)
                    {
                        ws.Cells[currentRow, i].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }

                    ws.Cells[currentRow, 2, currentRow, 8].Merge = true;
                    ws.Cells[currentRow, 2].Value = "TỔNG CỘNG";
                    ws.Cells[currentRow, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[currentRow, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[currentRow, 2].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[currentRow, 2].Style.Font.Bold = true;
                    ws.Cells[currentRow, 9].Value = totalAmount;
                    ws.Cells[currentRow, 9].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[currentRow, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    ws.Cells[currentRow, 9].Style.Font.Bold = true;
                    ws.Cells[currentRow, 9].Style.Numberformat.Format = "_(* #,##0_);_(* (#,##0);_(* \"-\"??_);_(@_)";

                    currentRow += 2;
                    ws.Cells[currentRow, 7, currentRow, 9].Merge = true;
                    ws.Cells[currentRow, 7].Value = $"......, Ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}";
                    ws.Cells[currentRow, 7, currentRow, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[currentRow, 7, currentRow, 9].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                    ws.Cells[currentRow, 3].Value = "Kế toán trưởng";
                    ws.Cells[currentRow, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[currentRow, 3].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[currentRow, 3].Style.Font.Bold = true;

                    currentRow++;
                    ws.Cells[currentRow, 7, currentRow, 9].Merge = true;
                    ws.Cells[currentRow, 7].Value = "Tổng Giám Đốc";
                    ws.Cells[currentRow, 7, currentRow, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[currentRow, 7, currentRow, 9].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[currentRow, 7].Style.Font.Bold = true;

                    using (var stream = new MemoryStream())
                    {
                        package.SaveAs(stream);
                        stream.Position = 0;
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "General.xlsx");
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


    [HttpPost("importGeneralJournals")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> importGeneralJournals(IFormFile file)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var fullName = (string)Request.HttpContext.Items["UserName"]!;

        if (file == null || file.Length == 0)
        {
            return BadRequest("File không hợp lệ");
        }

        try
        {
            var user = await _unitOfWork.User.GetByIdAsync(idUserCurrent);

            if (user.Payload == null)
            {
                return BadRequest("User không tồn tại");
            }

            var unit = await _unitOfWork.Unit.GetByIdAsync(user.Payload.UnitId);

            if (unit.Payload == null)
            {
                return BadRequest("Đơn vị không tồn tại");
            }

            var vatRates = await _unitOfWork.VatRate.GetAllAsync(0, 0);
            var khMasterDatas = await _unitOfWork.KHMasterData.GetAllAsync(0, 0);

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);

            using var package = new ExcelPackage(stream);
            var ws = package.Workbook.Worksheets[0];

            int startRow = 2;
            int row = startRow;

            var rawList = new List<(DateTime DocumentDate, DateTime DateOfPeriod, string DocumentNo, string Description, string DebitAccNo, string CreditAccNo, decimal AmountDebit, decimal AmountCredit)>();

            while (ws.Cells[row, 2].Value != null) // còn dữ liệu
            {
                var documentDateStr = ws.Cells[row, 1].Text?.Trim();
                var dateOfPeriodStr = ws.Cells[row, 2].Text?.Trim();
                var documentNo = ws.Cells[row, 3].Text?.Trim();
                var description = ws.Cells[row, 4].Text?.Trim();
                var debitAccNo = ws.Cells[row, 5].Text?.Trim();
                var creditAccNo = ws.Cells[row, 6].Text?.Trim();
                var amountDebitStr = ws.Cells[row, 7].Text?.Trim();
                var amountCreditStr = ws.Cells[row, 8].Text?.Trim();

                if (string.IsNullOrEmpty(documentNo))
                {
                    row++;
                    continue;
                }

                DateTime documentDate = DateTime.ParseExact(documentDateStr, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime dateOfPeriod = DateTime.ParseExact(dateOfPeriodStr, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                decimal.TryParse(amountDebitStr, out decimal amountDebit);
                decimal.TryParse(amountCreditStr, out decimal amountCredit);

                rawList.Add((documentDate, dateOfPeriod, documentNo, description, debitAccNo, creditAccNo, amountDebit, amountCredit));

                row++;
            }

            if (rawList.Count == 0)
                return BadRequest("Không có dữ liệu để import");



            try
            {
                // Nhóm theo DocumentNo
                var groups = rawList.Where(x => x.AmountDebit > 0).GroupBy(x => x.DocumentNo);

                int countDetail = 0;
                foreach (var group in groups)
                {
                    // Tạo GeneralJournal (cha)
                    var first = group.FirstOrDefault();
                    var generalJournalId = Guid.NewGuid();
                    var random = new Random();
                    var generalJournal = new GeneralJournalDTO
                    {
                        Id = generalJournalId,
                        DepartmentId = unit.Payload.Id,
                        DateOfPeriod = first.DateOfPeriod,
                        DocumentNo = first.DocumentNo,
                        DocumentDate = first.DocumentDate,
                        Description = first.Description,
                        TotalAmount = group.Sum(x => x.AmountDebit) + group.Sum(x => x.AmountCredit),
                        KhId = (khMasterDatas.ListPayload != null && khMasterDatas.ListPayload.Any()) ? khMasterDatas.ListPayload[random.Next(khMasterDatas.ListPayload.Count())].Id : null,
                        Vatpercent = (vatRates.ListPayload != null && vatRates.ListPayload.Any()) ? vatRates.ListPayload[random.Next(vatRates.ListPayload.Count())].Rate : null,
                        IsDeleted = false
                    };

                    await _auditService.SetAuditFields(generalJournal, idUserCurrent, true);

                    await _unitOfWork.GeneralJournal.InsertAsync(generalJournal, idUserCurrent, fullName);

                    List<GeneralJournalDetailDTO> listDetail = new List<GeneralJournalDetailDTO>();

                    // Chi tiết
                    foreach (var rowData in group)
                    {
                        var debitAcc = await _unitOfWork.FinancialAccount.GetOrCreateAccountAsync(rowData.DebitAccNo, idUserCurrent, fullName);
                        var creditAcc = await _unitOfWork.FinancialAccount.GetOrCreateAccountAsync(rowData.CreditAccNo, idUserCurrent, fullName);

                        if (debitAcc.Payload == null)
                            throw new Exception($"Không tìm thấy TK nợ {rowData.DebitAccNo}");
                        if (creditAcc.Payload == null)
                            throw new Exception($"Không tìm thấy TK có {rowData.CreditAccNo}");

                        var detail = new GeneralJournalDetailDTO
                        {
                            Id = Guid.NewGuid(),
                            GeneralJournalId = generalJournalId,
                            DocumentDate = rowData.DocumentDate,
                            DocumentNo = rowData.DocumentNo,
                            DateOfPeriod = rowData.DateOfPeriod,
                            Description = rowData.Description,
                            DebitAccountId = debitAcc.Payload.Id,
                            CreditAccountId = creditAcc.Payload.Id,
                            DepartmentId = unit.Payload.Id,
                            KhId = null,
                            ObjectMasterId = null
                        };

                        if (rowData.AmountDebit != 0)
                        {
                            detail.Amount = rowData.AmountDebit;
                        }
                        else if (rowData.AmountCredit != 0)
                        {
                            detail.Amount = rowData.AmountCredit;
                        }
                        else
                        {
                            detail.Amount = 0;
                        }

                        listDetail.Add(detail);

                        countDetail++;
                    }

                    await _unitOfWork.GeneralJournalDetail.InsertListAsync(listDetail, user.Adapt<User>());
                }

                return Ok(new TemplateApi<GeneralJournalDTO>(null, null, "Thêm dữ liệu thành công.", false, 0, 0, 0, 0));
            }
            catch (Exception exTran)
            {
                _logger.LogError("Lỗi khi import: {message}", exTran.Message);
                return StatusCode(500, "Import thất bại");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Lỗi khi import file: {message}", ex.Message);
            return StatusCode(500, "Đã xảy ra lỗi khi import file.");
        }
    }



    #endregion

}

