namespace IZI.DA.Application.Dto.Args.BusinessPlan;

public partial class BusinessPlanArgs
{
    public Guid Id { get; set; }

    public Guid BusinessPlanTemplateId { get; set; }

    public string Name { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public DateTimeOffset FromDate { get; set; }

    public DateTimeOffset ToDate { get; set; }

    public string Note { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual ICollection<BusinessPlanDetailArgs> BusinessPlanDetails { get; set; } = new List<BusinessPlanDetailArgs>();

    public virtual BusinessPlanTemplateArgs BusinessPlanTemplateArgs { get; set; } = null!;
}
