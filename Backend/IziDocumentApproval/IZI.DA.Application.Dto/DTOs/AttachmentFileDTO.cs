namespace IZI.DA.Application.Dto.DTOs;

public class AttachmentFileDTO
{
    public Guid Id { get; set; }
    public string? FileName { get; set; }
    public string? FileDisplayName { get; set; }
    public string? FileUniqueName { get; set; }
    public int? Size { get; set; }
    public string? Type { get; set; }
    public string? Extension { get; set; }
    public string? Description { get; set; }
    public byte[]? FileAttach { get; set; }
    public string? LinkDownload { get; set; }
    public string? NameENG { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }

}

public class FileResultDTO
{
    public string? FileName { get; set; }
    public object? Content { get; set; }
    public string? Type { get; set; }
}

