using System.ComponentModel.DataAnnotations;

namespace IZI.DA.Application.Dto.Args.BusinessActivityResults;

public partial class BusinessActivityResultTemplateDetailArgs
{
    public Guid Id { get; set; }

    public Guid BusinessActivityResultTemplateId { get; set; }

    public int Index { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? MaSo { get; set; }
    public string? ExplanationDetailName { get; set; }

    public decimal? OpeningBalance { get; set; }

    public decimal? ClosingBalances { get; set; }
    public string? PartOf { get; set; }
    public bool IsBold { get; set; }

    public bool IsInternalFormula { get; set; }

    public string? InternalFormulaClosingBalances { get; set; }

    public string? InternalFormulaOpeningBalances { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual ICollection<BusinessActivityResultTemplateDetailClosingBalanceMappingArgs>? BusinessActivityResultTemplateDetailClosingBalanceMappings { get; set; } = new List<BusinessActivityResultTemplateDetailClosingBalanceMappingArgs>();

    public virtual ICollection<BusinessActivityResultTemplateDetailOpeningBalanceMappingArgs>? BusinessActivityResultTemplateDetailOpeningBalanceMappings { get; set; } = new List<BusinessActivityResultTemplateDetailOpeningBalanceMappingArgs>();
}

public class BusinessActivityResultTemplateDetailArgsV2
{
    public Guid? Id { get; set; }
    public bool IsInternalFormula { get; set; } = false;
    public bool IsOpeningBalance { get; set; } = false;
    [Required]
    public List<ReportFormulaArgs> Details { get; set; } = new List<ReportFormulaArgs>();
}
