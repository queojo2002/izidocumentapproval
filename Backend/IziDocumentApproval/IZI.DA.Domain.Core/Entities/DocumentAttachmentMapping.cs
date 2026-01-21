namespace IZI.DA.Domain.Core.Entities;


public partial class DocumentAttachmentMapping
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public Guid AttachmentFileId { get; set; }
    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }
    public string? FileName { get; set; }
    public string? FileDisplayName { get; set; }
    public string? FileUniqueName { get; set; }
    public int? Size { get; set; }
    public string? Type { get; set; }
    public string? Extension { get; set; }
    public string? Description { get; set; }
    public string? LinkDownload { get; set; }
}
