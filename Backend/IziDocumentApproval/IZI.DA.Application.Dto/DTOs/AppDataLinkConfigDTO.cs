namespace IZI.DA.Application.Dto.DTOs;

public class AppDataLinkConfigDTO
{
    public Guid Id { get; set; }
    public Guid SourceAppId { get; set; }
    public Guid TargetAppId { get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public AppDTO? SourceApp { get; set; }
    public AppDTO? TargetApp { get; set; }
}

