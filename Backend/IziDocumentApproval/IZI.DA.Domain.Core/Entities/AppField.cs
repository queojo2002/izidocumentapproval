namespace IZI.DA.Domain.Core.Entities;

public class AppField
{
    public Guid Id { get; set; }
    public Guid AppId { get; set; }
    public Guid? AppIdDetails { get; set; }
    public Guid? AppIdLookup { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid FieldId { get; set; }
    public bool IsRequired { get; set; }
    public int Sort { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? IsDelete { get; set; }
    public int? Max { get; set; }
    public int? Min { get; set; }
    public short? Precision { get; set; }
    public short? Scale { get; set; }
    public int? MaxLength { get; set; }
    public string? Key { get; set; }
    public string? Name { get; set; }
    public string? Picker { get; set; } // Picker type datetime
    public bool? IsLinked { get; set; }
    public bool? IsDuplicate { get; set; }
    public bool? IsMultiple { get; set; }
    public string? Expression { get; set; }
    public Field Field { get; set; } = new Field();
    public List<FieldOption> Options { get; set; } = new List<FieldOption>();
    public List<AppField>? AppFieldsDetails { get; set; }
    public string? DefaultValue { get; set; }
    public int? SortAFSF { get; set; }
    public Guid? AppFieldSectionFieldId { get; set; }
}

