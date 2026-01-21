namespace IZI.DA.Application.Dto.DTOs.BusinessPlan.Actual;

public partial class BusinessPlanActualDTO
{
    public Guid Id { get; set; }

    public Guid BusinessPlanTemplateId { get; set; }

    public Guid CompanyId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public string ReferenceNumber { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Note { get; set; }

    public bool IsBlocked { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
    public virtual ICollection<BusinessPlanActualDetailsDTO> BusinessPlanActualDetails { get; set; } = new List<BusinessPlanActualDetailsDTO>();
    public virtual ICollection<BusinessPlanActualMappingDTO> BusinessPlanActualMappings { get; set; } = new List<BusinessPlanActualMappingDTO>();
}

public partial class BusinessPlanActualDTOV2
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public string Name { get; set; } = null!;

    public bool IsBlocked { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
}
