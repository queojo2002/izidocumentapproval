namespace IZI.DA.Presentation.Validation.Models.AppFieldSection;

public class AppFieldSectionModel
{
    public Guid Id { get; set; }
    public Guid AppId { get; set; }
    public string? Name { get; set; }
    public int Sort { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

