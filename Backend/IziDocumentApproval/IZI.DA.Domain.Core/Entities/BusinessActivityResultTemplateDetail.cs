namespace IZI.DA.Domain.Core.Entities;

public partial class BusinessActivityResultTemplateDetail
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

    public virtual BusinessActivityResultTemplate BusinessActivityResultTemplate { get; set; } = null!;

    public virtual ICollection<BusinessActivityResultTemplateDetailClosingBalanceMapping> BusinessActivityResultTemplateDetailClosingBalanceMappings { get; set; } = new List<BusinessActivityResultTemplateDetailClosingBalanceMapping>();

    public virtual ICollection<BusinessActivityResultTemplateDetailOpeningBalanceMapping> BusinessActivityResultTemplateDetailOpeningBalanceMappings { get; set; } = new List<BusinessActivityResultTemplateDetailOpeningBalanceMapping>();
}
