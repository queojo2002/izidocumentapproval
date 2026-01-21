namespace IZI.DA.Presentation.Validation.Models.Field;

public class FieldModel
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public short Status { get; set; }
    public FieldTypeModel Type { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

}

