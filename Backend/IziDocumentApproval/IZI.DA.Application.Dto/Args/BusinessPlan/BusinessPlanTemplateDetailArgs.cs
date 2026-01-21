using System.ComponentModel.DataAnnotations;

namespace IZI.DA.Application.Dto.Args.BusinessPlan;

public partial class BusinessPlanTemplateDetailArgs
{
    public Guid? Id { get; set; }

    public Guid? BusinessPlanTemplateId { get; set; }

    public int Index { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }

    public Guid? KhId { get; set; }

    public Guid? UomId { get; set; }

    public Guid? VatRateId { get; set; }

    public bool IsTitle { get; set; }

    public bool IsUseKh { get; set; }
}

public partial class BusinessPlanTemplateDetailArgsV2
{
    public Guid? Id { get; set; }
    public string? InternalFormula { get; set; }
    [Required]
    public List<ReportFormulaArgs> Details { get; set; } = new List<ReportFormulaArgs>();
}