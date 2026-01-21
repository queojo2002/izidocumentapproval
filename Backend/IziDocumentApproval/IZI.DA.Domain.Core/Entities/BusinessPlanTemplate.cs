namespace IZI.DA.Domain.Core.Entities;

public partial class BusinessPlanTemplate
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Note { get; set; }

    public bool IsDefault { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual ICollection<BusinessPlanTemplateDetail> BusinessPlanTemplateDetails { get; set; } = new List<BusinessPlanTemplateDetail>();

    public virtual ICollection<BusinessPlan> BusinessPlans { get; set; } = new List<BusinessPlan>();
}
