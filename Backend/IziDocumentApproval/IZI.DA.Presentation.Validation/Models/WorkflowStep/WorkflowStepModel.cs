namespace DPD.HR.Infrastructure.Validation.Models.WorkflowStep;

public class WorkflowStepModel
{
    public Guid? Id { get; set; }
    public Guid TemplateId { get; set; }
    public Guid? UserAssignId { get; set; }
    public Guid? RoleAssignId { get; set; }
    public Guid? UnitAssignId { get; set; }
    public string? StepName { get; set; }
    public int Status { get; set; }
    public int? DueDays { get; set; }
    public string? ApproveButton { get; set; }
    public string? RejectButton { get; set; }
    public string? RequestEditButton { get; set; }
    public string? ForwardButton { get; set; }
    public bool? DigitalSignature { get; set; }
}