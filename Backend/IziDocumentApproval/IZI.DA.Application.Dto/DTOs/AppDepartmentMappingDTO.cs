namespace IZI.DA.Application.Dto.DTOs;

public class AppDepartmentMappingDTO
{
    public Guid Id { get; set; }
    public Guid AppId { get; set; }
    public Guid UnitId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset Created { get; set; }
    public DateTimeOffset Modified { get; set; }
    public Guid CreatedById { get; set; }
    public Guid ModifiedById { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string ModifiedBy { get; set; } = string.Empty;
    public string CreatedByFullName { get; set; } = string.Empty;
    public string ModifiedByFullName { get; set; } = string.Empty;
}

