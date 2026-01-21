namespace IZI.DA.Domain.Core.Entities;

public class AppDataLinkConfig
{
    public Guid Id { get; set; }
    public Guid SourceAppId { get; set; }
    public Guid TargetAppId { get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public App? SourceApp { get; set; }
    public App? TargetApp { get; set; }

}

