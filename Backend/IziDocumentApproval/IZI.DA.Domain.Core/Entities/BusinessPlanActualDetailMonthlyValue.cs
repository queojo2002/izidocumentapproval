namespace IZI.DA.Domain.Core.Entities;

public partial class BusinessPlanActualDetailMonthlyValue
{
    public Guid Id { get; set; }

    public Guid BusinessPlanActualDetailId { get; set; }

    public int Index { get; set; }

    public string? Title { get; set; }

    public string Month { get; set; } = null!;

    public string Year { get; set; } = null!;

    public decimal Value { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public virtual BusinessPlanActualDetail BusinessPlanActualDetail { get; set; } = null!;
}
