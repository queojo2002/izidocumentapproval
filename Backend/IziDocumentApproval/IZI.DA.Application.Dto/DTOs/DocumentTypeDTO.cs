namespace IZI.DA.Application.Dto.DTOs;

public class DocumentTypeDTO
{
    public Guid Id { get; set; }
    public string? Name { get; set; } = null!;
    public string? ShortName { get; set; }
    public string? Description { get; set; }
    public bool Status { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
}

