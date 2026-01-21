namespace IZI.DA.Application.Dto.DTOs;

public class AppDataLinkMappingDTO
{
    public Guid Id { get; set; }
    public Guid AppDataLinkConfigId { get; set; }
    public Guid AppFieldSourceId { get; set; }
    public Guid AppFieldTargetId { get; set; }
    public string? ConstantValue { get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public AppDataLinkConfigDTO? AppDataLinkConfig { get; set; }
    public AppFieldDTO? AppFieldSource { get; set; }
    public AppFieldDTO? AppFieldTarget { get; set; }
}

