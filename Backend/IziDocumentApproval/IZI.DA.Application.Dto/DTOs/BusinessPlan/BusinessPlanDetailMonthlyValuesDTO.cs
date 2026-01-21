namespace IZI.DA.Application.Dto.DTOs.BusinessPlan;

public partial class BusinessPlanDetailMonthlyValuesDTO
{
    public Guid Id { get; set; }

    public Guid? BusinessPlanDetailId { get; set; }
    public string Month { get; set; } = null!;
    public string Year { get; set; } = null!;
    public decimal Value { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
}
