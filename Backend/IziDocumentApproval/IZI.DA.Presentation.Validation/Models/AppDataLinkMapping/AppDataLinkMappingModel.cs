namespace IZI.DA.Presentation.Validation.Models.AppDataLinkMapping;

public class AppDataLinkMappingModel
{
    public Guid Id { get; set; }
    public Guid AppDataLinkConfigId { get; set; }
    public Guid? AppFieldSourceId { get; set; }
    public Guid AppFieldTargetId { get; set; }
    public string? ConstantValue { get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
}

