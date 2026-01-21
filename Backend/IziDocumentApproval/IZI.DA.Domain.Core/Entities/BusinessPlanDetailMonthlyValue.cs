namespace IZI.DA.Domain.Core.Entities;


public partial class BusinessPlanDetailMonthlyValue
{
    public Guid Id { get; set; }

    public Guid? BusinessPlanDetailId { get; set; }

    public string Month { get; set; } = null!;

    public string Year { get; set; } = null!;

    public decimal Value { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public virtual BusinessPlanDetail? BusinessPlanDetail { get; set; }
}
