namespace IZI.DA.Application.Dto.DTOs;

public class PrintAttachmentMappingsDTO
{
    public Guid Id { get; set; }

    public Guid AppId { get; set; }

    public Guid AttachmentFileId { get; set; }

    public int? Type { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public List<Guid> AttachmentFileIds { get; set; } = new List<Guid> { };
}

