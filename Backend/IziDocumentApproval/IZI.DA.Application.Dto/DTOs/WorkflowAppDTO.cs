namespace IZI.DA.Application.Dto.DTOs;

public class WorkflowAppDTO
{
    public Guid Id { get; set; }
    public Guid AppId { get; set; }
    public Guid? UserId { get; set; }
    public Guid TemplateId { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsSignature { get; set; }
}

