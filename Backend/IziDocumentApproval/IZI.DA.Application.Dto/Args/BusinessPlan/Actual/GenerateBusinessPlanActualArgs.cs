namespace IZI.DA.Application.Dto.Args.BusinessPlan.Actual;

public class GenerateBusinessPlanActualArgs
{
    public List<Guid> BusinessPlanIds { get; set; }
    public Guid BusinessPlanTemplateId { get; set; }
    public string? Name { get; set; }
}