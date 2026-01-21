namespace IZI.DA.Application.Dto.DTOs;

public class AppFileDynamicDTO
{
    public Guid Id { get; set; }
    public Guid AppId { get; set; }
    public Guid ItemId { get; set; }
    public string? FileAttachments { get; set; }
    public string? Note { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedAt { get; set; }
}

