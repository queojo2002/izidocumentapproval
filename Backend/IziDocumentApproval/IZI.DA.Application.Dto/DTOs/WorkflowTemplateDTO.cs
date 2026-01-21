namespace IZI.DA.Application.Dto.DTOs;

public class WorkflowTemplateDTO
{
    public Guid Id { get; set; }
    public string? WorkflowName { get; set; }
    public string? WorkflowCode { get; set; }
    public int Order { get; set; }
    public int? Status { get; set; }
    public bool Freedom { get; set; }
    public string? StartButton { get; set; }
    public string? FinalButton { get; set; }
    public DateTimeOffset Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
    public bool? IsSignature { get; set; }
}