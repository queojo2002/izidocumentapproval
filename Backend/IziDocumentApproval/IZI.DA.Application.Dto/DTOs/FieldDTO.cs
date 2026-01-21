namespace IZI.DA.Application.Dto.DTOs;

public class FieldDTO
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public short Status { get; set; }
    public FieldTypeDTO Type { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

