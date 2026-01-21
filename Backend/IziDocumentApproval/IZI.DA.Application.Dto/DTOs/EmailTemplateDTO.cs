namespace IZI.DA.Application.Dto.DTOs;

public class EmailTemplateDTO
{
    public Guid Id { get; set; }
    public string? TemplateCode { get; set; }
    public string? TemplateName { get; set; }
    public string? TemplateDescription { get; set; }
    public string? Subject { get; set; }
    public string? BodyHTML { get; set; }
    public bool IsHidden { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
}

