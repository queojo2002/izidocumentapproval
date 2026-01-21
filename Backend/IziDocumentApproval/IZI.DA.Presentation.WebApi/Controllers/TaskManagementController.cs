using IZI.DA.Application.Dto.Args.Task;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Dto.DTOs.Task;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Constans;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.TaskManagement;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;

namespace IZI.DA.Presentation.WebApi.Controllers;


[ApiController]
[Route("api/v1/taskManagement")]
public class TaskManagementController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TaskManagementController> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string TEMPLATE_PATH;
    private readonly string TEMPLATE_PATH_EXCEL;
    private string _uploadedFilesFolder = string.Empty;


    #endregion

    #region ===[ Constructor ]=================================================================

    public TaskManagementController(IUnitOfWork unitOfWork, ILogger<TaskManagementController> logger, IHttpClientFactory httpClientFactory, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "TaskManagements\\Mau_BaoCaoCongViec_CaNhan.docx");
        TEMPLATE_PATH_EXCEL = Path.Combine(env.ContentRootPath, "Templates", "TaskManagements\\Mau_BaoCaoCongViec_CaNhan.xlsx");
        _uploadedFilesFolder = Path.Combine(env.ContentRootPath, "Attachments");
    }

    #endregion

    [HttpGet("getListTaskManagement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListTaskManagement(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.TaskManagement.GetAllAsync(pageNumber, pageSize, idUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("searchTask")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SearchTask(SearchTaskDTO searchParams)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.TaskManagement.SearchTaskAsync(searchParams, idUserCurrent);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpPost("exportPersonalTaskReport")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ExportPersonalTaskReport(SearchTaskDTO searchParams)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var unitId = (Guid)Request.HttpContext.Items["UnitId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.TaskManagement.SearchTaskAsync(searchParams, idUserCurrent);

        if (!System.IO.File.Exists(TEMPLATE_PATH_EXCEL))
            return NotFound("Không tìm thấy file template Excel");

        var nameUnit = string.Empty;

        var units = await _unitOfWork.Unit.GetAllAsync(0, 0);

        if (units.ListPayload != null && units.ListPayload.Any())
        {
            var userUnit = units.ListPayload.FirstOrDefault(u => u.Id == unitId);

            if (userUnit != null)
            {
                nameUnit = userUnit.UnitName;
            }
        }

        var listTask = FlattenTaskTree(templateApi.ListPayload.ToList());

        using var package = new ExcelPackage(new FileInfo(TEMPLATE_PATH_EXCEL));

        var ws = package.Workbook.Worksheets[0];

        ws.Cells[2, 1].Value = $"{nameUserCurrent} - {nameUnit}";

        if (templateApi.ListPayload != null && templateApi.ListPayload.Any())
        {
            int row = 5; // giả sử bắt đầu ghi từ dòng 5

            foreach (var item in listTask)
            {
                ws.Cells[row, 1].Value = item.Name;
                ws.Cells[row, 2].Value = item.ReferenceNumber;
                ws.Cells[row, 3].Value = item.CriticalLevel switch
                {
                    1 => "Bình thường",
                    2 => "Quan trọng",
                    3 => "Rất quan trọng",
                    4 => "Không quan trọng",
                    5 => "Thiết yếu",
                    _ => "Không xác định"
                };
                ws.Cells[row, 4].Value = $"{item.FromDate!.Value.Date.ToString("dd/MM/yyyy")} - {item.ToDate!.Value.Date.ToString("dd/MM/yyyy")}";
                ws.Cells[row, 5].Value = item.Content;
                ws.Cells[row, 6].Value = item.Status switch
                {
                    "New" => "Mới tạo",
                    "Viewed" => "Đã xem",
                    "In Process" => "Đang thực hiện",
                    "Reporting" => "Đang báo cáo",
                    "Completed" => "Hoàn thành",
                    _ => "Không xác định"
                };

                row++;
            }

            var dataRange = ws.Cells[5, 1, row - 1, 6];

            dataRange.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            dataRange.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            dataRange.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            dataRange.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

            dataRange.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            dataRange.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

            for (int col = 1; col <= 6; col++)
            {
                if (col != 5) // không autofit cột Content
                {
                    ws.Column(col).AutoFit();
                }
            }

            var contentColumn = ws.Column(5);
            contentColumn.Width = 60;
            contentColumn.Style.WrapText = true;

            // Tự động tăng chiều cao dòng cho wrap text
            for (int r = 5; r < row; r++) // r = row
            {
                ws.Row(r).CustomHeight = false;  // cho phép Excel tự giãn chiều cao
            }
        }

        var excelBytes = package.GetAsByteArray();

        string fileExport = $"BaoCao_CongViec_{nameUserCurrent}_{DateTime.Now:yyyyMMddHHmm}.xlsx";

        return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileExport);
    }


    [HttpGet("getListTaskManagementByWorkSchedule")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListTaskManagementByWorkSchedule(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.TaskManagement.GetAllByWorkScheduleAsync(pageNumber, pageSize, idUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getAllByTaskId")]
    public async Task<IActionResult> GetAllByTaskId(int pageNumber, int pageSize, Guid taskId)
    {

        var templateApi = await _unitOfWork.TaskManagement.GetAllByTaskIdAsync(pageNumber, pageSize, taskId);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getTaskManagementById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListTaskManagementById(Guid id)
    {
        var templateApi = await _unitOfWork.TaskManagement.GetByIdAsync(id);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getListByIdDocumentInternal")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListByIdDocumentInternal(int pageNumber, int pageSize, Guid idDocumentInternal)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var templateApi = await _unitOfWork.TaskManagement.GetListByIdDocumentInternal(pageNumber, pageSize, idDocumentInternal, idUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPost("insertTaskManagement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertTaskManagement(InsertTaskManagementModel model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        if (model.ToDate < model.FromDate)
        {
            return Ok(new TemplateApi<TaskManagementDTO>(null, null, "Ngày bắt đầu phải bé hơn hoặc bằng ngày kết thúc!", false, 0, 0, 0, 0));
        }
        var taskManagementDTO = model.Adapt<TaskManagementDTO>();
        List<TaskDepartmentMappingDTO> taskDepartmentMappings = new List<TaskDepartmentMappingDTO>();

        taskManagementDTO.Id = Guid.NewGuid();
        taskManagementDTO.PercentCompleted = model.IsCompleted ? 100 : model.PercentCompleted ?? 0;
        taskManagementDTO.IsDeleted = false;
        taskManagementDTO.Created = DateTime.Now;
        taskManagementDTO.Modified = DateTime.Now;
        taskManagementDTO.CreatedById = idUserCurrent;
        taskManagementDTO.ModifiedById = idUserCurrent;
        taskManagementDTO.CreatedBy = nameUserCurrent;
        taskManagementDTO.ModifiedBy = nameUserCurrent;
        taskManagementDTO.CreatedByFullName = nameUserCurrent;
        taskManagementDTO.ModifiedByFullName = nameUserCurrent;
        taskManagementDTO.Status = StatusConst.Task.NEW;
        if (model.IsReportRequest == true)
        {
            taskManagementDTO.Type = 2;
        }

        taskDepartmentMappings.Add(new()
        {
            Id = Guid.NewGuid(),
            TaskManagementId = taskManagementDTO.Id,
            UserId = model.MainAssigneeId ?? Guid.Parse(model.ProcessorId.ToString()),
            IsCoordinated = false,
            IsProcessed = model.TaskRoles?.Contains("IsProcessed") ?? false,
            IsViewed = model.TaskRoles?.Contains("IsViewed") ?? false

        });

        if (model.TaskDepartmentMappings != null && model.TaskDepartmentMappings.Any())
        {
            foreach (var item in model.TaskDepartmentMappings)
            {
                taskDepartmentMappings.Add(new()
                {
                    Id = Guid.NewGuid(),
                    TaskManagementId = taskManagementDTO.Id,
                    UserId = item,
                    IsCoordinated = true,
                    IsProcessed = true,
                    IsViewed = true
                });
            }
        }

        taskManagementDTO.TaskDepartmentMappings = taskDepartmentMappings;


        var result = await _unitOfWork.TaskManagement.InsertAsync(taskManagementDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }


    [HttpPut("updateTaskManagement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateTaskManagement(InsertTaskManagementModel model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        if (model.ToDate < model.FromDate)
        {
            return Ok(new TemplateApi<TaskManagementDTO>(null, null, "Ngày bắt đầu phải bé hơn hoặc bằng ngày kết thúc!", false, 0, 0, 0, 0));
        }
        var taskManagementDTO = model.Adapt<TaskManagementDTO>();
        List<TaskDepartmentMappingDTO> taskDepartmentMappings = new List<TaskDepartmentMappingDTO>();

        taskManagementDTO.PercentCompleted = model.IsCompleted ? 100 : model.PercentCompleted ?? 0;

        taskDepartmentMappings.Add(new()
        {
            Id = Guid.NewGuid(),
            TaskManagementId = taskManagementDTO.Id,
            UserId = model.MainAssigneeId ?? Guid.Empty,
            IsCoordinated = false,
            IsProcessed = true,
            IsViewed = true
        });

        if (model.TaskDepartmentMappings != null && model.TaskDepartmentMappings.Any())
        {
            foreach (var item in model.TaskDepartmentMappings)
            {
                taskDepartmentMappings.Add(new()
                {
                    Id = Guid.NewGuid(),
                    TaskManagementId = taskManagementDTO.Id,
                    UserId = item,
                    IsCoordinated = true,
                    IsProcessed = false,
                    IsViewed = true
                });
            }
        }

        taskManagementDTO.TaskDepartmentMappings = taskDepartmentMappings;

        var result = await _unitOfWork.TaskManagement.UpdateAsync(taskManagementDTO, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }
    private double GetTaskHours(DateTime from, DateTime to, double? hourInput)
    {
        if (hourInput.HasValue)
            return hourInput.Value;
        var totalDays = (to.Date - from.Date).TotalDays + 1;
        return totalDays * 8;
    }
    [HttpPost("assignTaskManagement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> AssignTaskManagement(InsertTaskManagementModel model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var tasks = await _unitOfWork.TaskManagement.GetAllAsync(0, 0);

        var listUser = await _unitOfWork.TaskManagement.GetByTaskManagementDepartmentMappings(0, 0);

        var assignedUsers = new List<Guid>();

        if (model.TaskDepartmentMappings != null)
        {
            foreach (var item in model.TaskDepartmentMappings)
            {
                if (listUser.ListPayload.Where(x => x.UserId == item).Count() > 0)
                {
                    assignedUsers.AddRange(listUser.ListPayload.Where(x => x.UserId == item).Select(x => x.TaskManagementId));
                }
            }
        }

        var userTasks = tasks.ListPayload.Where(x => (x.MainAssigneeId == model.MainAssigneeId || assignedUsers.Contains(x.Id))).ToList();

        double newTaskHours = GetTaskHours(model.FromDate.Value, model.ToDate.Value, model.Hour);

        int daysInMonth = DateTime.DaysInMonth(model.FromDate.Value.Year, model.FromDate.Value.Month);

        foreach (var t in userTasks)
        {
            var taskStart = t.FromDate.Value.Month;
            var year = t.FromDate.Value.Year;

            if (model.FromDate.Value.Month == taskStart && model.FromDate.Value.Year <= year)
            {
                double hours = GetTaskHours(t.FromDate.Value, t.ToDate.Value, t.Hour);

                newTaskHours += hours;
            }
        }

        if ((daysInMonth * 8 - newTaskHours) < 0 && model.Force == false)
        {
            return Ok(new
            {
                warning = true,
                message = "Người này đã vượt quá 8 giờ làm việc trong ngày.",
            });
        }

        if (model.ToDate < model.FromDate)
        {
            return Ok(new TemplateApi<TaskManagementDTO>(null, null, "Ngày bắt đầu phải bé hơn hoặc bằng ngày kết thúc!", false, 0, 0, 0, 0));
        }

        var taskManagementDTO = model.Adapt<TaskManagementDTO>();

        List<TaskDepartmentMappingDTO> taskDepartmentMappings = new List<TaskDepartmentMappingDTO>();

        taskManagementDTO.Id = Guid.NewGuid();
        taskManagementDTO.ParentTaskId = model.Id;
        taskManagementDTO.PercentCompleted = model.IsCompleted ? 100 : model.PercentCompleted ?? 0;
        taskManagementDTO.IsDeleted = false;
        taskManagementDTO.Created = DateTime.Now;
        taskManagementDTO.Modified = DateTime.Now;
        taskManagementDTO.CreatedById = idUserCurrent;
        taskManagementDTO.ModifiedById = idUserCurrent;
        taskManagementDTO.CreatedBy = nameUserCurrent;
        taskManagementDTO.ModifiedBy = nameUserCurrent;
        taskManagementDTO.CreatedByFullName = nameUserCurrent;
        taskManagementDTO.ModifiedByFullName = nameUserCurrent;
        taskManagementDTO.Status = StatusConst.Task.NEW;

        taskDepartmentMappings.Add(new()
        {
            Id = Guid.NewGuid(),
            TaskManagementId = taskManagementDTO.Id,
            UserId = model.MainAssigneeId ?? Guid.Empty,
            IsCoordinated = false,
            IsProcessed = true,
            IsViewed = true
        });

        if (model.TaskDepartmentMappings != null && model.TaskDepartmentMappings.Any())
        {
            foreach (var item in model.TaskDepartmentMappings)
            {
                taskDepartmentMappings.Add(new()
                {
                    Id = Guid.NewGuid(),
                    TaskManagementId = taskManagementDTO.Id,
                    UserId = item,
                    IsCoordinated = true,
                    IsProcessed = false,
                    IsViewed = true
                });
            }
        }

        taskManagementDTO.TaskDepartmentMappings = taskDepartmentMappings;

        var result = await _unitOfWork.TaskManagement.AssignTask(taskManagementDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPost("processTaskManagement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ProcessTaskManagement(InsertTaskManagementModel model)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        if (model.Id == new Guid("A0B71BEE-E450-416B-9845-556F007B3283"))
        {
            return Ok(new TemplateApi<TaskManagementDTO>(null, null, "Công việc nội bộ không thể xử lý !", false, 0, 0, 0, 0));
        }

        var ip = HttpContext.Connection.RemoteIpAddress;

        string clientIp = ip?.ToString()!;

        if (ip != null && ip.IsIPv4MappedToIPv6)
            clientIp = ip.MapToIPv4().ToString();

        var forwarded = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwarded))
            clientIp = forwarded.Split(',').First().Trim();

        if (clientIp == "::1" || clientIp == "127.0.0.1")
        {
            var http = _httpClientFactory.CreateClient();
            clientIp = await http.GetStringAsync("https://api.ipify.org");
        }

        var client = _httpClientFactory.CreateClient();
        var geoJson = await client.GetStringAsync($"http://ip-api.com/json/{clientIp}");

        dynamic geo = Newtonsoft.Json.JsonConvert.DeserializeObject(geoJson)!;

        string location = $"{geo.city}, {geo.regionName}, {geo.country}";

        var listLog = new TaskManagementLogDTO()
        {
            Id = Guid.NewGuid(),
            CreateBy = idUserCurrent,
            Action = $"<b>Xử lý công việc từ IP:</b> {clientIp}<br/><b>Vị trí:</b> {location}",
            CreateDate = DateTime.Now,
            IdTaskManagement = model.Id,
            IpAddress = clientIp
        };

        await _unitOfWork.TaskManagement.InsertLogAsync(listLog, idUserCurrent, nameUserCurrent);

        var taskManagementDTO = model.Adapt<TaskManagementDTO>();

        taskManagementDTO.PercentCompleted = model.PercentCompleted ?? 0;

        var result = await _unitOfWork.TaskManagement.ProcessTask(taskManagementDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPost("extendTaskManagement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ExtendTasks(ExtendTaskArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.TaskManagement.ExtendTasks(args, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    [HttpPost("approveExtendTaskManagement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ApproveExtendTaskManagement(ApproveExtendTaskArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.TaskManagement.ApproveExtendTask(args, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    [HttpPut("updateTaskManagementStatus")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateTaskManagementStatus(UpdateStatusTaskArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var taskDTO = await _unitOfWork.TaskManagement.UpdateStatusTask(args, idUserCurrent, nameUserCurrent);
        return Ok(taskDTO);
    }
    [HttpPut("updateTaskManagementScale")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateTaskManagementScale(UpdateScaleTaskArgs args)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var task = await _unitOfWork.TaskManagement.GetByIdAsync(args.Id);
        if (idUserCurrent != task.Payload.CreatedById)
        {
            return Ok(new TemplateApi<TaskManagementDTO>(null, null, "Người dùng không có quyền đánh giá!", false, 0, 0, 0, 0));
        }
        var taskDTO = await _unitOfWork.TaskManagement.UpdateScaleTask(args, idUserCurrent, nameUserCurrent);
        return Ok(taskDTO);
    }

    [HttpGet("getHistoryTaskManagement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetHistoryTaskManagement(Guid id, int pageNumber, int pageSize)
    {
        var taskHistoriesDatas = await _unitOfWork.TaskManagement.GetTaskManagementHistories(id, pageNumber, pageSize);

        return Ok(taskHistoriesDatas);
    }

    [HttpDelete("deleteTaskManagement")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteTaskManagement([FromBody] List<Guid> idsTask)
    {
        var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
        var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

        var result = await _unitOfWork.TaskManagement.RemoveListAsync(idsTask, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Xóa TaskManagement: {message}", result.Message);
        return Ok(result);
    }

    [HttpDelete("deleteTaskAttachmentMapping")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteTaskAttachmentMapping(Guid id)
    {
        var idUserCurrent = HttpContext.Items.ContainsKey("UserId") ? (Guid)HttpContext.Items["UserId"]! : Guid.Empty;
        var nameUserCurrent = HttpContext.Items.ContainsKey("UserName") ? (string)HttpContext.Items["UserName"]! : "system";

        var result = await _unitOfWork.TaskManagement.RemoveTaskAttachmentMappingAsync(new List<Guid> { id }, _uploadedFilesFolder, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Xóa TaskManagement: {message}", result.Message);
        return Ok(result);
    }


    private List<TaskManagementDTO> FlattenTaskTree(List<TaskManagementDTO> tree)
    {
        var result = new List<TaskManagementDTO>();

        void Traverse(IEnumerable<TaskManagementDTO> nodes)
        {
            foreach (var node in nodes)
            {
                result.Add(node);

                if (node.Children != null && node.Children.Any())
                    Traverse(node.Children);
            }
        }

        Traverse(tree);
        return result;
    }

}

