namespace IZI.DA.Application.Dto.Args.BusinessPlan;
public partial class BusinessPlanTemplateArgs
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Note { get; set; }

    public virtual ICollection<BusinessPlanTemplateDetailArgs> BusinessPlanTemplateDetails { get; set; } = new List<BusinessPlanTemplateDetailArgs>();

}
