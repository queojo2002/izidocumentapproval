namespace IZI.DA.Application.Dto.DTOs;

public class WorkflowStepDTO
{
    public Guid Id { get; set; }
    public Guid TemplateId { get; set; }
    public Guid? UserAssignId { get; set; }
    public Guid? RoleAssignId { get; set; }
    public Guid? UnitAssignId { get; set; }
    public string? StepName { get; set; }
    public int StepOrder { get; set; }
    public int Status { get; set; }
    public int? DueDays { get; set; }
    public string? ApproveButton { get; set; }
    public string? RejectButton { get; set; }
    public string? RequestEditButton { get; set; }
    public string? ForwardButton { get; set; }
    public DateTimeOffset Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
    public bool? DigitalSignature { get; set; }
}