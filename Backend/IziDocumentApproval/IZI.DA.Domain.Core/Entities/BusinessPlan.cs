namespace IZI.DA.Domain.Core.Entities;

public class BusinessPlan
{
    public Guid Id { get; set; }

    public Guid BusinessPlanTemplateId { get; set; }
    public string? ReferenceNumber { get; set; }

    public string Name { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public string? Note { get; set; }

    public bool IsBlocked { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual ICollection<BusinessPlanActualMapping> BusinessPlanActualMappings { get; set; } = new List<BusinessPlanActualMapping>();

    public virtual ICollection<BusinessPlanDetail> BusinessPlanDetails { get; set; } = new List<BusinessPlanDetail>();

    public virtual BusinessPlanTemplate BusinessPlanTemplate { get; set; } = null!;
}
