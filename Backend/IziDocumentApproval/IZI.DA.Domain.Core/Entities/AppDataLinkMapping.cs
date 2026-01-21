namespace IZI.DA.Domain.Core.Entities;

public class AppDataLinkMapping
{
    public Guid Id { get; set; }
    public Guid AppDataLinkConfigId { get; set; }
    public Guid AppFieldSourceId { get; set; }
    public Guid AppFieldTargetId { get; set; }
    public string? ConstantValue { get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public AppDataLinkConfig? AppDataLinkConfig { get; set; }
    public AppField? AppFieldSource { get; set; }
    public AppField? AppFieldTarget { get; set; }
}

