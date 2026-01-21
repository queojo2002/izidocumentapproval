using DevExpress.Data.Extensions;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.App;
using IZI.DA.Presentation.Validation.Models.AppFile;
using IZI.DA.Presentation.Validation.Models.InsertData;
using IZI.DA.Presentation.Validation.Models.Signature;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Spire.Doc;
using Spire.Doc.Documents;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/app")]
    [ApiController]
    public class AppController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AppController> _logger;
        private readonly string TEMPLATE_PATH;
        private readonly string TEMPLATE_PATH_EXCEL;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        #endregion

        #region ===[ Constructor ]=================================================================

        public AppController(IUnitOfWork unitOfWork, ILogger<AppController> logger, IWebHostEnvironment env, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _env = env;
            TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "Word/mau_app.docx");
            TEMPLATE_PATH_EXCEL = Path.Combine(env.ContentRootPath, "Templates", "Word/mau_app.xlsx");
            _config = config;
        }

        #endregion

        #region ===[ AppController ]=================================================================


        [HttpGet("getListApp")]
        public async Task<IActionResult> GetListApp(int pageNumber, int pageSize, string? searchText)
        {
            var templateApi = await _unitOfWork.App.GetAllAsync(pageNumber, pageSize, searchText);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);

            return Ok(templateApi);
        }
        [HttpGet("getListPrintFile")]
        public async Task<IActionResult> GetListPrintFile(Guid appId)
        {
            var templateApi = await _unitOfWork.App.GetByPrintFileIdAppAsync(appId);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);

            return Ok(templateApi);
        }
        [HttpGet("getListAppType")]
        public async Task<IActionResult> GetListAppType(int pageNumber, int pageSize, string? searchText)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var templateApi = await _unitOfWork.App.GetAllAppType(pageNumber, pageSize, searchText);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);

            return Ok(templateApi);
        }

        [HttpGet("getListAppNoMenuApp")]
        public async Task<IActionResult> GetListAppNoMenuApp(int pageNumber, int pageSize, string? searchText)
        {
            var templateApi = await _unitOfWork.App.GetAllAsyncAppNoMenuApp(pageNumber, pageSize, searchText);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);

            return Ok(templateApi);
        }

        [HttpGet("getListAppByCreatedBy")]
        public async Task<IActionResult> GetListAppByCreatedBy(int pageNumber, int pageSize)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var templateApi = await _unitOfWork.App.GetAllAsyncCreatedBy(idUserCurrent, pageNumber, pageSize);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);

            return Ok(templateApi);
        }

        // GET: api/App/getAppById
        [HttpGet("getAppById")]
        public async Task<IActionResult> GetAppById(Guid idApp)
        {
            var templateApi = await _unitOfWork.App.GetByIdAsync(idApp);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }


        [HttpGet("getListLog")]
        public async Task<IActionResult> GetListAppLog(Guid idApp)
        {
            var templateApi = await _unitOfWork.AppLog.GetAppLogByAppId(idApp);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpGet("getListAppLogByItemId")]
        public async Task<IActionResult> GetListAppLogByItemId(Guid itemId)
        {
            var templateApi = await _unitOfWork.AppLog.GetAppLogByItemId(itemId);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }


        // POST: api/App/getDataInApp
        [HttpPost("getDataInApp")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetDataInApp(AppFilterRequest appFilter)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            if (appFilter.Type.HasValue && appFilter.Type.Value == 1)
            {
                var templateApi = await _unitOfWork.AppField.GetDataInApp(appFilter.AppId);

                _logger.LogInformation("Thành công : {message}", templateApi.Message);
                return Ok(templateApi);
            }
            else
            {
                var templateApi = await _unitOfWork.App.GetDataInApp(appFilter.AppId, appFilter.Status, appFilter.FromDate, appFilter.ToDate, idUserCurrent);

                _logger.LogInformation("Thành công : {message}", templateApi.Message);
                return Ok(templateApi);
            }
        }


        // GET: api/App/statisticsApp
        [HttpPost("statisticsApp")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> StatisticsApp(AppFilterRequest appFilter)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var dataInApp = await _unitOfWork.App.GetDataInApp(appFilter.AppId, null, null, null, idUserCurrent);

            if (dataInApp.Payload == null)
            {
                return Ok(new TemplateApi<object>(new
                {
                    TotalUser = 0,
                    TotalData = 0,
                },
                null,
                "Lấy dữ liệu báo cáo thành công.",
                true,
                0, 0, 0, 0));
            }

            var data = dataInApp.Payload.Data;

            _logger.LogInformation("Thành công : {message}", dataInApp.Message);

            return Ok(new TemplateApi<object>(new
            {
                TotalUser = data?.Select(x => x.CreatedBy).Distinct().Count(),
                TotalData = data?.Count() ?? 0,
            },
            null,
            "Lấy dữ liệu báo cáo thành công.",
            true,
            0, 0, 0, 0));
        }

        // GET: api/App/statisticsAppRange
        [HttpPost("statisticsAppRange")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> StatisticsAppRange(AppFilterRequest appFilter)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            int yearTarget = DateTime.Now.Year;

            if (appFilter.Year.HasValue)
            {
                yearTarget = appFilter.Year.Value;
            }

            DateTime fromDate = new DateTime(yearTarget, 1, 1);

            DateTime toDate = new DateTime(yearTarget, 12, 31, 23, 59, 59, 999);


            var dataInApp = await _unitOfWork.App.GetDataInApp(appFilter.AppId, appFilter.Status, fromDate, toDate, idUserCurrent);

            if (dataInApp.Payload == null)
            {
                return Ok(new TemplateApi<object>(new
                {
                    DataByYear = new { Year = yearTarget, Count = 0 },
                },
                null,
                "Lấy dữ liệu báo cáo thành công.",
                true,
                0, 0, 0, 0));
            }

            var data = dataInApp.Payload.Data;

            var groupByYear = data?.GroupBy(d => Convert.ToDateTime(d.CreatedAt).Year)
                               .Select(g => new
                               {
                                   Year = g.Key,
                                   Count = g.Count(),
                               })
                               .FirstOrDefault();

            if (groupByYear == null)
            {
                return Ok(new TemplateApi<object>(new
                {
                    DataByYear = groupByYear,
                },
            null,
            "Lấy dữ liệu báo cáo thành công.",
            true,
            0, 0, 0, 0));
            }

            _logger.LogInformation("Thành công : {message}", dataInApp.Message);

            return Ok(new TemplateApi<object>(new
            {
                DataByYear = groupByYear,
            },
            null,
            "Lấy dữ liệu báo cáo thành công.",
            true,
            0, 0, 0, 0));
        }




        [HttpPost("statisticsAppQuarter")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> StatisticsAppQuarter(AppFilterRequest appFilter)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            int yearTarget = DateTime.Now.Year;

            if (appFilter.Year.HasValue)
            {
                yearTarget = appFilter.Year.Value;
            }

            DateTime fromDate = new DateTime(yearTarget, 1, 1);

            DateTime toDate = new DateTime(yearTarget, 12, 31, 23, 59, 59, 999);

            var dataInApp = await _unitOfWork.App.GetDataInApp(
                appFilter.AppId,
                appFilter.Status,
                fromDate,
                toDate,
                idUserCurrent
            );

            if (dataInApp.Payload == null)
            {
                return Ok(new TemplateApi<object>(new
                {
                    DataByQuarter = new List<object>
            {
                new { Quarter = 1, Year = yearTarget, Count = 0 },
                new { Quarter = 2, Year = yearTarget, Count = 0 },
                new { Quarter = 3, Year = yearTarget, Count = 0 },
                new { Quarter = 4, Year = yearTarget, Count = 0 },
            }
                },
                null,
                "Lấy dữ liệu báo cáo thành công.",
                true,
                0, 0, 0, 0));
            }

            var data = dataInApp.Payload.Data;
            var targetYear = appFilter.FromDate?.Year ?? DateTime.Now.Year;

            // Group theo quý trong năm
            var grouped = data
                            .Where(d => d.CreatedAt?.Year == targetYear)
                            .GroupBy(d =>
                            {
                                int quarter = (d.CreatedAt.Month - 1) / 3 + 1;
                                return quarter;
                            })
                            .ToDictionary(
                                g => g.Key,
                                g => new
                                {
                                    Quarter = g.Key,
                                    Year = targetYear,
                                    Count = g.Count()
                                }
                            );


            // Đảm bảo có đủ 4 quý
            var result = Enumerable.Range(1, 4)
                .Select(q => grouped.ContainsKey(q)
                    ? grouped[q]
                    : new
                    {
                        Quarter = q,
                        Year = targetYear,
                        Count = 0
                    })
                .OrderBy(x => x.Quarter)
                .ToList();

            return Ok(new TemplateApi<object>(new
            {
                DataByQuarter = result
            },
            null,
            "Lấy dữ liệu báo cáo thành công.",
            true,
            0, 0, 0, 0));
        }



        [HttpPost("statisticsAppMonth")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> StatisticsAppMonth(AppFilterRequest appFilter)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            int yearTarget = DateTime.Now.Year;
            if (appFilter.Year.HasValue)
            {
                yearTarget = appFilter.Year.Value;
            }

            DateTime fromDate = new DateTime(yearTarget, 1, 1);
            DateTime toDate = new DateTime(yearTarget, 12, 31, 23, 59, 59, 999);

            var dataInApp = await _unitOfWork.App.GetDataInApp(
                appFilter.AppId,
                appFilter.Status,
                fromDate,
                toDate,
                idUserCurrent
            );

            if (dataInApp.Payload == null)
            {
                return Ok(new TemplateApi<object>(new
                {
                    DataByMonth = Enumerable.Range(1, 12).Select(m => new MonthStatisticDTO
                    {
                        Month = m,
                        Year = yearTarget,
                        Count = 0
                    }).ToList()
                },
                null,
                "Lấy dữ liệu báo cáo theo tháng thành công.",
                true,
                0, 0, 0, 0));
            }

            var data = dataInApp.Payload.Data;

            // Group theo tháng
            var grouped = data
                .Where(d => d.CreatedAt?.Year == yearTarget)
                .GroupBy(d => d.CreatedAt!.Month)
                .ToDictionary(
                    g => g.Key,
                    g => new MonthStatisticDTO
                    {
                        Month = g.Key,
                        Year = yearTarget,
                        Count = g.Count()
                    });

            // Đảm bảo có đủ 12 tháng
            var result = Enumerable.Range(1, 12)
                .Select(m => grouped.ContainsKey(m)
                    ? grouped[m]
                    : new MonthStatisticDTO
                    {
                        Month = m,
                        Year = yearTarget,
                        Count = 0
                    })
                .OrderBy(x => x.Month)
                .ToList();

            return Ok(new TemplateApi<object>(new
            {
                DataByMonth = result
            },
            null,
            "Lấy dữ liệu báo cáo theo tháng thành công.",
            true,
            0, 0, 0, 0));
        }


        [HttpPost("statisticsAppDay")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> StatisticsAppDay(AppFilterRequest appFilter)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            DateTime fromDate, toDate;

            if (appFilter.FromDate.HasValue && appFilter.ToDate.HasValue)
            {
                fromDate = appFilter.FromDate.Value.Date;
                toDate = appFilter.ToDate.Value.Date;
            }
            else
            {
                var now = DateTime.Now;
                fromDate = new DateTime(now.Year, now.Month, 1);
                toDate = fromDate.AddMonths(1).AddDays(-1); // ngày cuối tháng
            }


            if ((toDate - fromDate).TotalDays > 31)
            {
                return BadRequest("Khoảng thời gian không được vượt quá 31 ngày.");
            }

            var dataInApp = await _unitOfWork.App.GetDataInApp(
                appFilter.AppId,
                appFilter.Status,
                fromDate.Date,
                toDate.Date,
                idUserCurrent
            );

            var data = dataInApp.Payload?.Data ?? new List<dynamic>();

            // Gom nhóm theo ngày
            var grouped = data
                .Where(d => d.CreatedAt!.Date >= fromDate && d.CreatedAt!.Date <= toDate)
                .GroupBy(d => d.CreatedAt!.Date)
                .ToDictionary(
                    g => g.Key,
                    g => g.Count()
                );

            // Tạo danh sách đủ ngày trong khoảng
            var result = Enumerable.Range(0, (toDate - fromDate).Days + 1)
                .Select(i =>
                {
                    var currentDate = fromDate.AddDays(i);
                    return new
                    {
                        Date = currentDate.ToString("yyyy-MM-dd"),
                        Count = grouped.ContainsKey(currentDate) ? grouped[currentDate] : 0
                    };
                })
                .ToList();

            return Ok(new TemplateApi<object>(new
            {
                DataByDate = result
            },
            null,
            "Lấy dữ liệu báo cáo theo ngày thành công.",
            true,
            0, 0, 0, 0));
        }




        // GET: api/App/exportExcelDynamic
        //[HttpPost("exportExcelDynamic")]
        //[Authorize(ListRole.User)]
        //public async Task<IActionResult> ExportExcelDynamic(AppFilterRequest appFilter)
        //{
        //    var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        //    var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        //    var templateApi = await _unitOfWork.App.GetDataInApp(appFilter.AppId, appFilter.Status, appFilter.FromDate, appFilter.ToDate, idUserCurrent);

        //    if (templateApi.Payload == null || templateApi.Payload.AppFields == null)
        //    {
        //        return Ok(new TemplateApi<AppModel>(null, null, "Không có dữ liệu để xuất.", false, 0, 0, 0, 0));
        //    }
        //    else if (templateApi.Payload.AppFields.Count == 0)
        //    {
        //        return Ok(new TemplateApi<AppModel>(null, null, "Không có dữ liệu để xuất.", false, 0, 0, 0, 0));
        //    }
        //    else if (templateApi.Payload.Data == null || templateApi.Payload.Data.Count == 0)
        //    {
        //        return Ok(new TemplateApi<AppModel>(null, null, "Không có dữ liệu để xuất.", false, 0, 0, 0, 0));
        //    }

        //    var app = templateApi.Payload.App;

        //    var appFields = templateApi.Payload.AppFields;
        //    var listAppFile = await _unitOfWork.AppField.GetByAppIdAsync(app.Id);
        //    var listCategoryItem = await _unitOfWork.CategoryItem.GetAllAsync(0, 0);
        //    var keyApp = "";
        //    try
        //    {

        //        using (var stream = new MemoryStream())
        //        {
        //            using (var package = new ExcelPackage(stream))
        //            {

        //                ExcelWorksheet workSheet1;
        //                workSheet1 = package.Workbook.Worksheets.Add(app.AppName);


        //                #region ===[ WORKSHEET 1 ]=============================================================
        //                workSheet1.Cells[1, 1].Value = "Mã phiếu";
        //                workSheet1.Column(1).Width = 30;
        //                workSheet1.Cells[1, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                workSheet1.Cells[1, 1].Style.Font.Bold = true;
        //                workSheet1.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //                workSheet1.Cells[1, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        //                workSheet1.Cells[1, 1].Style.Font.Size = 13;
        //                workSheet1.Cells[1, 1, 1, 1].AutoFilter = true;
        //                workSheet1.Cells[1, 1, 1, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                workSheet1.Cells[1, 1, 1, 1].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#A6A6A6"));
        //                int columnIndex = 2;

        //                foreach (var appField in appFields)
        //                {
        //                    var field = await _unitOfWork.Field.GetByIdAsync(appField.FieldId);

        //                    if (field.Payload == null) { continue; }



        //                    if (field.Payload.Type == FieldTypeDTO.Details)
        //                    {

        //                        var nameAppDetail = await _unitOfWork.App.GetByIdAsync(appField.AppIdDetails ?? Guid.Empty);
        //                        var detailApp = await _unitOfWork.AppField.GetByAppIdAsync(appField.AppIdDetails ?? Guid.Empty);

        //                        var keyDetail = listAppFile.ListPayload?.FirstOrDefault(x => x.AppIdDetails == appField.AppIdDetails)?.Key;

        //                        keyApp = keyDetail;
        //                        var detailSheet = package.Workbook.Worksheets.Add(nameAppDetail.Payload.AppName);
        //                        detailSheet.Cells[1, 1].Value = "Mã phiếu";
        //                        detailSheet.Column(1).Width = 30;
        //                        detailSheet.Cells[1, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                        detailSheet.Cells[1, 1].Style.Font.Bold = true;
        //                        detailSheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //                        detailSheet.Cells[1, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        //                        detailSheet.Cells[1, 1].Style.Font.Size = 13;
        //                        detailSheet.Cells[1, 1, 1, 1].AutoFilter = true;
        //                        detailSheet.Cells[1, 1, 1, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                        detailSheet.Cells[1, 1, 1, 1].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#A6A6A6"));
        //                        int columnIndexDetail = 2;
        //                        foreach (var item in detailApp.ListPayload)
        //                        {
        //                            var fieldDetail = await _unitOfWork.Field.GetByIdAsync(appField.FieldId);

        //                            if (fieldDetail.Payload == null) { continue; }


        //                            detailSheet.Cells[1, columnIndexDetail].Value = item.Name;
        //                            detailSheet.Column(columnIndexDetail).Width = 25;
        //                            detailSheet.Cells[1, columnIndexDetail].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                            detailSheet.Cells[1, columnIndexDetail].Style.Font.Bold = true;
        //                            detailSheet.Cells[1, columnIndexDetail].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //                            detailSheet.Cells[1, columnIndexDetail].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        //                            detailSheet.Cells[1, columnIndexDetail].Style.Font.Size = 13;
        //                            if (fieldDetail.Payload.Type == FieldTypeDTO.DateTime)
        //                            {
        //                                detailSheet.Column(columnIndexDetail).Style.Numberformat.Format = "dd/MM/yyyy";
        //                            }
        //                            else if (fieldDetail.Payload.Type == FieldTypeDTO.Currency)
        //                            {
        //                                detailSheet.Column(columnIndexDetail).Style.Numberformat.Format = "#,##0";
        //                            }
        //                            else if (fieldDetail.Payload.Type == FieldTypeDTO.Text ||
        //                                     fieldDetail.Payload.Type == FieldTypeDTO.TextArea ||
        //                                     fieldDetail.Payload.Type == FieldTypeDTO.Email)
        //                            {
        //                                detailSheet.Column(columnIndexDetail).Style.Numberformat.Format = "@";
        //                                detailSheet.Column(columnIndexDetail).Style.WrapText = true;

        //                            }

        //                            columnIndexDetail++;
        //                        }
        //                        detailSheet.Cells[1, 1, 1, columnIndexDetail - 1].AutoFilter = true;
        //                        detailSheet.Cells[1, 1, 1, columnIndexDetail - 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                        detailSheet.Cells[1, 1, 1, columnIndexDetail - 1].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#A6A6A6"));
        //                        int detailRow = 2;
        //                        foreach (var parent in templateApi.Payload.Data)
        //                        {
        //                            var parentDict = (IDictionary<string, object>)parent;
        //                            var idTableNew = parentDict.ContainsKey("Id") ? parentDict["Id"]?.ToString() : "";
        //                            var listDetail = await _unitOfWork.App.GetAppByAddIdAsync(app.Id, new Guid(idTableNew));
        //                            if (listDetail?.Payload?.Data == null)
        //                                continue;
        //                            if (listDetail.Payload.Data is IDictionary<string, object> detailDict)
        //                            {
        //                                var MaPhieu = detailDict.ContainsKey("ReferenceCode") ? detailDict["ReferenceCode"]?.ToString() : "";
        //                                if (detailDict.ContainsKey(keyDetail) && detailDict[keyDetail] is IEnumerable<object> detailList)
        //                                {
        //                                    foreach (var item in detailList)
        //                                    {
        //                                        var firstCategoryId = detailApp.ListPayload?.FirstOrDefault(x => x.CategoryId != null)?.CategoryId;
        //                                        var Category = detailApp.ListPayload?.FirstOrDefault(x => x.CategoryId == firstCategoryId);
        //                                        if (item is IDictionary<string, object> detailItem)
        //                                        {
        //                                            int col = 2;
        //                                            foreach (var itemDetail in detailApp.ListPayload)
        //                                            {
        //                                                var key = itemDetail.Key;
        //                                                var fieldDetail = await _unitOfWork.Field.GetByIdAsync(itemDetail.FieldId);

        //                                                object? cellValue = null;
        //                                                if (detailItem.ContainsKey(key))
        //                                                {
        //                                                    cellValue = detailItem[key];
        //                                                }

        //                                                if (fieldDetail?.Payload?.Type == FieldTypeDTO.DateTime)
        //                                                {
        //                                                    if (DateTime.TryParse(cellValue?.ToString(), out var dateValue))
        //                                                    {
        //                                                        detailSheet.Cells[detailRow, col].Value = dateValue;
        //                                                        detailSheet.Cells[detailRow, col].Style.Numberformat.Format = "dd/MM/yyyy";
        //                                                    }
        //                                                    else if (fieldDetail?.Payload?.Type == FieldTypeDTO.Currency)
        //                                                    {
        //                                                        detailSheet.Cells[detailRow, col].Value = dateValue;
        //                                                        detailSheet.Cells[detailRow, col].Style.Numberformat.Format = "#,##0";
        //                                                    }
        //                                                    else
        //                                                    {
        //                                                        detailSheet.Cells[detailRow, col].Value = cellValue;
        //                                                    }
        //                                                }
        //                                                else if (fieldDetail?.Payload?.Type == FieldTypeDTO.Category)
        //                                                {
        //                                                    var nameCategory = listCategoryItem?.ListPayload?.FirstOrDefault(x => x.CategoryId == Category.CategoryId && x.Value?.ToString() == cellValue?.ToString())?.Name;
        //                                                    detailSheet.Cells[detailRow, col].Value = nameCategory;
        //                                                }
        //                                                else
        //                                                {
        //                                                    detailSheet.Cells[detailRow, col].Value = cellValue;
        //                                                }

        //                                                detailSheet.Cells[detailRow, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                                                detailSheet.Cells[detailRow, col].Style.Font.Size = 13;
        //                                                col++;
        //                                            }

        //                                            detailSheet.Cells[detailRow, 1].Value = MaPhieu;
        //                                            detailSheet.Cells[detailRow, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                                            detailSheet.Cells[detailRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
        //                                            detailSheet.Cells[detailRow, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        //                                            detailSheet.Cells[detailRow, 1].Style.Font.Size = 13;
        //                                            detailRow++;
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        workSheet1.Cells[1, columnIndex].Value = appField.Name;
        //                        workSheet1.Column(columnIndex).Width = 25;
        //                        workSheet1.Cells[1, columnIndex].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                        workSheet1.Cells[1, columnIndex].Style.Font.Bold = true;
        //                        workSheet1.Cells[1, columnIndex].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //                        workSheet1.Cells[1, columnIndex].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        //                        workSheet1.Cells[1, columnIndex].Style.Font.Size = 13;
        //                        if (field.Payload.Type == FieldTypeDTO.DateTime)
        //                        {
        //                            workSheet1.Column(columnIndex).Style.Numberformat.Format = "dd/MM/yyyy";
        //                        }
        //                        else if (field.Payload.Type == FieldTypeDTO.Currency)
        //                        {
        //                            workSheet1.Column(columnIndex).Style.Numberformat.Format = "#,##0";
        //                        }
        //                        else if (field.Payload.Type == FieldTypeDTO.Text ||
        //                                 field.Payload.Type == FieldTypeDTO.TextArea ||
        //                                 field.Payload.Type == FieldTypeDTO.Email)
        //                        {
        //                            workSheet1.Column(columnIndex).Style.Numberformat.Format = "@";
        //                            workSheet1.Column(columnIndex).Style.WrapText = true;

        //                        }
        //                        columnIndex++;
        //                    }


        //                }

        //                workSheet1.Cells[1, 1, 1, columnIndex - 1].AutoFilter = true;
        //                workSheet1.Cells[1, 1, 1, columnIndex - 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                workSheet1.Cells[1, 1, 1, columnIndex - 1].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#A6A6A6"));


        //                int rowIndex = 2;

        //                foreach (var item in templateApi.Payload.Data)
        //                {
        //                    columnIndex = 2;

        //                    foreach (var appField in appFields)
        //                    {
        //                        var dict = (IDictionary<string, object>)item;
        //                        var MaPhieu = dict.ContainsKey("ReferenceCode") ? dict["ReferenceCode"]?.ToString() : "";
        //                        if (keyApp == appField.Key) continue;
        //                        var value = dict.ContainsKey(appField.Key!) ? dict[appField.Key!] : null;

        //                        workSheet1.Cells[rowIndex, columnIndex].Value = value;
        //                        workSheet1.Cells[rowIndex, columnIndex].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                        workSheet1.Cells[rowIndex, columnIndex].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
        //                        workSheet1.Cells[rowIndex, columnIndex].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        //                        workSheet1.Cells[rowIndex, columnIndex].Style.Font.Size = 13;
        //                        workSheet1.Cells[rowIndex, 1].Value = MaPhieu;
        //                        workSheet1.Cells[rowIndex, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                        workSheet1.Cells[rowIndex, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
        //                        workSheet1.Cells[rowIndex, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        //                        workSheet1.Cells[rowIndex, 1].Style.Font.Size = 13;
        //                        columnIndex++;
        //                    }

        //                    rowIndex++;
        //                }

        //                #endregion


        //                workSheet1.Cells.Style.Font.Name = "Times New Roman";
        //                package.SaveAs(stream);
        //            }

        //            stream.Position = 0;
        //            byte[] excelBytes = stream.ToArray();
        //            return File(excelBytes, MediaTypeNames.Application.Octet, "Example.xlsx");
        //        }


        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Đã xảy ra lỗi: {ex}");
        //        return StatusCode(500, ex.Message);
        //    }
        //}


        // HttpPost: /api/App/insertApp
        [HttpPost("activeListApp")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> ActiveListApp(List<Guid> idsApp)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;


            var templateApi = await _unitOfWork.App.ActiveListApp(idsApp, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);

            return Ok(templateApi);
        }

        // HttpPost: /api/App/insertApp
        [HttpPost("insertApp")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertApp(AppModel AppModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var AppDTO = AppModel.Adapt<AppDTO>();

            AppDTO.Id = Guid.NewGuid();
            AppDTO.CreatedDate = DateTime.Now;
            AppDTO.UpdatedAt = DateTime.Now;
            AppDTO.CreatedBy = idUserCurrent;
            AppDTO.IsDeleted = false;


            if (string.IsNullOrEmpty(AppDTO.AppName) || AppDTO.AppName.Trim().Length == 0)
            {
                return Ok(new TemplateApi<AppModel>(null, null, "Tên ứng dụng (AppName) không được để trống.", false, 0, 0, 0, 0));
            }

            if (string.IsNullOrEmpty(AppDTO.Prefix) || AppDTO.Prefix.Trim().Length == 0)
            {
                return Ok(new TemplateApi<AppModel>(null, null, "Tiền tố của mã phiếu không được để trống.", false, 0, 0, 0, 0));
            }
            else
            {
                var prefix = AppDTO.Prefix.Trim();

                var normalizedString = prefix.Normalize(NormalizationForm.FormD);
                var stringBuilder = new StringBuilder();

                foreach (var c in normalizedString)
                {
                    var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                    if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                    {
                        stringBuilder.Append(c);
                    }
                }
                prefix = stringBuilder.ToString().Normalize(NormalizationForm.FormC);

                prefix = Regex.Replace(prefix, @"[^A-Za-z0-9]", "");

                if (prefix.Length > 10)
                {
                    prefix = prefix.Substring(0, 10);
                    return Ok(new TemplateApi<AppDTO>(null, null, "Vui lòng nhập mã tiền tố tối đa 10 ký tự, không dấu và không ký tự đặc biệt.", false, 0, 0, 0, 0));
                }

                AppDTO.Prefix = prefix.ToString().ToUpper();
            }

            AppDTO.AppCode = HelperUtilities.GenerateSqlTableName(AppDTO.AppName.Trim().ToLower());

            string appCode = AppDTO.AppCode.Trim().ToLower();

            var existingApp = await _unitOfWork.App.GetAllAsync(0, 0);

            if (existingApp.ListPayload != null &&
                existingApp.ListPayload.Any(x => !string.IsNullOrEmpty(x.AppCode) && x.AppCode.Trim().ToLower() == appCode))
            {
                return Ok(new TemplateApi<AppModel>(null, null, "Vui lòng đặt Tên ứng dụng (AppName) khác.", false, 0, 0, 0, 0));
            }

            var user = await _unitOfWork.User.UserByIdInternal(idUserCurrent);

            if (user.Payload == null)
            {
                return Ok(new TemplateApi<AppModel>(null, null, "Không tìm thấy người dùng hiện tại.", false, 0, 0, 0, 0));
            }

            var result = await _unitOfWork.App.InsertAsync(AppDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);

            return Ok(result);
        }


        [HttpPost("insertPrintFile")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertPrintFile(PrintAttachmentMappingsDTO AppModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var result = await _unitOfWork.App.InsertPrinterFile(AppModel, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);

            return Ok(result);
        }

        // HttpPut: api/App/updateApp
        [HttpPut("updateApp")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateApp(AppModel AppModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;


            var AppDTO = AppModel.Adapt<AppDTO>();
            AppDTO.UpdatedAt = DateTime.Now;


            if (string.IsNullOrEmpty(AppDTO.AppName) || AppDTO.AppName.Trim().Length == 0)
            {
                return Ok(new TemplateApi<AppModel>(null, null, "Tên ứng dụng (AppName) không được để trống.", false, 0, 0, 0, 0));
            }


            AppDTO.AppCode = HelperUtilities.GenerateSqlTableName(AppDTO.AppName.Trim().ToLower());

            string appCode = AppDTO.AppCode.Trim().ToLower();

            var existingApp = await _unitOfWork.App.GetAllAsync(0, 0);

            var menuApp = await _unitOfWork.MenuApp.GetAllAsync(0, 0);

            var analysts = await _unitOfWork.Analyst.GetAllAsync(0, 0);

            if (existingApp.ListPayload != null)
            {
                var app = existingApp.ListPayload.FirstOrDefault(e => e.Id == AppDTO.Id);

                if (menuApp.ListPayload != null && menuApp.ListPayload.Any(e => e.AppId == AppDTO.Id) && app != null && app.Status != AppDTO.Status)
                {
                    return Ok(new TemplateApi<AppModel>(null, null, "Bạn không thể sửa trạng thái của ứng dụng này do ứng dụng này đang tồn tại ở Menu.", false, 0, 0, 0, 0));
                }
                else if (analysts.ListPayload != null && analysts.ListPayload.Any(e => e.AppId == AppDTO.Id) && app != null && app.Status != AppDTO.Status)
                {
                    return Ok(new TemplateApi<AppModel>(null, null, "Bạn không thể sửa trạng thái của ứng dụng này do ứng dụng này đang tồn tại ở Quản lý báo cáo.", false, 0, 0, 0, 0));
                }
            }

            if (existingApp.ListPayload != null &&
                existingApp.ListPayload.Any(x => !string.IsNullOrEmpty(x.AppCode) && x.AppCode.Trim().ToLower() == appCode && x.Id != AppDTO.Id))
            {
                return Ok(new TemplateApi<AppModel>(null, null, "Vui lòng đặt Tên ứng dụng (AppName) khác.", false, 0, 0, 0, 0));
            }

            var getApp = await _unitOfWork.App.GetByIdAsync(AppDTO.Id);

            if (getApp.Payload == null)
            {
                return Ok(new TemplateApi<AppModel>(null, null, "Không tìm thấy ứng dụng để cập nhật.", false, 0, 0, 0, 0));
            }

            var result = await _unitOfWork.App.UpdateAsync(AppDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);

            return Ok(result);
        }



        [HttpPost("permissions")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertPermissions(AppPermissionsRequest appPermissionsRequest)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            AppPermissions appPermissions = new AppPermissions
            {
                AppId = appPermissionsRequest.AppId,
                RoleIds = appPermissionsRequest.RoleIds,
                UnitIds = appPermissionsRequest.UnitIds,
            };

            var result = await _unitOfWork.App.InsertPermissions(appPermissions, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        [HttpGet("permissions/role/{appId}")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListRolePermissionByAppId(Guid appId)
        {
            var templateApi = await _unitOfWork.App.GetListRolePermissionByAppId(appId);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpGet("permissions/unit/{appId}")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListUnitPermissionByAppId(Guid appId)
        {
            var templateApi = await _unitOfWork.App.GetListUnitPermissionByAppId(appId);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }



        // HttpDelete: /api/App/deleteApp
        [HttpDelete("deleteApp")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteApp(List<Guid> idApp)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;


            var result = await _unitOfWork.App.RemoveListAsync(idApp, idUserCurrent, nameUserCurrent);

            return Ok(result);
        }


        [HttpDelete("deleteData")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteData([FromBody] DeleteData data)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            try
            {
                var user = await _unitOfWork.User.UserByIdInternal(idUserCurrent);

                var result = await _unitOfWork.App.RemoveListDataAsync(data.listIdTableNew, data.AppId, idUserCurrent, nameUserCurrent);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Xóa dữ liệu động thất bại: {Message}", ex.Message);

                if (ex.Message.Contains("The DELETE statement conflicted with the REFERENCE constraint"))
                {
                    return Ok(new TemplateApi<AppModel>(null, null, "Không thể xóa danh sách dữ liệu này vì đang có dữ liệu được liên kết với dữ liệu khác. Vui lòng xóa hoặc cập nhật các thông tin liên quan trước.", false, 0, 0, 0, 0));
                }

                return Ok(new TemplateApi<AppModel>(null, null, "Đã xảy ra lỗi trong quá trình xóa. Vui lòng thử lại hoặc liên hệ quản trị viên.", false, 0, 0, 0, 0));
            }
        }

        [HttpGet("getAppByAppId")]
        //[Authorize(ListRole.User)]
        public async Task<IActionResult> GetAppByAppId(Guid appId, Guid idTableNew)
        {
            var templateApi = await _unitOfWork.App.GetAppByAddIdAsync(appId, idTableNew);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }


        [HttpGet("getListAppByType")]
        public async Task<IActionResult> GetListAppByType(int pageNumber, int pageSize, short type)
        {
            var templateApi = await _unitOfWork.App.GetAllByTypeAsync(pageNumber, pageSize, type);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);

            return Ok(templateApi);
        }

        [HttpGet("getListAppFileByApp")]
        public async Task<IActionResult> GetListAppFileByApp(int pageNumber, int pageSize, Guid appId, Guid itemId)
        {
            var templateApi = await _unitOfWork.App.GetAllAppFileByAppId(pageNumber, pageSize, appId, itemId);

            _logger.LogInformation("Thành công : {message}", templateApi.Message);

            return Ok(templateApi);
        }

        [HttpDelete("deleteListAppFile")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteListAppFile(List<Guid> ids)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            try
            {
                var result = await _unitOfWork.App.DeleteListAppFile(ids, idUserCurrent, nameUserCurrent);

                return Ok(result);
            }
            catch (Exception)
            {
                return Ok(new TemplateApi<AppModel>(null, null, "Đã xảy ra lỗi trong quá trình xóa. Vui lòng thử lại hoặc liên hệ quản trị viên.", false, 0, 0, 0, 0));
            }
        }

        [HttpPost("insertAppFile")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertAppFile(AppFileDynamicModel model)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            try
            {
                var appFile = model.Adapt<AppFileDynamic>();
                appFile.Id = Guid.NewGuid();
                appFile.CreatedBy = idUserCurrent;
                appFile.UpdatedAt = DateTime.Now;
                appFile.CreatedDate = DateTime.Now;


                var result = await _unitOfWork.App.InsertAppFile(appFile, idUserCurrent, nameUserCurrent);

                return Ok(result);
            }
            catch (Exception)
            {
                return Ok(new TemplateApi<AppModel>(null, null, "Đã xảy ra lỗi trong quá trình xóa. Vui lòng thử lại hoặc liên hệ quản trị viên.", false, 0, 0, 0, 0));
            }
        }

        [HttpGet("getDataAppByRecordCountAsync")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetDataAppByRecordCountAsync()
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.App.GetDatasAppsByRecordCountAsync(idUserCurrent);

            return Ok(templateApi);
        }
        private async Task<byte[]> ExportWordToBytes_FreeSpire(Guid appId, Guid idTableNew)
        {
            // ================= LOAD TEMPLATE =================
            var result = await _unitOfWork.App.GetByPrintFileIdAppAsync(appId);
            var idFile = result?.ListPayload?.FirstOrDefault()?.AttachmentFileId ?? Guid.Empty;

            var attachment = await _unitOfWork.AttachmentFile.GetByIdAsync(idFile);
            if (attachment?.Payload == null)
                throw new Exception("Không tìm thấy file template");

            var templatePath = Path.Combine(
                _env.ContentRootPath,
                "Templates/Word",
                attachment.Payload.FileName);

            var doc = new Spire.Doc.Document();
            doc.LoadFromFile(templatePath);

            // ================= DATA =================
            var listAppField = await _unitOfWork.AppField.GetByAppIdAsync(appId);
            var listUser = await _unitOfWork.User.GetAllAsync(0, 0);
            var listUnit = await _unitOfWork.Unit.GetAllAsync(0, 0);

            var listCategoryItem = await _unitOfWork.CategoryItem.GetAllAsync(0, 0);
            var app = await _unitOfWork.App.GetByIdAsync(appId);
            var listWorkflowApp = await _unitOfWork.WorkFlow.GetListWorkflowAppByAppId(appId,idTableNew);
            var generalInformation = await _unitOfWork.GeneralInformation.GetByIdAsync();
            var data = await _unitOfWork.App.GetAppByAddIdAsync(appId, idTableNew);
            var fielOption = await _unitOfWork.FieldOption.GetAllAsync(0, 0);
            var json = JObject.FromObject(data.Payload.Data);
            Guid idUnit = listUser.ListPayload.Where(x => x.Id == new Guid(json["CreatedBy"]?.ToString())).Select(x => x.UnitId).FirstOrDefault();
            var unitName = await _unitOfWork.Unit.GetByIdAsync(idUnit);
            // ================= HELPER =================
            void Replace(string key, string value)
            {
                doc.Replace($"{{{key}}}", value ?? "", true, true);
            }

            void ReplaceParagraphText(Paragraph p, string key)
            {
                p.Replace(
                    new Regex(@"\{" + Regex.Escape(key) + @"\}"),
                    ""
                );
            }


            Replace("ReferenceCode", json["ReferenceCode"]?.ToString());
            Replace("Title", json["Title"]?.ToString());
            Replace("AppName", app.Payload.AppName.ToUpper());
            Replace("CompanyName", generalInformation.Payload.OrganizationName);
            Replace("UserName", listUser.ListPayload.Where(x => x.Id == new Guid(json["CreatedBy"]?.ToString())).FirstOrDefault().FullName);
            Replace("UnitName", unitName.Payload.UnitName);

            // ================= FIELDS =================
            foreach (var item in listAppField.ListPayload)
            {
                var field = await _unitOfWork.Field.GetByIdAsync(item.FieldId);
                if (field?.Payload == null) continue;

                string value = "";

                switch (field.Payload.Type)
                {
                    case FieldTypeDTO.ListUnit:
                        {
                            var raw = json[item.Key]?.ToString() ?? "";
                            var names = new List<string>();

                            if (raw.StartsWith("["))
                            {
                                foreach (var v in JArray.Parse(raw))
                                {
                                    Guid id;
                                    if (Guid.TryParse(v.ToString(), out id))
                                    {
                                        var name = listUnit.ListPayload
                                            .FirstOrDefault(x => x.Id == id)?.UnitName;
                                        if (!string.IsNullOrEmpty(name))
                                            names.Add(name);
                                    }
                                }
                            }
                            else
                            {
                                Guid unitId;
                                if (Guid.TryParse(raw, out unitId))
                                {
                                    var name = listUnit.ListPayload
                                        .FirstOrDefault(x => x.Id == unitId)?.UnitName;
                                    if (!string.IsNullOrEmpty(name))
                                        names.Add(name);
                                }
                            }

                            value = string.Join(", ", names);
                            break;
                        }

                    case FieldTypeDTO.ListUser:
                        {
                            Guid userId;
                            if (Guid.TryParse(json[item.Key]?.ToString(), out userId))
                            {
                                value = listUser.ListPayload
                                    .FirstOrDefault(x => x.Id == userId)?.FullName ?? "";
                            }
                            break;
                        }

                    case FieldTypeDTO.DateTime:
                        {
                            DateTime dt;
                            if (DateTime.TryParse(json[item.Key]?.ToString(), out dt))
                                value = dt.ToString("dd/MM/yyyy");
                            break;
                        }

                    case FieldTypeDTO.Category:
                        {
                            value = listCategoryItem.ListPayload
                                .FirstOrDefault(x => x.CategoryId == item.CategoryId)?.Name ?? "";
                            break;
                        }
                    case FieldTypeDTO.Lookup:
                        {
                            var raw = json[item.Key]?.ToString();
                            if (string.IsNullOrWhiteSpace(raw))
                                break;

                            var results = new List<string>();

                            if (raw.Trim().StartsWith("["))
                            {
                                JArray arr;
                                try
                                {
                                    arr = JArray.Parse(raw);
                                }
                                catch
                                {
                                    break;
                                }

                                if (arr.Count == 1 && arr[0].Type == JTokenType.Array)
                                    arr = (JArray)arr[0];

                                foreach (var v in arr)
                                {
                                    if (!Guid.TryParse(v?.ToString(), out var lookupId))
                                        continue;

                                    var appLookup = await _unitOfWork.App
                                        .GetAppByAddIdAsync(item.AppIdLookup ?? Guid.Empty, lookupId);

                                    var dataLookup = appLookup?.Payload?.Data;
                                    if (dataLookup == null)
                                        continue;
                                    var jsonLookup = JObject.FromObject(dataLookup);
                                    var refCode = jsonLookup["ReferenceCode"]?.ToString();
                                    var title = jsonLookup["Title"]?.ToString();

                                    results.Add($"{refCode} - {title}".Trim(' ', '-'));
                                }
                            }
                            else
                            {
                                if (!Guid.TryParse(raw, out Guid lookupId))
                                    break;

                                var appLookup = await _unitOfWork.App
                                    .GetAppByAddIdAsync(item.AppIdLookup ?? Guid.Empty, lookupId);

                                var dataLookup = appLookup?.Payload?.Data;
                                if (dataLookup == null)
                                    break;
                                var jsonLookup = JObject.FromObject(dataLookup);
                                var refCode = jsonLookup["ReferenceCode"]?.ToString();
                                var title = jsonLookup["Title"]?.ToString();

                                results.Add($"{refCode} - {title}".Trim(' ', '-'));
                            }

                            value = string.Join(", ", results);
                            break;
                        }
                    case FieldTypeDTO.Checkbox:
                        {
                            var names = new List<string>();
                            var raw = json[item.Key]?.ToString();

                            if (string.IsNullOrWhiteSpace(raw))
                                break;

                            var options = fielOption.ListPayload
                                .Where(x => x.AppFieldId == item.Id)
                                .ToDictionary(x => x.Value, x => x.Label);
                            var arr = JArray.Parse(raw);
                            if (arr.Count == 1 && arr[0].Type == JTokenType.Array)
                                arr = (JArray)arr[0];

                            foreach (var v in arr)
                                if (options.TryGetValue(v.ToString(), out string label))
                                    names.Add(label);

                            value = string.Join(", ", names);
                            break;
                        }
                    case FieldTypeDTO.Radio:
                        {
                           
                            var raw = json[item.Key]?.ToString();

                            if (string.IsNullOrWhiteSpace(raw))
                                break;

                            var options = fielOption.ListPayload.Where(x => x.AppFieldId == item.Id && x.Value == raw);
                            

                            value = options.FirstOrDefault().Label;
                            break;
                        }
                    case FieldTypeDTO.Dropdown:
                        {
                            var names = new List<string>();
                            var raw = json[item.Key]?.ToString();

                            if (string.IsNullOrWhiteSpace(raw))
                                break;

                            var options = fielOption.ListPayload
                                .Where(x => x.AppFieldId == item.Id)
                                .ToDictionary(x => x.Value, x => x.Label);
                            var arr = JArray.Parse(raw);
                            if (arr.Count == 1 && arr[0].Type == JTokenType.Array)
                                arr = (JArray)arr[0];

                            foreach (var v in arr)
                                if (options.TryGetValue(v.ToString(), out string label))
                                    names.Add(label);

                            value = string.Join(", ", names);
                            break;
                        }
                    case FieldTypeDTO.File:
                        {
                            var token = json[item.Key];


                            if (token == null || token.Type == JTokenType.Null)
                            {
                                value = "";
                                break;
                            }

                            try
                            {
                                JArray arr;

                                if (token.Type == JTokenType.Array)
                                {
                                    arr = (JArray)token;
                                }
                                else if (token.Type == JTokenType.Object)
                                {
                                    arr = new JArray(token);
                                }
                                else
                                {
                                    arr = JArray.Parse(token.ToString());
                                }

                                var fileNames = arr
                                    .Select(x => x?["name"]?.ToString())
                                    .Where(name => !string.IsNullOrWhiteSpace(name));

                                value = string.Join(", ", fileNames);
                            }
                            catch
                            {
                                value = "";
                            }

                            break;
                        }
                    case FieldTypeDTO.Details:
                        continue;

                    default:
                        value = json[item.Key]?.ToString() ?? "";
                        break;
                }

                Replace(item.Key, value);
            }

            // ================= DETAILS TABLE =================
            foreach (var detailField in listAppField.ListPayload)
            {
                if (detailField.Field.Type != FieldTypeDTO.Details)
                    continue;

                var detailData = json[detailField.Key] as JArray;
                if (detailData == null || detailData.Count == 0)
                    continue;

                foreach (Section sec in doc.Sections)
                {
                    foreach (Table table in sec.Tables)
                    {

                        if (string.IsNullOrEmpty(table.Title) ||
                        !table.Title.Trim().Equals($"{{{detailField.Key}}}", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }


                        // tìm template row chứa COLUMN_
                        TableRow templateRow = null;
                        foreach (TableRow row in table.Rows)
                        {
                            foreach (TableCell cell in row.Cells)
                            {
                                foreach (Paragraph p in cell.Paragraphs)
                                {
                                    if (p.Text.Contains("COLUMN_"))
                                    {
                                        templateRow = row;
                                        break;
                                    }
                                }
                                if (templateRow != null) break;
                            }
                            if (templateRow != null) break;
                        }

                        if (templateRow == null) continue;

                        // lấy column keys
                        var columnKeys = new List<string>();
                        foreach (TableCell cell in templateRow.Cells)
                        {
                            columnKeys.Add(
                                cell.Paragraphs[0].Text.Trim('{', '}')
                            );
                        }

                        int index = table.Rows.IndexOf(templateRow);
                        table.Rows.Remove(templateRow);

                        foreach (JObject rowData in detailData)
                        {
                            var newRow = (TableRow)templateRow.Clone();

                            for (int i = 0; i < columnKeys.Count; i++)
                            {
                                
                                newRow.Cells[i].Paragraphs[0].Text =
                                    rowData[columnKeys[i]]?.ToString() ?? "";
                            }

                            table.Rows.Insert(index++, newRow);
                        }
                    }
                }
            }

            // ================= SIGNATURE =================
            var signatures = new List<SignatureInfoModel>();

            if (listWorkflowApp?.Payload?.IsSignature == true)
            {
                var histories = await _unitOfWork.WorkFlowHistory
                    .GetWorkFlowHistory(idTableNew, 0, 0);

                var history = histories?.ListPayload?.FirstOrDefault();
                if (history != null)
                {
                    foreach (var userId in history.DigitalSignatureUserIds)
                    {
                        var sign = await _unitOfWork.Signature.GetListSignatureByUserId(userId);
                        var active = sign?.ListPayload?.FirstOrDefault(x => x.IsActive);

                        if (active?.ImageFile == null) continue;

                        signatures.Add(new SignatureInfoModel
                        {
                            FullName = active.CreatedByFullName,
                            Base64Image = Convert.ToBase64String(active.ImageFile)
                        });

                        foreach (Section sec in doc.Sections)
                        {
                            foreach (Paragraph p in sec.Paragraphs)
                            {
                                if (p.Text.Contains("{SIGNATURE}"))
                                {
                                    ReplaceParagraphText(p, "SIGNATURE");
                                    var pic = p.AppendPicture(active.ImageFile);
                                    pic.Width = 100;
                                }
                            }
                        }
                    }
                }
            }
            var logoBytes = generalInformation.Payload.Logo;
            if (logoBytes != null && logoBytes.Length > 0)
            {
                foreach (Section sec in doc.Sections)
                {
                    foreach (Paragraph p in sec.Paragraphs)
                    {
                        if (p.Text.Contains("{LogoCompany}"))
                        {
                            ReplaceParagraphText(p, "LogoCompany");
                            var picture = p.AppendPicture(logoBytes);
                            picture.Width = 60;
                            picture.Height = 30;
                            break;
                        }
                    }
                }
            }
            if (logoBytes != null && logoBytes.Length > 0)
            {
                foreach (Section sec in doc.Sections)
                {
                    foreach (Table table in sec.Tables)
                    {
                        foreach (TableRow row in table.Rows)
                        {
                            foreach (TableCell cell in row.Cells)
                            {
                                foreach (Paragraph p in cell.Paragraphs)
                                {
                                    if (p.Text.Contains("{LogoCompany}"))
                                    {
                                        p.Text = "";

                                        var pic = p.AppendPicture(logoBytes);
                                        pic.Width = 60;
                                        pic.Height = 30;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (logoBytes != null && logoBytes.Length > 0)
            {
                foreach (Section sec in doc.Sections)
                {
                    foreach (HeaderFooter header in sec.HeadersFooters)
                    {
                        
                        foreach (Paragraph p in header.Paragraphs)
                        {
                            if (p.Text.Contains("{LogoCompany}"))
                            {
                                // xóa placeholder
                                p.Text = p.Text.Replace("{LogoCompany}", "");

                                // chèn ảnh
                                var picture = p.AppendPicture(logoBytes);
                                picture.Width = 60;
                                picture.Height = 30;
                                break;
                            }
                        }
                    }
                }
            }
            // ================= SAVE =================
            using var ms = new MemoryStream();
            doc.SaveToStream(ms, FileFormat.Docx);
            return ms.ToArray();
        }



        //private async Task<ExportWordResult> ExportWordToBytes(Guid appId, Guid idTableNew)
        //{
        //    var result = await _unitOfWork.App.GetByPrintFileIdAppAsync(appId);
        //    var idFile = result?.ListPayload?.FirstOrDefault()?.AttachmentFileId ?? Guid.Empty;

        //    var attachment = await _unitOfWork.AttachmentFile.GetByIdAsync(idFile);
        //    if (attachment?.Payload == null)
        //        throw new Exception("Không tìm thấy file template");

        //    var templatePath = Path.Combine(_env.ContentRootPath, "Templates/Word", attachment.Payload.FileName);
        //    var templateBytes = System.IO.File.ReadAllBytes(templatePath);

        //    var listAppField = await _unitOfWork.AppField.GetByAppIdAsync(appId);
        //    var listUser = await _unitOfWork.User.GetAllAsync(0, 0);
        //    var listUnit = await _unitOfWork.Unit.GetAllAsync(0, 0);
        //    var listCategoryItem = await _unitOfWork.CategoryItem.GetAllAsync(0, 0);
        //    var app = await _unitOfWork.App.GetByIdAsync(appId);
        //    var listWoflowApp = await _unitOfWork.WorkFlow.GetListWorkflowAppByAppId(appId);

        //    var map = new Dictionary<string, string>();
        //    var data = await _unitOfWork.App.GetAppByAddIdAsync(appId, idTableNew);
        //    var json = JObject.FromObject(data.Payload.Data);

        //    void AddMap(string key, string value)
        //    {
        //        map[$"{{{key}}}"] = value ?? "";
        //    }

        //    AddMap("ReferenceCode", json["ReferenceCode"]?.ToString());
        //    AddMap("Title", json["Title"]?.ToString());
        //    AddMap("AppName", app.Payload.AppName.ToUpper());

        //    foreach (var item in listAppField.ListPayload)
        //    {
        //        var field = await _unitOfWork.Field.GetByIdAsync(item.FieldId);
        //        if (field?.Payload == null) continue;

        //        switch (field.Payload.Type)
        //        {
        //            case FieldTypeDTO.ListUnit:
        //                {
        //                    var str = json[item.Key]?.ToString() ?? "";
        //                    List<string> unitNames = new();
        //                    if (str.StartsWith("["))
        //                    {
        //                        foreach (var v in JArray.Parse(str))
        //                        {
        //                            if (Guid.TryParse(v.ToString(), out Guid id))
        //                            {
        //                                var name = listUnit.ListPayload.FirstOrDefault(x => x.Id == id)?.UnitName;
        //                                if (!string.IsNullOrEmpty(name)) unitNames.Add(name);
        //                            }
        //                        }
        //                    }
        //                    else if (Guid.TryParse(str, out Guid unitId))
        //                    {
        //                        var name = listUnit.ListPayload.FirstOrDefault(x => x.Id == unitId)?.UnitName;
        //                        if (!string.IsNullOrEmpty(name)) unitNames.Add(name);
        //                    }
        //                    AddMap(item.Key, string.Join(", ", unitNames));
        //                    break;
        //                }
        //            case FieldTypeDTO.ListUser:
        //                {
        //                    var value = json[item.Key]?.ToString();
        //                    var name = "";
        //                    if (Guid.TryParse(value, out Guid userId))
        //                        name = listUser.ListPayload.FirstOrDefault(x => x.Id == userId)?.FullName ?? "";
        //                    AddMap(item.Key, name);
        //                    break;
        //                }
        //            case FieldTypeDTO.DateTime:
        //                {
        //                    var value = json[item.Key]?.ToString();
        //                    string dateText = "";
        //                    if (DateTime.TryParse(value, out DateTime dt))
        //                        dateText = dt.ToString("dd/MM/yyyy");
        //                    AddMap(item.Key, dateText);
        //                    break;
        //                }
        //            case FieldTypeDTO.Category:
        //                {
        //                    var name = listCategoryItem.ListPayload.FirstOrDefault(x => x.CategoryId == item.CategoryId)?.Name ?? "";
        //                    AddMap(item.Key, name);
        //                    break;
        //                }
        //            case FieldTypeDTO.Details:
        //                {
        //                    break;
        //                }
        //            default:
        //                AddMap(item.Key, json[item.Key]?.ToString() ?? "");
        //                break;
        //        }
        //    }
        //    templateBytes = _unitOfWork.App.ExportTemplate(templatePath, map);
        //    using (var ms = new MemoryStream())
        //    {
        //        ms.Write(templateBytes, 0, templateBytes.Length);
        //        ms.Position = 0;

        //        using (var wordDoc = WordprocessingDocument.Open(ms, true))
        //        {
        //            var body = wordDoc.MainDocumentPart.Document.Body;

        //            foreach (var item in listAppField.ListPayload.Where(x => x.Field.Type == FieldTypeDTO.Details))
        //            {
        //                var detailApp = await _unitOfWork.AppField.GetByAppIdAsync(item.AppIdDetails ?? Guid.Empty);
        //                var detailData = json[item.Key] as JArray;
        //                if (detailData == null || detailData.Count == 0)
        //                    continue;
        //                var table = body.Descendants<DocumentFormat.OpenXml.Wordprocessing.Table>()
        //                    .FirstOrDefault(t =>
        //                    {
        //                        var props = t.GetFirstChild<DocumentFormat.OpenXml.Wordprocessing.TableProperties>();
        //                        var caption = props?.GetFirstChild<DocumentFormat.OpenXml.Wordprocessing.TableCaption>();
        //                        return caption != null && caption.Val == $"{{{item.Key}}}";
        //                    });

        //                if (table != null)
        //                {
        //                    var templateRow = table.Descendants<DocumentFormat.OpenXml.Wordprocessing.TableRow>()
        //                        .FirstOrDefault(r => r.InnerText.Contains("COLUMN_"));

        //                    if (templateRow != null)
        //                    {
        //                        var baseRow = (DocumentFormat.OpenXml.Wordprocessing.TableRow)templateRow.CloneNode(true);

        //                        var columnKeys = templateRow
        //                            .Descendants<DocumentFormat.OpenXml.Wordprocessing.Text>()
        //                            .Select(x => x.Text.Trim('{', '}'))
        //                            .ToList();
        //                        templateRow.Remove();
        //                        foreach (var row in detailData)
        //                        {
        //                            var newRow = (DocumentFormat.OpenXml.Wordprocessing.TableRow)baseRow.CloneNode(true);
        //                            var cells = newRow.Descendants<DocumentFormat.OpenXml.Wordprocessing.TableCell>().ToList();

        //                            for (int i = 0; i < columnKeys.Count; i++)
        //                            {
        //                                var key = columnKeys[i];
        //                                var value = row[key]?.ToString() ?? "";

        //                                bool replaced = false;

        //                                foreach (var cell in cells)
        //                                {
        //                                    var textNodes = cell.Descendants<DocumentFormat.OpenXml.Wordprocessing.Text>().ToList();

        //                                    foreach (var t in textNodes)
        //                                    {
        //                                        var content = t.Text?.Trim();
        //                                        if (content == key || content == $"{{{key}}}")
        //                                        {
        //                                            t.Text = value;
        //                                            replaced = true;
        //                                            break;
        //                                        }
        //                                    }

        //                                    if (replaced) break;
        //                                }
        //                            }

        //                            table.Append(newRow);
        //                        }
        //                    }
        //                }
        //            }

        //            wordDoc.MainDocumentPart.Document.Save();
        //        }

        //        templateBytes = ms.ToArray();
        //    }


        //    var listSignatureImages = new List<SignatureInfoModel>();
        //    if (listWoflowApp?.Payload?.IsSignature == true)
        //    {
        //        var listWorkFlowHistory = await _unitOfWork.WorkFlowHistory.GetWorkFlowHistory(idTableNew, 0, 0);
        //        var history = listWorkFlowHistory?.ListPayload?.FirstOrDefault();
        //        if (history != null)
        //        {
        //            foreach (var userId in history.DigitalSignatureUserIds)
        //            {
        //                var kiso = await _unitOfWork.Signature.GetListSignatureByUserId(userId);
        //                var activeSign = kiso?.ListPayload?.FirstOrDefault(x => x.IsActive);
        //                if (activeSign?.ImageFile != null)
        //                {
        //                    string base64 = Convert.ToBase64String(activeSign.ImageFile);
        //                    listSignatureImages.Add(new SignatureInfoModel
        //                    {
        //                        FullName = activeSign.CreatedByFullName,
        //                        Base64Image = base64
        //                    });
        //                }
        //            }
        //        }

        //        if (listSignatureImages.Any())
        //            templateBytes = InsertImagesToPlaceholder(templateBytes, listSignatureImages);
        //    }

        //    return new ExportWordResult
        //    {
        //        WordBytes = templateBytes,
        //        Signatures = listSignatureImages
        //    };
        //}

        //[HttpGet("exportWord")]
        //public async Task<IActionResult> ExportWord(Guid appId, Guid idTableNew, string type)
        //{
        //    var data = await _unitOfWork.App.GetByPrintFileIdAppAsync(appId);
        //    var idFile = data?.ListPayload?.FirstOrDefault()?.AttachmentFileId ?? Guid.Empty;

        //    var attachment = await _unitOfWork.AttachmentFile.GetByIdAsync(idFile);
        //    if (attachment.Payload == null)
        //    {
        //        var resultData = await ExportWordByNotFIle(appId, idTableNew, type);
        //        if (type?.ToLower() == "pdf")
        //        {

        //            return File(
        //                resultData,
        //                "application/pdf",
        //                $"Phieu_{DateTime.Now:yyyyMMddHHmmss}.pdf"
        //            );
        //        }
        //        return File(resultData,
        //         "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        //         $"Phieu_{DateTime.Now:yyyyMMddHHmmss}.docx");
        //    }
        //    else
        //    {
        //        var result = await ExportWordToBytes(appId, idTableNew);

        //        if (type?.ToLower() == "pdf")
        //        {
        //            var pdfBytes = WordToPdfByGemBox(result.WordBytes);

        //            return File(
        //                pdfBytes,
        //                "application/pdf",
        //                $"Phieu_{DateTime.Now:yyyyMMddHHmmss}.pdf"
        //            );
        //        }


        //        return File(result.WordBytes,
        //         "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        //         $"Phieu_{DateTime.Now:yyyyMMddHHmmss}.docx");
        //    }
        //}

        //private byte[] WordToPdfByGemBox(byte[] wordBytes)
        //{
        //    // Kích hoạt GemBox.Document phiên bản free
        //    ComponentInfo.SetLicense("FREE-LIMITED-KEY");

        //    var tempDir = Path.GetTempPath();
        //    var docxPath = Path.Combine(tempDir, $"{Guid.NewGuid()}.docx");
        //    var pdfPath = Path.ChangeExtension(docxPath, ".pdf");

        //    System.IO.File.WriteAllBytes(docxPath, wordBytes);

        //    var document = DocumentModel.Load(docxPath);
        //    document.Save(pdfPath, new PdfSaveOptions());

        //    var pdfBytes = System.IO.File.ReadAllBytes(pdfPath);

        //    System.IO.File.Delete(docxPath);
        //    System.IO.File.Delete(pdfPath);

        //    return pdfBytes;
        //}


        [HttpGet("previewWord")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> PreviewWord(Guid appId, Guid idTableNew)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            string html;

            var data = await _unitOfWork.App.GetByPrintFileIdAppAsync(appId);
            var idFile = data?.ListPayload?.FirstOrDefault()?.AttachmentFileId ?? Guid.Empty;
            var attachment = await _unitOfWork.AttachmentFile.GetByIdAsync(idFile);
 
            if (attachment.Payload != null)
            {
                var templatePath = Path.Combine(_env.ContentRootPath, "Templates/Word", attachment.Payload.FileName);
                if (!System.IO.File.Exists(templatePath))
                {
                    var wordBytes = await ExportWordByNotFile_FreeSpire(appId, idTableNew, "word");
                    var pdfBytes = ConvertWordBytesToPdf_FreeSpire(wordBytes);

                    return File(pdfBytes, "application/pdf", "preview.pdf");
                }
                else
                {
                    var fileBytes = await ExportWordToBytes_FreeSpire(appId, idTableNew);
                    var pdfBytes = ConvertWordBytesToPdf_FreeSpire(fileBytes);

                    return File(pdfBytes, "application/pdf", "preview.pdf");
                }
            }
            else
            {
                var wordBytes = await ExportWordByNotFile_FreeSpire(appId, idTableNew, "word");
                var pdfBytes = ConvertWordBytesToPdf_FreeSpire(wordBytes);

                return File(pdfBytes, "application/pdf", "preview.pdf");
            }
            
        }

        private async Task<byte[]> ExportWordByNotFile_FreeSpire(Guid appId, Guid idTableNew, string type)
        {
            var data = await _unitOfWork.App.GetAppByAddIdAsync(appId, idTableNew);
            var listAppField = await _unitOfWork.AppField.GetByAppIdAsync(appId);
            var app = await _unitOfWork.App.GetByIdAsync(appId);
            var listUser = await _unitOfWork.User.GetAllAsync(0, 0);
            var listUnit = await _unitOfWork.Unit.GetAllAsync(0, 0);
            var listCategoryItem = await _unitOfWork.CategoryItem.GetAllAsync(0, 0);
            var fielOption = await _unitOfWork.FieldOption.GetAllAsync(0, 0);
            var json = JObject.FromObject(data.Payload.Data);

            // ===== Create document =====
            var doc = new Document();
            var section = doc.AddSection();

            // ===== Helper =====
            void AddCenter(string text, float size, bool bold)
            {
                var p = section.AddParagraph();
                p.Format.HorizontalAlignment = HorizontalAlignment.Center;
                var r = p.AppendText(text);
                r.CharacterFormat.FontSize = size;
                r.CharacterFormat.Bold = bold;
            }

            void AddRight(string text)
            {
                var p = section.AddParagraph();
                p.Format.HorizontalAlignment = HorizontalAlignment.Right;
                p.AppendText(text);
            }

            void AddNormal(string text)
            {
                section.AddParagraph().AppendText(text);
            }

            void AddEmpty()
            {
                section.AddParagraph();
            }

            // ===== Header =====
            AddCenter("CỘNG HOÀ XÃ HỘI CHỦ NGHĨA VIỆT NAM", 14, true);
            AddCenter("Độc lập - Tự do - Hạnh phúc", 13, false);
            AddEmpty();
            AddCenter(app.Payload.AppName.ToUpper(), 13, true);
            AddEmpty();

            // ===== Fixed fields =====
            void AddField(string label, string key)
            {
                var value = json[key]?.ToString() ?? "";
                AddNormal($"{label}: {value}");
            }

            AddField("Mã phiếu", "ReferenceCode");
            AddField("Tiêu đề", "Title");

            // ===== Dynamic fields =====
            foreach (var f in listAppField.ListPayload)
            {
                var field = await _unitOfWork.Field.GetByIdAsync(f.FieldId);
                if (field.Payload == null) continue;
                if (field.Payload.Type == FieldTypeDTO.Details) continue;

                string value = "";

                switch (field.Payload.Type)
                {
                    case FieldTypeDTO.ListUnit:
                        {
                            var raw = json[f.Key]?.ToString() ?? "";
                            var names = new List<string>();

                            if (raw.StartsWith("["))
                            {
                                foreach (var v in JArray.Parse(raw))
                                {
                                    if (Guid.TryParse(v.ToString(), out Guid id))
                                    {
                                        var name = listUnit.ListPayload
                                            .FirstOrDefault(x => x.Id == id)?.UnitName;

                                        if (!string.IsNullOrEmpty(name))
                                            names.Add(name);
                                    }
                                }
                            }
                            else
                            {
                                if (Guid.TryParse(raw, out Guid unitId))
                                {
                                    var name = listUnit.ListPayload
                                        .FirstOrDefault(x => x.Id == unitId)?.UnitName;

                                    if (!string.IsNullOrEmpty(name))
                                        names.Add(name);
                                }
                            }

                            value = string.Join(", ", names);
                            break;
                        }

                    case FieldTypeDTO.ListUser:
                        {
                            if (Guid.TryParse(json[f.Key]?.ToString(), out Guid userId))
                            {
                                value = listUser.ListPayload
                                    .FirstOrDefault(x => x.Id == userId)?.FullName ?? "";
                            }
                            break;
                        }

                    case FieldTypeDTO.DateTime:
                        {
                            if (DateTime.TryParse(json[f.Key]?.ToString(), out DateTime dt))
                                value = dt.ToString("dd/MM/yyyy");
                            break;
                        }

                    case FieldTypeDTO.Category:
                        {
                            value = listCategoryItem.ListPayload
                                .FirstOrDefault(x => x.CategoryId == f.CategoryId)?.Name ?? "";
                            break;
                        }
                    case FieldTypeDTO.Lookup:
                        {
                            var raw = json[f.Key]?.ToString();
                            if (string.IsNullOrWhiteSpace(raw))
                                break;

                            var results = new List<string>();

                            if (raw.Trim().StartsWith("["))
                            {
                                JArray arr;
                                try
                                {
                                    arr = JArray.Parse(raw);
                                }
                                catch
                                {
                                    break;
                                }

                                if (arr.Count == 1 && arr[0].Type == JTokenType.Array)
                                    arr = (JArray)arr[0];

                                foreach (var v in arr)
                                {
                                    if (!Guid.TryParse(v?.ToString(), out var lookupId))
                                        continue;

                                    var appLookup = await _unitOfWork.App
                                        .GetAppByAddIdAsync(f.AppIdLookup ?? Guid.Empty, lookupId);

                                    var dataLookup = appLookup?.Payload?.Data;
                                    if (dataLookup == null)
                                        continue;
                                    var jsonLookup = JObject.FromObject(dataLookup);
                                    var refCode = jsonLookup["ReferenceCode"]?.ToString();
                                    var title = jsonLookup["Title"]?.ToString();
                                   
                                    results.Add($"{refCode} - {title}".Trim(' ', '-'));
                                }
                            }
                            else
                            {
                                if (!Guid.TryParse(raw, out Guid lookupId))
                                    break;

                                var appLookup = await _unitOfWork.App
                                    .GetAppByAddIdAsync(f.AppIdLookup ?? Guid.Empty, lookupId);

                                var dataLookup = appLookup?.Payload?.Data;
                                if (dataLookup == null)
                                    break;
                                var jsonLookup = JObject.FromObject(dataLookup);
                                var refCode = jsonLookup["ReferenceCode"]?.ToString();
                                var title = jsonLookup["Title"]?.ToString();

                                results.Add($"{refCode} - {title}".Trim(' ', '-'));
                            }

                            value = string.Join(", ", results);
                            break;
                        }

                    case FieldTypeDTO.Checkbox:
                        {
                            var names = new List<string>();
                            var raw = json[f.Key]?.ToString();

                            if (string.IsNullOrWhiteSpace(raw))
                                break;

                            var options = fielOption.ListPayload
                                .Where(x => x.AppFieldId == f.Id)
                                .ToDictionary(x => x.Value, x => x.Label);
                            var arr = JArray.Parse(raw);
                            if (arr.Count == 1 && arr[0].Type == JTokenType.Array)
                                arr = (JArray)arr[0];

                            foreach (var v in arr)
                                if (options.TryGetValue(v.ToString(), out string label))
                                    names.Add(label);

                            value = string.Join(", ", names);
                            break;
                        }
                    case FieldTypeDTO.Radio:
                        {
                            var raw = json[f.Key]?.ToString();

                            if (string.IsNullOrWhiteSpace(raw))
                                break;

                            var options = fielOption.ListPayload.Where(x => x.AppFieldId == f.Id && x.Value == raw);


                            value = options.FirstOrDefault().Label;
                            break;
                        }
                    case FieldTypeDTO.Dropdown:
                        {
                            var names = new List<string>();
                            var raw = json[f.Key]?.ToString();

                            if (string.IsNullOrWhiteSpace(raw))
                                break;

                            var options = fielOption.ListPayload
                                .Where(x => x.AppFieldId == f.Id)
                                .ToDictionary(x => x.Value, x => x.Label);
                            var arr = JArray.Parse(raw);
                            if (arr.Count == 1 && arr[0].Type == JTokenType.Array)
                                arr = (JArray)arr[0];

                            foreach (var v in arr)
                                if (options.TryGetValue(v.ToString(), out string label))
                                    names.Add(label);

                            value = string.Join(", ", names);
                            break;
                        }
                    case FieldTypeDTO.File:
                        {
                            var token = json[f.Key];


                            if (token == null || token.Type == JTokenType.Null)
                            {
                                value = "";
                                break;
                            }

                            try
                            {
                                JArray arr;

                                if (token.Type == JTokenType.Array)
                                {
                                    arr = (JArray)token;
                                }
                                else if (token.Type == JTokenType.Object)
                                {
                                    arr = new JArray(token);
                                }
                                else
                                {
                                    arr = JArray.Parse(token.ToString());
                                }

                                var fileNames = arr
                                    .Select(x => x?["name"]?.ToString())
                                    .Where(name => !string.IsNullOrWhiteSpace(name));

                                value = string.Join(", ", fileNames);
                            }
                            catch
                            {
                                value = "";
                            }

                            break;
                        }

                    default:
                        {
                            value = json[f.Key]?.ToString() ?? "";
                            break;
                        }
                }

                AddNormal($"{f.Name}: {value}");
            }

            AddEmpty();

            // ===== Details table =====
            var detailsField = listAppField.ListPayload.FirstOrDefault(x => x.Field.Type == FieldTypeDTO.Details);

            if (detailsField != null)
            {
                var detailCols = await _unitOfWork.AppField.GetByAppIdAsync(detailsField.AppIdDetails ?? Guid.Empty);

                var detailData = json[detailsField.Key] as JArray;

                if (detailData != null && detailData.Count > 0)
                {
                    AddNormal(detailsField.Name + ":");

                    int rowCount = detailData.Count + 1;
                    int colCount = detailCols.ListPayload.Count();

                    Table table = section.AddTable(true);
                    table.ResetCells(rowCount, colCount);

                    // Header
                    for (int c = 0; c < colCount; c++)
                    {
                        table[0, c].AddParagraph()
                            .AppendText(detailCols.ListPayload[c].Name ?? "");
                        table[0, c].CellFormat.BackColor = System.Drawing.Color.LightGray;
                    }

                    // Data
                    for (int r = 0; r < detailData.Count; r++)
                    {
                        var rowObj = (JObject)detailData[r];
                        for (int c = 0; c < colCount; c++)
                        {
                            var key = detailCols.ListPayload[c].Key;
                            table[r + 1, c].AddParagraph().AppendText(rowObj[key]?.ToString() ?? "");
                        }
                    }

                    table.TableFormat.Borders.BorderType = BorderStyle.Single;
                }
            }

            AddEmpty();
            AddRight("Ngày ... tháng ... năm ...");
            AddRight("Người lập phiếu");

            using var ms = new MemoryStream();
            doc.SaveToStream(ms, FileFormat.Docx);
            return ms.ToArray();
        }

        //[HttpPost("exportExcel")]
        //public async Task<IActionResult> ExportExcel([FromQuery] Guid appId, [FromQuery] Guid idTableNew)
        //{

        //    var data = await _unitOfWork.App.GetAppByAddIdAsync(appId, idTableNew);
        //    if (data == null) return BadRequest("Không có dữ liệu");

        //    var user = await _unitOfWork.User.GetAllAsync(0, 0);
        //    var unit = await _unitOfWork.Unit.GetAllAsync(0, 0);
        //    var listCategoryItem = await _unitOfWork.CategoryItem.GetAllAsync(0, 0);
        //    var listAppField = await _unitOfWork.AppField.GetByAppIdAsync(appId);
        //    var listApp = await _unitOfWork.App.GetByIdAsync(appId);

        //    var json = JObject.FromObject(data.Payload.Data);
        //    var referenceCode = json["ReferenceCode"]?.ToString() ?? "";
        //    var title = json["Title"]?.ToString() ?? "";
        //    List<Dictionary<string, object>> tableData = new List<Dictionary<string, object>>();

        //    var normalFields = new List<(string Name, string Value)>();

        //    foreach (var item in listAppField.ListPayload)
        //    {
        //        var field = await _unitOfWork.Field.GetByIdAsync(item.FieldId);
        //        if (field.Payload == null) continue;
        //        if (field.Payload.Type == FieldTypeDTO.ListUnit)
        //        {
        //            var token = json[item.Key];
        //            List<string> unitNames = new();
        //            JArray arr = null;
        //            var str = token?.ToString() ?? "";
        //            if (str.StartsWith("[") && str.EndsWith("]"))
        //            {

        //                arr = JArray.Parse(str);
        //                foreach (var v in arr)
        //                {
        //                    if (Guid.TryParse(v.ToString(), out Guid guidValue))
        //                    {
        //                        var nameUnit = unit.ListPayload
        //                            .Where(x => x.Id == guidValue)
        //                            .Select(x => x.UnitName)
        //                            .FirstOrDefault() ?? "";

        //                        if (!string.IsNullOrEmpty(nameUnit))
        //                            unitNames.Add(nameUnit);
        //                    }
        //                }
        //                normalFields.Add((item.Name, string.Join(", ", unitNames)));
        //            }
        //            else
        //            {

        //                if (Guid.TryParse(str, out Guid guid))
        //                {
        //                    var name = unit.ListPayload.FirstOrDefault(x => x.Id == guid)?.UnitName ?? "";
        //                    normalFields.Add((item.Name, name));
        //                }
        //            }

        //        }
        //        else if (field.Payload.Type == FieldTypeDTO.ListUser)
        //        {
        //            var value = json[item.Key]?.ToString() ?? "";

        //            if (Guid.TryParse(value, out Guid guidValue))
        //            {
        //                var nameUser = user.ListPayload.Where(x => x.Id == guidValue).Select(x => x.FullName).FirstOrDefault() ?? "";
        //                normalFields.Add((item.Name, nameUser));
        //            }
        //            else
        //            {
        //                normalFields.Add((item.Name, ""));
        //            }
        //        }
        //        else if (field.Payload.Type == FieldTypeDTO.DateTime)
        //        {
        //            var value = json[item.Key]?.ToString();
        //            string dateText = "";

        //            if (DateTime.TryParse(value, out DateTime dt))
        //            {
        //                dateText = dt.ToString("dd/MM/yyyy");
        //            }

        //            normalFields.Add((item.Name, dateText));
        //        }
        //        else if (field.Payload.Type == FieldTypeDTO.Category)
        //        {
        //            var value = json[item.Key]?.ToString();
        //            var nameCategory = listCategoryItem?.ListPayload?.FirstOrDefault(x => x.CategoryId == item.CategoryId)?.Name;
        //            normalFields.Add((item.Name, nameCategory));
        //        }
        //        else if (field.Payload.Type == FieldTypeDTO.Details)
        //        {
        //            var detailApp = await _unitOfWork.AppField.GetByAppIdAsync(item.AppIdDetails ?? Guid.Empty);
        //            var detailData = json[item.Key] as JArray;
        //            if (detailData == null || detailData.Count == 0) continue;

        //            foreach (var row in detailData)
        //            {
        //                var dictRow = new Dictionary<string, object>();
        //                foreach (var col in detailApp.ListPayload)
        //                {
        //                    var colField = await _unitOfWork.Field.GetByIdAsync(col.FieldId);
        //                    if (colField.Payload.Type == FieldTypeDTO.Category)
        //                    {
        //                        var nameCategory = detailApp.ListPayload?.FirstOrDefault(x => x.CategoryId == col.CategoryId)?.Name;
        //                        dictRow[col.Name] = nameCategory ?? "";
        //                    }
        //                    else
        //                    {
        //                        dictRow[col.Name] = row[col.Key]?.ToString() ?? "";
        //                    }

        //                }
        //                tableData.Add(dictRow);
        //            }
        //        }
        //        else
        //        {
        //            var value = json[item.Key]?.ToString() ?? "";
        //            normalFields.Add((item.Name, value));
        //        }
        //    }
        //    var map = new Dictionary<string, string>()
        //    {
        //            { "{ReferenceCode}", referenceCode },
        //            { "{Title}", title },
        //            { "{AppName}", listApp.Payload.AppName.ToUpper() ?? "" }
        //    };

        //    var templatePath = Path.Combine(Directory.GetCurrentDirectory(), TEMPLATE_PATH_EXCEL);
        //    byte[] fileBytes;

        //    using (var package = new ExcelPackage(new FileInfo(templatePath)))
        //    {
        //        var ws = package.Workbook.Worksheets.FirstOrDefault() ?? package.Workbook.Worksheets.Add("Sheet1");
        //        foreach (var cell in ws.Cells)
        //        {
        //            if (cell.Value == null) continue;
        //            string text = cell.Value.ToString();
        //            foreach (var kv in map)
        //            {
        //                if (!string.IsNullOrEmpty(kv.Key) && kv.Value != null && text.Contains(kv.Key))
        //                {
        //                    text = text.Replace(kv.Key, kv.Value);
        //                }
        //            }
        //            cell.Value = text;
        //        }
        //        int startRow = 8;
        //        foreach (var f in normalFields)
        //        {
        //            ws.Cells[startRow, 1].Value = $"{f.Name}: {f.Value}";
        //            ws.Cells[startRow, 1].Style.Font.Size = 13;
        //            ws.Cells[startRow, 1].Style.Font.Name = "Times New Roman";
        //            ws.Cells[startRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
        //            startRow++;

        //        }


        //        if (tableData.Count > 0)
        //        {
        //            int colIndex = 1;
        //            foreach (var colName in tableData[0].Keys)
        //            {
        //                ws.Cells[startRow, colIndex].Value = colName;
        //                ws.Cells[startRow, colIndex].Style.Font.Bold = true;
        //                ws.Cells[startRow, colIndex].Style.Font.Size = 13;
        //                ws.Cells[startRow, colIndex].Style.Font.Name = "Times New Roman";
        //                ws.Cells[startRow, colIndex].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //                ws.Cells[startRow, colIndex].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                colIndex++;
        //            }

        //            for (int i = 0; i < tableData.Count; i++)
        //            {
        //                var row = tableData[i];
        //                colIndex = 1;
        //                foreach (var value in row.Values)
        //                {
        //                    ws.Cells[startRow + 1 + i, colIndex].Value = value;
        //                    ws.Cells[startRow + 1 + i, colIndex].Style.Font.Size = 13;
        //                    ws.Cells[startRow + 1 + i, colIndex].Style.Font.Name = "Times New Roman";
        //                    ws.Cells[startRow + 1 + i, colIndex].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //                    colIndex++;
        //                }
        //            }
        //        }

        //        fileBytes = package.GetAsByteArray();
        //    }

        //    return File(
        //        fileBytes,
        //        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //        $"Phieu_{referenceCode}.xlsx"
        //    );
        //}


        //private byte[] InsertImagesToPlaceholder(byte[] fileBytes, List<SignatureInfoModel> base64Images)
        //{
        //    using var ms = new MemoryStream();
        //    ms.Write(fileBytes, 0, fileBytes.Length);

        //    using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(ms, true))
        //    {
        //        var mainPart = wordDoc.MainDocumentPart;
        //        var runPlaceholder = wordDoc.MainDocumentPart.Document
        //            .Descendants<DocumentFormat.OpenXml.Wordprocessing.Run>()
        //            .FirstOrDefault(run =>
        //            {
        //                string fullText = string.Concat(
        //                    run.Elements<DocumentFormat.OpenXml.Wordprocessing.Text>()
        //                       .Select(t => t.Text)
        //                );

        //                return fullText.Contains("Kiso}");
        //            });

        //        if (runPlaceholder == null)
        //        {
        //            return ms.ToArray();
        //        }

        //        var parentParagraph = runPlaceholder
        //            .Ancestors<DocumentFormat.OpenXml.Wordprocessing.Paragraph>()
        //            .First();

        //        foreach (var txt in runPlaceholder
        //                     .Elements<DocumentFormat.OpenXml.Wordprocessing.Text>())
        //        {
        //            txt.Text = "";
        //        }
        //        foreach (var base64 in base64Images)
        //        {
        //            byte[] imgBytes = Convert.FromBase64String(base64.Base64Image);

        //            var imagePart = mainPart.AddImagePart(ImagePartType.Png);
        //            using (var imgStream = new MemoryStream(imgBytes))
        //                imagePart.FeedData(imgStream);

        //            string rId = mainPart.GetIdOfPart(imagePart);

        //            var drawing = CreateDrawingElement(rId, 120, 40);


        //            var imageRun = new DocumentFormat.OpenXml.Wordprocessing.Run(drawing);

        //            var imageParagraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
        //                new DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties(
        //                    new DocumentFormat.OpenXml.Wordprocessing.Justification()
        //                    {
        //                        Val = DocumentFormat.OpenXml.Wordprocessing.JustificationValues.Center
        //                    }
        //                ),
        //                imageRun
        //            );

        //            parentParagraph.InsertAfterSelf(imageParagraph);

        //            var textParagraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
        //                new DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties(
        //                    new DocumentFormat.OpenXml.Wordprocessing.Justification()
        //                    {
        //                        Val = DocumentFormat.OpenXml.Wordprocessing.JustificationValues.Center
        //                    }
        //                ),
        //                new DocumentFormat.OpenXml.Wordprocessing.Run(
        //                    new DocumentFormat.OpenXml.Wordprocessing.Text(base64.FullName)
        //                )
        //            );

        //            imageParagraph.InsertAfterSelf(textParagraph);
        //        }

        //        wordDoc.MainDocumentPart.Document.Save();
        //    }

        //    return ms.ToArray();
        //}

        //private DocumentFormat.OpenXml.Wordprocessing.Drawing CreateDrawingElement(string relationshipId, int width, int height)
        //{
        //    long cx = width * 9525;  // convert to EMU
        //    long cy = height * 9525; //

        //    return new DocumentFormat.OpenXml.Wordprocessing.Drawing(
        //        new DocumentFormat.OpenXml.Drawing.Wordprocessing.Inline(
        //            new DocumentFormat.OpenXml.Drawing.Wordprocessing.Extent() { Cx = cx, Cy = cy },
        //            new DocumentFormat.OpenXml.Drawing.Wordprocessing.DocProperties()
        //            {
        //                Id = (UInt32Value)1U,
        //                Name = "KisoSignature"
        //            },
        //            new DocumentFormat.OpenXml.Drawing.Graphic(
        //                new DocumentFormat.OpenXml.Drawing.GraphicData(
        //                    new DocumentFormat.OpenXml.Drawing.Pictures.Picture(
        //                        new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualPictureProperties(
        //                            new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualDrawingProperties()
        //                            {
        //                                Id = 0U,
        //                                Name = "Signature.png"
        //                            },
        //                            new DocumentFormat.OpenXml.Drawing.Pictures.NonVisualPictureDrawingProperties()
        //                        ),
        //                        new DocumentFormat.OpenXml.Drawing.Pictures.BlipFill(
        //                            new DocumentFormat.OpenXml.Drawing.Blip()
        //                            {
        //                                Embed = relationshipId
        //                            },
        //                            new DocumentFormat.OpenXml.Drawing.Stretch(
        //                                new DocumentFormat.OpenXml.Drawing.FillRectangle()
        //                            )
        //                        ),
        //                        new DocumentFormat.OpenXml.Drawing.Pictures.ShapeProperties(
        //                            new DocumentFormat.OpenXml.Drawing.Transform2D(
        //                                new DocumentFormat.OpenXml.Drawing.Offset() { X = 0, Y = 0 },
        //                                new DocumentFormat.OpenXml.Drawing.Extents() { Cx = cx, Cy = cy }
        //                            ),
        //                            new DocumentFormat.OpenXml.Drawing.PresetGeometry(
        //                                new DocumentFormat.OpenXml.Drawing.AdjustValueList()
        //                            )
        //                            { Preset = DocumentFormat.OpenXml.Drawing.ShapeTypeValues.Rectangle }
        //                        )
        //                    )
        //                )
        //                { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }
        //            )
        //        )
        //        { DistanceFromLeft = 0U, DistanceFromRight = 0U, DistanceFromTop = 0U, DistanceFromBottom = 0U }
        //    );
        //}

        private byte[] ConvertWordBytesToPdf_FreeSpire(byte[] wordBytes)
        {
            using var wordStream = new MemoryStream(wordBytes);

            var doc = new Spire.Doc.Document();
            doc.LoadFromStream(wordStream, Spire.Doc.FileFormat.Docx);

            using var pdfStream = new MemoryStream();
            doc.SaveToStream(pdfStream, Spire.Doc.FileFormat.PDF);

            return pdfStream.ToArray();
        }


        #endregion
    }
}
