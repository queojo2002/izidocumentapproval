namespace IZI.DA.Application.Dto.DTOs;

public class DocumentTemplateDataDTO
{
    public Guid Id { get; set; }
    public Guid? IdAttachmentFile { get; set; }
    public int? No { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public string? Description { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? Created { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public List<Guid>? AttachmentFileIds { get; set; }
    public AttachmentFileDTO? AttachmentFile { get; set; }
}

