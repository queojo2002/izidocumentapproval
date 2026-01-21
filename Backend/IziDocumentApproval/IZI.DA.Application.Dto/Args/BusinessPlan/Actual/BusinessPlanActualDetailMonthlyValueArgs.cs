namespace IZI.DA.Application.Dto.Args.BusinessPlan.Actual;

public partial class BusinessPlanActualDetailMonthlyValueArgs
{
    public Guid Id { get; set; }

    public Guid BusinessPlanActualDetailId { get; set; }

    public int Index { get; set; }

    public string? Title { get; set; }
    public string Month { get; set; } = null!;
    public string Year { get; set; } = null!;

    public decimal Value { get; set; }
}
