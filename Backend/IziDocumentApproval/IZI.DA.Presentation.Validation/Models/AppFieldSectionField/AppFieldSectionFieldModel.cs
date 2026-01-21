namespace IZI.DA.Presentation.Validation.Models.AppFieldSectionField;

public class AppFieldSectionFieldModel
{
    public Guid Id { get; set; }
    public Guid SectionId { get; set; }
    public Guid AppFieldId { get; set; }
    public int Sort { get; set; }
    public DateTime CreatedAt { get; set; }
}

