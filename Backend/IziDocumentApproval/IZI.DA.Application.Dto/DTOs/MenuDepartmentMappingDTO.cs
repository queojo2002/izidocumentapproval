using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Dto.DTOs;

public class MenuDepartmentMappingDTO
{
    public Guid Id { get; set; }
    public Guid MenuId { get; set; }
    public Guid UnitId { get; set; }
    public bool? IsDeleted { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }

    // Navigation
    public MenuDTO? Menu { get; set; }
    public Unit? Unit { get; set; }
}

