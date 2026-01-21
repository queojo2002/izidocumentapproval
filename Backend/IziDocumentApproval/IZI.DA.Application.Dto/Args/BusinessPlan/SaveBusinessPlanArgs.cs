using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Dto.Args.BusinessPlan;
public class SaveBusinessPlanArgs
{
    public Guid? Id { get; set; }
    public Guid BusinessPlanTemplateId { get; set; }
    public string? Name { get; set; }
    public string? Note { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<BusinessPlanDetail> BusinessPlanDetails { get; set; } = new List<BusinessPlanDetail>();
}