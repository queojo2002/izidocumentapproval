namespace IZI.DA.Application.Dto.DTOs.BusinessPlan;

public partial class BusinessPlanDTO
{
    public Guid Id { get; set; }

    public Guid BusinessPlanTemplateId { get; set; }
    public string? ReferenceNumber { get; set; }

    public string Name { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public bool IsBlocked { get; set; }

    public string? Note { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
    public virtual ICollection<BusinessPlanDetailsDTO> BusinessPlanDetails { get; set; } = new List<BusinessPlanDetailsDTO>();
}
public partial class BusinessPlanDTOV2
{
    public Guid Id { get; set; }

    public Guid BusinessPlanTemplateId { get; set; }
    public string? ReferenceNumber { get; set; }

    public string Name { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public bool IsBlocked { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime Todate { get; set; }

    public string? Note { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }


}