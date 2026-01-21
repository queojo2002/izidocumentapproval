namespace IZI.DA.Application.Dto.Args.BusinessPlan;
public partial class BusinessPlanDetailMonthlyValueArgs
{
    public Guid? BusinessPlanDetailId { get; set; }

    public string Month { get; set; } = null!;

    public string Year { get; set; } = null!;

    public decimal Value { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public virtual BusinessPlanDetailArgs? BusinessPlanDetail { get; set; }
}
