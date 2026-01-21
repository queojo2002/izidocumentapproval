using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace IZI.DA.Presentation.WebApi.Middleware
{
    public class ScheduledEmailService : BackgroundService
    {
        //private readonly IEmailQueue _queue;
        private readonly ILogger<ScheduledEmailService> _logger;
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private DateTime targetDate;

        public ScheduledEmailService(IConfiguration configuration, IUnitOfWork unitOfWork, IEmailService emailService, ILogger<ScheduledEmailService> logger)
        {
            _emailService = emailService;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            //while (!stoppingToken.IsCancellationRequested)
            //{
            //    try
            //    {
            //        //var allWorkfow = await _unitOfWork.WorkFlow.GetAllAsync(0, 0);
            //        var allWorkfow = await connection.QueryAsync<WorkflowInstances>("select * from [dbo].[WorkflowInstances] order by CreatedDate desc", new { }
            //    );
            //        //var expiringWorkflows = allWorkfow
            //        //    .Where(w => w.ApprovalDate.Date == targetDate)
            //        //    .ToList();
            //        var targetDate = DateTime.Today.AddDays(4);
            //        var expiringWorkflows = allWorkfow.Where(w => w.ApprovalDate.HasValue && w.ApprovalDate.Value.Date <= targetDate && w.ApprovalDate.Value.Date >= DateTime.Today).ToList();
            //        dynamic table = null;
            //        string Title = null;
            //        string Refer = null;

            //        string appName = "";
            //        string url = "";

            //        foreach (var allWorkfows in expiringWorkflows)
            //        {
            //            var a = (await connection.QueryAsync<WorkflowApp>(
            //                "SELECT wa.* FROM [dbo].[WorkflowApp] wa INNER JOIN [dbo].[WorkflowInstances] wi ON wi.TemplateId = wa.TemplateId",
            //                new { }
            //            )).ToList();
            //            foreach (var ase in a)
            //            {
            //                var app = await connection.QueryAsync<App>(
            //               "SELECT *  FROM [dbo].[App]  WHERE Id = @AppId", new { AppId = ase.AppId });
            //                foreach (var apps in app)
            //                {
            //                    var s = $"SELECT TOP 1 * FROM [dbo].[{apps.AppCode}] WHERE Id = @ItemId";
            //                    table = await connection.QuerySingleOrDefaultAsync<dynamic>(s, new { ItemId = allWorkfows.ItemId });
            //                    if (table != null)
            //                    {
            //                        var baseUrl = await connection.ExecuteScalarAsync<string>(
            //                                @"SELECT TOP 1 m.Url
            //                                  FROM MenuApp ma
            //                                  JOIN Menus m ON ma.MenuId = m.Id
            //                                  WHERE ma.AppId = @AppId",
            //                                new { AppId = apps.Id }
            //                            );
            //                        Title = table?.Title ?? string.Empty;
            //                        Refer = table?.ReferenceCode ?? string.Empty;
            //                        appName = apps.AppName;
            //                        url = baseUrl;

            //                        break;
            //                    }
            //                }
            //            }
            //            var sql = @"
            //            SELECT ws.*
            //            FROM WorkflowStep ws
            //            INNER JOIN WorkflowInstances wi
            //              ON wi.TemplateId = ws.TemplateId
            //              AND wi.Id = @IdWorkflowInstance
            //            ORDER BY ws.[Order]
            //            OFFSET (@currentStep - 1) ROWS
            //            FETCH NEXT 1 ROWS ONLY;
            //            ";

            //            var step = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(
            //                sql,
            //                new
            //                {
            //                    IdWorkflowInstance = allWorkfows.Id,
            //                    currentStep = 0
            //                }
            //            );
            //            var unitOfCreator = await connection.QueryFirstOrDefaultAsync<User>(
            //        "SELECT * FROM [User] WHERE Id = @UserId",
            //    new { UserId = allWorkfows.CreatedBy });
            //            Guid? targetUnitId = null;
            //            if (step.IsDirectUnit == true)
            //            {

            //                var allParentUnitIds = await connection.QueryAsync<Guid>(
            //                        "WITH ret AS(SELECT * FROM Unit WHERE ID = @Id UNION ALL SELECT t.* FROM Unit t INNER JOIN ret r ON t.ID = r.ParentId) SELECT Id FROM ret",
            //                        new { Id = unitOfCreator.UnitId }
            //                    );
            //                foreach (var unitId in allParentUnitIds)
            //                {
            //                    var hasValidUser = await connection.ExecuteScalarAsync<bool>(
            //                          @"SELECT 1
            //              FROM [User] u
            //              JOIN [UserRole] ur ON u.Id = ur.IdUser
            //              WHERE u.UnitId = @UnitId AND ur.IdRole = @RoleId",
            //                        new { UnitId = unitId, RoleId = step.IdRoleAssign });

            //                    if (hasValidUser)
            //                    {
            //                        targetUnitId = unitId;
            //                        break;
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                targetUnitId = step.IdUnitAssign;
            //            }

            //            if (targetUnitId.HasValue)
            //            {
            //                var usersToNotify = await connection.QueryAsync<(Guid id, string Email, string FullName)>(
            //                      @"SELECT u.Id, u.Email, u.FullName
            //          FROM [User] u
            //          JOIN [UserRole] ur ON u.Id = ur.IdUser
            //          WHERE u.UnitId = @UnitId AND ur.IdRole = @RoleId",
            //                    new { UnitId = targetUnitId, RoleId = step.IdRoleAssign });

            //                foreach (var userToNotify in usersToNotify)
            //                {


            //                    if (allWorkfows.IsCompleted != true)
            //                    {
            //                        var hostUrl = _configuration["Host"];
            //                        await _emailService.SendEmailAsync(
            //                            userToNotify.Email,
            //                            $@"[{appName}] - {Title} - {Refer}",
            //                            $@"<div style=""font-family:Segoe UI, Helvetica, Arial, sans-serif; font-size:14px; line-height:1.6; color:#111;"">
            //                            <p>Xin chào {userToNotify.FullName},</p>
            //                            <p>Phiếu có mã {table.ReferenceCode} đang chờ <strong>bạn phê duyệt</strong> trong ứng dụng <strong>{appName}</strong>.</p>
            //                            <p>
            //                                <strong>Trạng thái hiện tại:</strong> Chờ phê duyệt<br/>
            //                                <strong>Người tạo:</strong> {unitOfCreator.FullName}<br/>
            //                                <strong>Thời điểm thông báo:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}
            //                            </p>
            //                            <p>Vui lòng đăng nhập hệ thống để xem chi tiết và thực hiện phê duyệt.</p>
            //                            <hr style=""border:none; border-top:1px solid #eee; margin:16px 0;""/>
            //                            <p style=""color:#666; font-size:12px;"">Đây là email tự động, vui lòng không trả lời email này.</p>
            //                                <p>0
            //                                    👉 <a href=""{hostUrl}/admin/app/{url}"" 
            //                                        style=""color:#007bff; text-decoration:none;"">
            //                                        Nhấn vào đây để xem chi tiết và phê duyệt
            //                                    </a>
            //                                </p>
            //                        </div>"
            //                        );

            //                    }
            //                }
            //            }

            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        _logger.LogError(ex, "Lỗi khi lấy danh sách email cần thông báo.");
            //    }

            //    // Delay 1 ngày (24h)
            //    await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            //}

        }
    }

}
