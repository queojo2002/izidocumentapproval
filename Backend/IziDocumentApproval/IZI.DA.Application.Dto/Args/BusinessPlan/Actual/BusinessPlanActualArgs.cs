namespace IZI.DA.Application.Dto.Args.BusinessPlan.Actual;

public partial class BusinessPlanActualArgs
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public DateTimeOffset FromDate { get; set; }
    public DateTimeOffset ToDate { get; set; }
    public string Name { get; set; } = null!;
    public string Note { get; set; }
}
