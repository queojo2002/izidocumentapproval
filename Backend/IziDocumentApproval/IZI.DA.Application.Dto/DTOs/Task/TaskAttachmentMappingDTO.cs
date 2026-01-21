namespace IZI.DA.Application.Dto.DTOs.Task;

public class TaskAttachmentMappingDTO
{
    public Guid Id { get; set; }
    public Guid TaskManagementMappingId { get; set; }
    public Guid AttachmentFileId { get; set; }
    public string? FileName { get; set; }
    public string? FileDisplayName { get; set; }
    public string? FileUniqueName { get; set; }
    public int? Size { get; set; }
    public string? Type { get; set; }
    public string? Extension { get; set; }
    public string? LinkDownload { get; set; }
    public string? Description { get; set; }
}

