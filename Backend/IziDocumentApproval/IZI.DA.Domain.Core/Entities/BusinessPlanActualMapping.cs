namespace IZI.DA.Domain.Core.Entities;

public partial class BusinessPlanActualMapping
{
    public Guid Id { get; set; }

    public Guid BusinessPlanActualId { get; set; }

    public Guid BusinessPlanId { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public virtual BusinessPlan? BusinessPlan { get; set; } = null!;

    public virtual BusinessPlanActual? BusinessPlanActual { get; set; } = null!;
}
