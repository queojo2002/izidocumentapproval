namespace IZI.DA.Application.Dto.DTOs;

public class AppFieldSectionFieldDTO
{
    public Guid Id { get; set; }
    public Guid AppFieldSectionId { get; set; }
    public Guid AppFieldId { get; set; }
    public int Sort { get; set; }
    public DateTime CreatedAt { get; set; }
}

