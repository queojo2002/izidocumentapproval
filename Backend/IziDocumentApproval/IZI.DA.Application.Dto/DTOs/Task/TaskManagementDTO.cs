using IZI.DA.Application.Dto.Enums;

namespace IZI.DA.Application.Dto.DTOs.Task;

public partial class TaskManagementDTO
{
    public Guid Id { get; set; }
    public Guid? ParentTaskId { get; set; }
    public string? Name { get; set; }
    public string? ReferenceNumber { get; set; }
    public Guid? ProcessorId { get; set; }
    public Guid MainAssigneeId { get; set; }
    public int? AssignType { get; set; }
    public string? ProcessorCode { get; set; }
    public string? ProcessorName { get; set; }
    public Guid? DocumentId { get; set; }
    public Guid? DocumentInternalTextId { get; set; }
    public Guid? AppId { get; set; }
    public string? AppCode { get; set; }
    public Guid? ItemId { get; set; }
    public string? ReferenceCode { get; set; }
    public Guid? WorkflowInstanceId { get; set; }
    public Guid? WorkflowStepId { get; set; }
    public string? DocumentReferenceNumber { get; set; }
    public float? Scale { get; set; }
    public int? Type { get; set; }
    public int? CriticalLevel { get; set; }
    public Guid? ClassifyId { get; set; }
    public double? Hour { get; set; }
    public int? PercentCompleted { get; set; }
    public string? Content { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool? IsReportRequest { get; set; }
    public bool? IsSendMail { get; set; }
    public bool? IsDeleted { get; set; }
    public string? Status { get; set; }
    public string? TaskType { get; set; }
    public int? StatusActionApp { get; set; }
    public PlanTypeEnums? PlanType { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid CreatedById { get; set; }
    public Guid ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
    public virtual ICollection<TaskExtendDTO> TaskExtends { get; set; } = new List<TaskExtendDTO>();
    public virtual ICollection<TaskAttachmentMappingDTO> TaskAttachmentMappings { get; set; } = new List<TaskAttachmentMappingDTO>();
    public virtual ICollection<TaskDepartmentMappingDTO> TaskDepartmentMappings { get; set; } = new List<TaskDepartmentMappingDTO>();
    public virtual DocumentsInternalTextDTO? DocumentsInternalText { get; set; }
    public List<Guid> AttachmentFileIds { get; set; } = new List<Guid> { };
    public List<TaskManagementDTO>? Children { get; set; } = new List<TaskManagementDTO>();
}
