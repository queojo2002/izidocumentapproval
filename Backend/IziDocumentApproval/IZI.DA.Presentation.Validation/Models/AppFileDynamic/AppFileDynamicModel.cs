namespace IZI.DA.Presentation.Validation.Models.AppFile;

public class AppFileDynamicModel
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

