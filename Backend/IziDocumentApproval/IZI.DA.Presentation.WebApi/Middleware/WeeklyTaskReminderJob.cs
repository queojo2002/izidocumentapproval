using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Task;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.Services;
using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using System.Data;
using System.Threading.Channels;
using Task = System.Threading.Tasks.Task;


namespace IZI.DA.Presentation.WebApi.Middleware
{
    public class WeeklyTaskReminderJob : BackgroundService
    {
        private readonly ILogger<ScheduledEmailService> _logger;
        private readonly Channel<EmailMessage> _channel;
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private DateTime targetDate;
        private DateTime _lastRunDate = DateTime.MinValue;

        public WeeklyTaskReminderJob(IConfiguration configuration, Channel<EmailMessage> channel, IUnitOfWork unitOfWork, IEmailService emailService, ILogger<ScheduledEmailService> logger)
        {
            _emailService = emailService;
            _channel = channel;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {


            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.Now;


                    if (now.DayOfWeek == DayOfWeek.Monday && now.Hour >= 5 && now.Hour < 10 && _lastRunDate.Date != now.Date)
                    {

                        await SendWeeklyTaskEmail();

                        // flag đánh dấu đã chạy trong 1 ngày 
                        _lastRunDate = now.Date;


                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi khi chạy WeeklyTaskReminderJob");
                }
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            }
        }

        private async Task SendWeeklyTaskEmail()
        {
            try
            {
                using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
                connection.Open();
                var sql = "SELECT DISTINCT UserId FROM TaskDepartmentMappings";
                var listUser = (await connection.QueryAsync<Guid>(sql)).ToList();

                var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
                var endOfWeek = startOfWeek.AddDays(6);

                foreach (var user in listUser)
                {
                    var userInfo = await connection.QueryFirstOrDefaultAsync<UserDTO>(
                        "SELECT * FROM [dbo].[User] WHERE Id = @Id",
                        new { Id = user }
                    );

                    var weeklyTasks = (await connection.QueryAsync<TaskManagementDTO>(@"
                        SELECT A.*
                        FROM TaskManagements A
                        JOIN TaskDepartmentMappings B ON A.Id = B.TaskManagementId
                        WHERE B.UserId = @UserId
                          AND A.ToDate >= @StartOfWeek
                          AND A.FromDate <= @EndOfWeek
                          AND A.Status <> 'Completed'
                    ", new { UserId = user, StartOfWeek = startOfWeek, EndOfWeek = endOfWeek }))
                .ToList();


                    var lastWeekTasks = (await connection.QueryAsync<TaskManagementDTO>(@"
                        SELECT A.*
                        FROM TaskManagements A
                        JOIN TaskDepartmentMappings B ON A.Id = B.TaskManagementId
                        WHERE B.UserId = @UserId
                          AND A.ToDate < GETDATE()
                          AND A.Status <> 'Completed'
                    ", new { UserId = user }))
                    .ToList();

                    if (!weeklyTasks.Any() && !lastWeekTasks.Any())
                        continue;

                    var excelFile = GenerateExcel(weeklyTasks, lastWeekTasks);

                    // Gửi email
                    var email = new EmailMessage
                    {
                        To = userInfo.Email,
                        Subject = "Danh sách công việc tuần này",
                        Body = $"Chào {userInfo.FullName}, đây là danh sách công việc của bạn trong tuần này",
                        Attachments = new List<EmailAttachment>
                            {
                                new EmailAttachment
                                {
                                    FileName = "CongViec.xlsx",
                                    FileBytes = excelFile,
                                    ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                                }
                            }
                    };

                    await _channel.Writer.WriteAsync(email);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong WeeklyTaskReminderJob");
            }
        }
        private byte[] GenerateExcel(List<TaskManagementDTO> weekly, List<TaskManagementDTO> lastWeek)
        {
            using var package = new ExcelPackage();


            var ws1 = package.Workbook.Worksheets.Add("TrongTuan");

            ws1.Cells["A1:D1"].Merge = true;                // Gộp 4 cột
            ws1.Cells["A1"].Value = "CÔNG VIỆC TRONG TUẦN"; // Nội dung
            ws1.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            ws1.Cells["A1"].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            ws1.Cells["A1"].Style.Font.Size = 16;           // Chữ to
            ws1.Cells["A1"].Style.Font.Bold = true;         // Đậm
            ws1.Row(1).Height = 25;

            // header bản 
            ws1.Cells[3, 1].Value = "Tên công việc";
            ws1.Cells[3, 2].Value = "Bắt đầu";
            ws1.Cells[3, 3].Value = "Kết thúc";
            ws1.Cells[3, 4].Value = "Trạng thái";
            ws1.Row(3).Style.Font.Bold = true;
            ws1.Row(3).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

            int row = 4;
            foreach (var t in weekly)
            {
                ws1.Cells[row, 1].Value = t.Name;
                ws1.Cells[row, 2].Value = t.FromDate?.ToString("dd/MM/yyyy");
                ws1.Cells[row, 3].Value = t.ToDate?.ToString("dd/MM/yyyy");
                ws1.Cells[row, 4].Value = t.Status;
                row++;
            }
            ws1.Cells[1, 1, row, 4].AutoFitColumns();


            // ✅ Sheet 2: Công việc tồn đọng
            var ws2 = package.Workbook.Worksheets.Add("TonDong");
            ws2.Cells["A1:C1"].Merge = true;
            ws2.Cells["A1"].Value = "CÔNG VIỆC TỒN ĐỌNG";
            ws2.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            ws1.Cells["A1"].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            ws2.Cells["A1"].Style.Font.Size = 16;
            ws2.Cells["A1"].Style.Font.Bold = true;

            //Header bản 
            ws2.Cells[3, 1].Value = "Tên công việc";
            ws2.Cells[3, 2].Value = "Ngày bắt đầu";
            ws2.Cells[3, 3].Value = "Ngày kết thúc";
            ws2.Cells[3, 4].Value = "Trạng thái";
            ws2.Row(3).Style.Font.Bold = true;
            ws2.Row(3).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

            row = 4;
            foreach (var t in lastWeek)
            {
                ws2.Cells[row, 1].Value = t.Name;
                ws2.Cells[row, 2].Value = t.FromDate?.ToString("dd/MM/yyyy");
                ws2.Cells[row, 3].Value = t.ToDate?.ToString("dd/MM/yyyy");
                ws2.Cells[row, 4].Value = t.Status;
                row++;
            }
            ws2.Cells[1, 1, row, 3].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
