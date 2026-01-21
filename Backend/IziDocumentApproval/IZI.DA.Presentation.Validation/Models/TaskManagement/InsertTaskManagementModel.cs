using IZI.DA.Application.Dto.Enums;

namespace IZI.DA.Presentation.Validation.Models.TaskManagement;

public class InsertTaskManagementModel
{
    public Guid Id { get; set; }
    public Guid? ParentTaskId { get; set; }
    public Guid? ProcessorId { get; set; }
    public Guid? MainAssigneeId { get; set; }
    public Guid? DocumentId { get; set; }
    public Guid? DocumentInternalTextId { get; set; }
    public string? Name { get; set; }
    public TaskTypeEnum Type { get; set; }
    public int CriticalLevel { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public float? Hour { get; set; }
    public Guid? ClassifyId { get; set; }
    public string? Content { get; set; }
    public int? PercentCompleted { get; set; }
    public bool IsCompleted { get; set; }
    public List<Guid> AttachmentFileIds { get; set; } = new List<Guid> { };
    public List<Guid> TaskDepartmentMappings { get; set; } = new List<Guid>();
    public List<String> TaskRoles { get; set; } = new List<String>();
    public PlanTypeEnums? PlanType { get; set; }
    public bool IsReportRequest { get; set; }
    public bool? Force { get; set; } = false;
    public Guid? AppId { get; set; }
    public Guid? ItemId { get; set; }
}

