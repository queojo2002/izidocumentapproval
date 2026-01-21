namespace IZI.DA.Presentation.Validation.Models.AppDataLinkConfig;

public class AppDataLinkConfigModel
{
    public Guid Id { get; set; }
    public Guid SourceAppId { get; set; }
    public Guid TargetAppId { get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
}

