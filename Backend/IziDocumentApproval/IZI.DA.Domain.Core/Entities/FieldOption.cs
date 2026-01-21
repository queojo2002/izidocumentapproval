namespace IZI.DA.Domain.Core.Entities;

public class FieldOption
{
    public Guid Id { get; set; }
    public Guid AppFieldId { get; set; }
    public string? Label { get; set; }
    public string? Value { get; set; }
    public int SortOrder { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }

}

