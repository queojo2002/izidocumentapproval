namespace IZI.DA.Application.Dto.Args.BusinessActivityResults;

public partial class BusinessActivityResultTemplateDetailOpeningBalanceMappingArgs
{
    public Guid? Id { get; set; }

    public Guid BusinessActivityResultTemplateDetailId { get; set; }

    public Guid ReportFormulaId { get; set; }
}
