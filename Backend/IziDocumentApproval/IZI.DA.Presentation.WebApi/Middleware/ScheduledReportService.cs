using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet;
using IZI.DA.Application.Dto.DTOs.BusinessActivityResults;
using IZI.DA.Application.Dto.DTOs.CashFlow;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.Services;
using IZI.DA.Domain.Kernel.Utils;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Data;


namespace IZI.DA.Presentation.WebApi.Middleware
{
    public class ScheduledReportService : BackgroundService
    {
        //private readonly IEmailQueue _queue;
        private readonly ILogger<ScheduledReportService> _logger;
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private DateTime targetDate;
        private readonly string TEMPLATE_PATH_ALL;
        public ScheduledReportService(IConfiguration configuration, IUnitOfWork unitOfWork, IEmailService emailService, ILogger<ScheduledReportService> logger, IWebHostEnvironment env)
        {
            _emailService = emailService;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            TEMPLATE_PATH_ALL = Path.Combine(env.ContentRootPath, "Templates", "ReportAll.xlsx");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var lastDayOfMonth = DateTime.DaysInMonth(now.Year, now.Month);
                try
                {

                    var idUserCurrent = Guid.Parse("A47469CC-DE34-40BC-A6D4-8E301EB43709");
                    var nameUserCurrent = "Administrator";

                    if (now.Day == lastDayOfMonth)
                    {
                        var curStart = new DateTime(now.Year, now.Month, 1);
                        var curEnd = new DateTime(now.Year, now.Month, lastDayOfMonth);
                        var fileName = $"BaoCao_thang{now.Month}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                        GenerateReportAsync(curStart, curEnd, stoppingToken, idUserCurrent, nameUserCurrent, fileName);

                        #region ===[ CDPS ]=============================================================
                        var filterCDPS = new
                        {
                            Id = Guid.Empty,
                            Type = "month",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = (string?)null,
                            StartMonth = now.Month,
                            EndMonth = now.Month,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            Name = $"Báo cáo tháng {now.Month}/{now.Year}",
                            CompanyId = Guid.Empty
                        };

                        AccrualBalanceSheetDTO sheetDTO = new AccrualBalanceSheetDTO
                        {
                            Name = "CDPS_Thang_" + now.Month + "_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            Filter = JsonConvert.SerializeObject(filterCDPS),
                            FileName = fileName
                        };
                        await _unitOfWork.AccrualBalanceSheet.InsertAsync(sheetDTO, idUserCurrent, nameUserCurrent);

                        #endregion
                        #region ===[ CDKT ]=============================================================

                        var filterKDKT = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo tháng {now.Month}/{now.Year}",
                            Type = "month",
                            Year = now.Year,
                            SixMonths = "",
                            SelectedQuarter = "",
                            StartMonth = now.Month,
                            EndMonth = now.Month,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            AccountingBalanceSheetTemplateId = "52E70CFE-409E-4D40-B935-C9440CADD461",
                            CompanyId = Guid.Empty

                        };
                        AccountingBalanceSheetDTO kdktDTO = new AccountingBalanceSheetDTO
                        {
                            Id = Guid.Empty,
                            Name = "KDKT_Thang_" + now.Month + "_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            AccountingBalanceSheetTemplateId = Guid.Parse("52E70CFE-409E-4D40-B935-C9440CADD461"),
                            Filter = JsonConvert.SerializeObject(filterKDKT),
                            FileName = fileName,
                        };
                        await _unitOfWork.AccountingBalanceSheet.InsertAsync(kdktDTO, idUserCurrent, nameUserCurrent);
                        #endregion
                        #region ===[ LCTT ]=============================================================

                        var filterLCTT = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo tháng {now.Month}/{now.Year}",
                            Type = "month",
                            Year = now.Year,
                            SixMonths = "",
                            SelectedQuarter = "",
                            StartMonth = now.Month,
                            EndMonth = now.Month,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            cashFlowTemplateId = "CD03CD62-82F6-43C3-A596-475122864C07",
                            CompanyId = Guid.Empty

                        };
                        CashFlowDTO lcttDTO = new CashFlowDTO
                        {
                            Id = Guid.Empty,
                            Name = "LCTT_Thang_" + now.Month + "_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            CashFlowTemplateId = Guid.Parse("CD03CD62-82F6-43C3-A596-475122864C07"),
                            Filter = JsonConvert.SerializeObject(filterLCTT),
                            FileName = fileName,
                        };
                        await _unitOfWork.CashFlow.InsertAsync(lcttDTO, idUserCurrent, nameUserCurrent);
                        #endregion
                        #region ===[ KQKD ]=============================================================

                        var filterKQKD = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo tháng {now.Month}/{now.Year}",
                            Type = "month",
                            Year = now.Year,
                            SixMonths = "",
                            SelectedQuarter = "",
                            StartMonth = now.Month,
                            EndMonth = now.Month,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            BusinessActivityResultTemplateId = "2D916619-2AB7-431A-AA3E-733D61DE1510",
                            CompanyId = Guid.Empty
                        };
                        BusinessActivityResultDTO kqkdDTO = new BusinessActivityResultDTO
                        {
                            Id = Guid.Empty,
                            Name = "KQKD_Thang_" + now.Month + "_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            BusinessActivityResultTemplateId = Guid.Parse("2D916619-2AB7-431A-AA3E-733D61DE1510"),
                            Filter = JsonConvert.SerializeObject(filterKQKD),
                            FileName = fileName,
                        };
                        await _unitOfWork.BusinessActivityResult.InsertAsync(kqkdDTO, idUserCurrent, nameUserCurrent);
                        #endregion

                    }
                    // Báo cáo quý 
                    if (now.Month % 3 == 0 && now.Day == lastDayOfMonth)
                    {
                        int quarter = (now.Month - 1) / 3 + 1; // Quý hiện tại
                        int startMonthQ = (quarter - 1) * 3 + 1;
                        int endMonthQ = quarter * 3;

                        var quarterStart = new DateTime(now.Year, startMonthQ, 1);
                        var quarterEnd = new DateTime(now.Year, endMonthQ, DateTime.DaysInMonth(now.Year, endMonthQ));
                        var fileName = $"BaoCao_quy{quarter}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                        GenerateReportAsync(quarterStart, quarterEnd, stoppingToken, idUserCurrent, nameUserCurrent, fileName);

                        #region ===[ CDPS ]=============================================================
                        var filterCDPS = new
                        {
                            Id = Guid.Empty,
                            Type = "quarter",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = $"q{quarter}",
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = quarterStart,
                            EndDate = quarterEnd,
                            Name = $"Báo cáo quý {quarter}",
                            CompanyId = Guid.Empty
                        };

                        AccrualBalanceSheetDTO sheetDTO = new AccrualBalanceSheetDTO
                        {
                            Name = "CDPS_Quy_" + quarter + "_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            Filter = JsonConvert.SerializeObject(filterCDPS),
                            FileName = fileName
                        };
                        await _unitOfWork.AccrualBalanceSheet.InsertAsync(sheetDTO, idUserCurrent, nameUserCurrent);

                        #endregion
                        #region ===[ CDKT ]=============================================================

                        var filterKDKT = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo quý {quarter} năm {now.Year}",
                            Type = "quarter",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = $"q{quarter}",
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = quarterStart,
                            EndDate = quarterEnd,
                            AccountingBalanceSheetTemplateId = "52E70CFE-409E-4D40-B935-C9440CADD461",
                            CompanyId = Guid.Empty

                        };
                        AccountingBalanceSheetDTO kdktDTO = new AccountingBalanceSheetDTO
                        {
                            Id = Guid.Empty,
                            Name = "KDKT_Quy_" + quarter + "_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            AccountingBalanceSheetTemplateId = Guid.Parse("52E70CFE-409E-4D40-B935-C9440CADD461"),
                            Filter = JsonConvert.SerializeObject(filterKDKT),
                            FileName = fileName,
                        };
                        await _unitOfWork.AccountingBalanceSheet.InsertAsync(kdktDTO, idUserCurrent, nameUserCurrent);
                        #endregion
                        #region ===[ LCTT ]=============================================================

                        var filterLCTT = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo quý {quarter} năm {now.Year}",
                            Type = "quarter",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = $"q{quarter}",
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            cashFlowTemplateId = "CD03CD62-82F6-43C3-A596-475122864C07",
                            CompanyId = Guid.Empty

                        };
                        CashFlowDTO lcttDTO = new CashFlowDTO
                        {
                            Id = Guid.Empty,
                            Name = "LCTT_Quy_" + quarter + "_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            CashFlowTemplateId = Guid.Parse("CD03CD62-82F6-43C3-A596-475122864C07"),
                            Filter = JsonConvert.SerializeObject(filterLCTT),
                            FileName = fileName,
                        };
                        await _unitOfWork.CashFlow.InsertAsync(lcttDTO, idUserCurrent, nameUserCurrent);
                        #endregion
                        #region ===[ KQKD ]=============================================================

                        var filterKQKD = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo quý {quarter} năm {now.Year}",
                            Type = "quarter",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = $"q{quarter}",
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            BusinessActivityResultTemplateId = "2D916619-2AB7-431A-AA3E-733D61DE1510",
                            CompanyId = Guid.Empty
                        };
                        BusinessActivityResultDTO kqkdDTO = new BusinessActivityResultDTO
                        {
                            Id = Guid.Empty,
                            Name = "KQKD_Quy_" + quarter + "_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            BusinessActivityResultTemplateId = Guid.Parse("2D916619-2AB7-431A-AA3E-733D61DE1510"),
                            Filter = JsonConvert.SerializeObject(filterKQKD),
                            FileName = fileName,
                        };
                        await _unitOfWork.BusinessActivityResult.InsertAsync(kqkdDTO, idUserCurrent, nameUserCurrent);
                        #endregion



                    }

                    // Báo cáo nửa năm
                    if (now.Month == 6 && now.Day == lastDayOfMonth || now.Month == 12 && now.Day == lastDayOfMonth)
                    {

                        DateTime halfStart, halfEnd;
                        bool check = true;
                        string Name = "";
                        var fileName = $"";

                        if (now.Month <= 6)
                        {
                            halfStart = new DateTime(now.Year, 1, 1);
                            halfEnd = new DateTime(now.Year, 6, DateTime.DaysInMonth(now.Year, 6));
                            check = true;
                            Name = "_6_thang_dau_nam_" + now.Year;
                            fileName = $"BaoCao_6_thang_dau_nam_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                        }
                        else
                        {
                            halfStart = new DateTime(now.Year, 7, 1);
                            halfEnd = new DateTime(now.Year, 12, DateTime.DaysInMonth(now.Year, 12));
                            check = false;
                            Name = "_6_thang_cuoi_nam_" + now.Year;
                            fileName = $"BaoCao_6_thang_cuoi_nam_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                        }



                        GenerateReportAsync(halfStart, halfEnd, stoppingToken, idUserCurrent, nameUserCurrent, fileName);

                        #region ===[ CDPS ]=============================================================
                        var filterCDPS = new
                        {
                            Id = Guid.Empty,
                            Type = "sixMonths",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = (string?)null,
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            Name = $"Báo cáo nữa năm {now.Year}",
                            CompanyId = Guid.Empty
                        };

                        AccrualBalanceSheetDTO sheetDTO = new AccrualBalanceSheetDTO
                        {
                            Name = "CDPS" + Name,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            Filter = JsonConvert.SerializeObject(filterCDPS),
                            FileName = fileName
                        };
                        await _unitOfWork.AccrualBalanceSheet.InsertAsync(sheetDTO, idUserCurrent, nameUserCurrent);

                        #endregion
                        #region ===[ CDKT ]=============================================================

                        var filterKDKT = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo nữa năm {now.Year}",
                            Type = "sixMonths",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = (string?)null,
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            AccountingBalanceSheetTemplateId = "52E70CFE-409E-4D40-B935-C9440CADD461",
                            CompanyId = Guid.Empty

                        };
                        AccountingBalanceSheetDTO kdktDTO = new AccountingBalanceSheetDTO
                        {
                            Id = Guid.Empty,
                            Name = "KDKT" + Name,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            AccountingBalanceSheetTemplateId = Guid.Parse("52E70CFE-409E-4D40-B935-C9440CADD461"),
                            Filter = JsonConvert.SerializeObject(filterKDKT),
                            FileName = fileName,
                        };
                        await _unitOfWork.AccountingBalanceSheet.InsertAsync(kdktDTO, idUserCurrent, nameUserCurrent);
                        #endregion
                        #region ===[ LCTT ]=============================================================

                        var filterLCTT = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo nữa năm {now.Year}",
                            Type = "sixMonths",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = (string?)null,
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            cashFlowTemplateId = "CD03CD62-82F6-43C3-A596-475122864C07",
                            CompanyId = Guid.Empty

                        };
                        CashFlowDTO lcttDTO = new CashFlowDTO
                        {
                            Id = Guid.Empty,
                            Name = "LCTT" + Name,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            CashFlowTemplateId = Guid.Parse("CD03CD62-82F6-43C3-A596-475122864C07"),
                            Filter = JsonConvert.SerializeObject(filterLCTT),
                            FileName = fileName,
                        };
                        await _unitOfWork.CashFlow.InsertAsync(lcttDTO, idUserCurrent, nameUserCurrent);
                        #endregion
                        #region ===[ KQKD ]=============================================================

                        var filterKQKD = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo nữa năm {now.Year}",
                            Type = "sixMonths",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = (string?)null,
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            BusinessActivityResultTemplateId = "2D916619-2AB7-431A-AA3E-733D61DE1510",
                            CompanyId = Guid.Empty
                        };
                        BusinessActivityResultDTO kqkdDTO = new BusinessActivityResultDTO
                        {
                            Id = Guid.Empty,
                            Name = "KQKD" + Name,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            BusinessActivityResultTemplateId = Guid.Parse("2D916619-2AB7-431A-AA3E-733D61DE1510"),
                            Filter = JsonConvert.SerializeObject(filterKQKD),
                            FileName = fileName,
                        };
                        await _unitOfWork.BusinessActivityResult.InsertAsync(kqkdDTO, idUserCurrent, nameUserCurrent);
                        #endregion


                    }

                    // Báo cáo năm (12)
                    if (now.Month == 12 && now.Day == lastDayOfMonth)
                    {
                        var yearStart = new DateTime(now.Year, 1, 1);
                        var yearEnd = new DateTime(now.Year, 12, 31);
                        var fileName = $"BaoCao_nam{now.Year}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                        GenerateReportAsync(yearStart, yearEnd, stoppingToken, idUserCurrent, nameUserCurrent, fileName);

                        #region ===[ CDPS ]=============================================================
                        var filterCDPS = new
                        {
                            Id = Guid.Empty,
                            Type = "year",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = (string?)null,
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            Name = $"Báo cáo năm {now.Year}",
                            CompanyId = Guid.Empty
                        };

                        AccrualBalanceSheetDTO sheetDTO = new AccrualBalanceSheetDTO
                        {
                            Name = "CDPS_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            Filter = JsonConvert.SerializeObject(filterCDPS),
                            FileName = fileName
                        };
                        await _unitOfWork.AccrualBalanceSheet.InsertAsync(sheetDTO, idUserCurrent, nameUserCurrent);

                        #endregion
                        #region ===[ CDKT ]=============================================================

                        var filterKDKT = new
                        {
                            Id = Guid.Empty,
                            Type = "year",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = (string?)null,
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            Name = $"Báo cáo năm {now.Year}",
                            AccountingBalanceSheetTemplateId = "52E70CFE-409E-4D40-B935-C9440CADD461",
                            CompanyId = Guid.Empty

                        };
                        AccountingBalanceSheetDTO kdktDTO = new AccountingBalanceSheetDTO
                        {
                            Id = Guid.Empty,
                            Name = "KDKT_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            AccountingBalanceSheetTemplateId = Guid.Parse("52E70CFE-409E-4D40-B935-C9440CADD461"),
                            Filter = JsonConvert.SerializeObject(filterKDKT),
                            FileName = fileName,
                        };
                        await _unitOfWork.AccountingBalanceSheet.InsertAsync(kdktDTO, idUserCurrent, nameUserCurrent);
                        #endregion
                        #region ===[ LCTT ]=============================================================

                        var filterLCTT = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo năm {now.Year}",
                            Type = "year",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = (string?)null,
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            cashFlowTemplateId = "CD03CD62-82F6-43C3-A596-475122864C07",
                            CompanyId = Guid.Empty

                        };
                        CashFlowDTO lcttDTO = new CashFlowDTO
                        {
                            Id = Guid.Empty,
                            Name = "LCTT_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            CashFlowTemplateId = Guid.Parse("CD03CD62-82F6-43C3-A596-475122864C07"),
                            Filter = JsonConvert.SerializeObject(filterLCTT),
                            FileName = fileName,
                        };
                        await _unitOfWork.CashFlow.InsertAsync(lcttDTO, idUserCurrent, nameUserCurrent);
                        #endregion
                        #region ===[ KQKD ]=============================================================

                        var filterKQKD = new
                        {
                            Id = Guid.Empty,
                            Name = $"Báo cáo năm {now.Year}",
                            Type = "year",
                            Year = now.Year,
                            SixMonths = (string?)null,
                            SelectedQuarter = (string?)null,
                            StartMonth = (DateTime?)null,
                            EndMonth = (DateTime?)null,
                            StartDate = (DateTime?)null,
                            EndDate = (DateTime?)null,
                            BusinessActivityResultTemplateId = "2D916619-2AB7-431A-AA3E-733D61DE1510",
                            CompanyId = Guid.Empty
                        };
                        BusinessActivityResultDTO kqkdDTO = new BusinessActivityResultDTO
                        {
                            Id = Guid.Empty,
                            Name = "KQKD_Nam_" + now.Year,
                            Year = now.Year,
                            CompanyId = Guid.Empty,
                            Status = "Auto",
                            BusinessActivityResultTemplateId = Guid.Parse("2D916619-2AB7-431A-AA3E-733D61DE1510"),
                            Filter = JsonConvert.SerializeObject(filterKQKD),
                            FileName = fileName,
                        };
                        await _unitOfWork.BusinessActivityResult.InsertAsync(kqkdDTO, idUserCurrent, nameUserCurrent);
                        #endregion

                    }


                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi khi lấy danh sách email cần thông báo.");
                }

                // Delay 1 ngày (24h)
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }

        }
        private async Task GenerateReportAsync(DateTime curStart, DateTime curEnd, CancellationToken stoppingToken, Guid idUserCurrent, string nameUserCurrent, string fileName)
        {

            var now = DateTime.Now;
            List<string> accountNos = null;
            var getAccrualBalanceSheetExportData = await _unitOfWork.AccrualBalanceSheet.GetAccrualBalanceSheetExportData(accountNos, curStart, curEnd, idUserCurrent, null);
            var getAccountingBalanceSheetData = await _unitOfWork.AccountingBalanceSheet.GetAccountingBalanceSheetData(curStart, curEnd, idUserCurrent, null);
            var getCashFlowData = await _unitOfWork.CashFlow.GetCashFlowData(curStart, curEnd, idUserCurrent, null);
            var getBusinessActivityResultData = await _unitOfWork.BusinessActivityResult.GetBusinessActivityResultData(curStart, curEnd, idUserCurrent, null);

            var sheets = new Dictionary<string, Dictionary<string, dynamic>>
                        {
                            { "CDPS", getAccrualBalanceSheetExportData },
                            { "CDKT", getAccountingBalanceSheetData },
                            { "LCTT", getCashFlowData },
                            { "KQKD", getBusinessActivityResultData }
                        };

            var fileBytes = ExcelUtil.ExportToExcelBytesWithMultipleSheets(TEMPLATE_PATH_ALL, sheets);

            Guid id = Guid.NewGuid();

            var finalBytes = await _unitOfWork.Explanation.ExportExplanations(id, fileBytes, idUserCurrent);

            var reportsFolder = @"C:\Reports";
            Directory.CreateDirectory(reportsFolder);

            var filePath = Path.Combine(reportsFolder, fileName);

            await File.WriteAllBytesAsync(filePath, finalBytes, stoppingToken);
        }

        private Task GenerateQuarterlyReportAsync()
        {
            int quarter = (DateTime.Now.Month - 1) / 3 + 1;
            _logger.LogInformation("📅 Xuất báo cáo Quý {0} năm {1}", quarter, DateTime.Now.Year);
            return Task.CompletedTask;
        }

        private Task GenerateSemiAnnualReportAsync()
        {
            string half = DateTime.Now.Month == 6 ? "6 tháng đầu năm" : "6 tháng cuối năm";
            _logger.LogInformation("📅 Xuất báo cáo {0} năm {1}", half, DateTime.Now.Year);
            return Task.CompletedTask;
        }

        private Task GenerateAnnualReportAsync()
        {
            _logger.LogInformation("📅 Xuất báo cáo Năm {0}", DateTime.Now.Year);
            return Task.CompletedTask;
        }
    }

}
