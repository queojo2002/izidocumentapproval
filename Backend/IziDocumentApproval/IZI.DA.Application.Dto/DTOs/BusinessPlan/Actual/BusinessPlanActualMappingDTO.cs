namespace IZI.DA.Application.Dto.DTOs.BusinessPlan.Actual;

public partial class BusinessPlanActualMappingDTO
{
    public Guid Id { get; set; }

    public Guid BusinessPlanActualId { get; set; }

    public Guid BusinessPlanId { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public virtual BusinessPlanDTO? BusinessPlan { get; set; } = null!;

    public virtual BusinessPlanActualDTO? BusinessPlanActualDto { get; set; } = null!;
}
