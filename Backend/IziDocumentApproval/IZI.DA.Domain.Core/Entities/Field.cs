namespace IZI.DA.Domain.Core.Entities;


public class Field
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public short Status { get; set; }
    public FieldType Type { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

}


