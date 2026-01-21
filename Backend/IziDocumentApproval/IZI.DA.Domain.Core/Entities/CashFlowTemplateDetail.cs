namespace IZI.DA.Domain.Core.Entities;

public class CashFlowTemplateDetail
{
    public Guid Id { get; set; }

    public Guid CashFlowTemplateId { get; set; }

    public int Index { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? MaSo { get; set; }

    public string? ExplanationDetailName { get; set; }

    public decimal? CurrentYearBalance { get; set; }

    public decimal? PreviousYearBalance { get; set; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }

    public bool IsInternalFormula { get; set; }

    public string? InternalFormulaCurrentYearBalances { get; set; }

    public string? InternalFormulaPreviousYearBalances { get; set; }

    public bool IsNegative { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual CashFlowTemplate CashFlowTemplate { get; set; } = null!;

    public virtual ICollection<CashFlowTemplateDetailCurrentYearBalanceMapping> CashFlowTemplateDetailCurrentYearBalanceMappings { get; set; } = new List<CashFlowTemplateDetailCurrentYearBalanceMapping>();

    public virtual ICollection<CashFlowTemplateDetailPreviousYearBalanceMapping> CashFlowTemplateDetailPreviousYearBalanceMappings { get; set; } = new List<CashFlowTemplateDetailPreviousYearBalanceMapping>();
}
