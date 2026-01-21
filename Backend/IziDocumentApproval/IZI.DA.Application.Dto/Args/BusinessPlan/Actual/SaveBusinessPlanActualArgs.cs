namespace IZI.DA.Application.Dto.Args.BusinessPlan.Actual;

public class SaveBusinessPlanActualArgs
{
    public Guid? Id { get; set; }
    public List<Guid> BusinessPlanIds { get; set; }
    public Guid BusinessPlanTemplateId { get; set; }
    public string? Name { get; set; }
    public string? Note { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<BusinessPlanActualDetailArgs> BusinessPlanActualDetails { get; set; }
}