namespace IZI.DA.Domain.Core.Entities;

public class ReportFormula
{
    public Guid Id { get; set; }

    public Guid? ItemId { get; set; }

    public string? ItemType { get; set; }

    public int ReportType { get; set; }

    public int? Index { get; set; }

    public string Operator { get; set; } = null!;

    public Guid FormulaId { get; set; }

    public string FormulaName { get; set; } = null!;

    public string? Description { get; set; }

    public Guid? FinanceAccountId { get; set; }

    public string? FinanceAccountNo { get; set; }

    public string? FinanceAccountName { get; set; }

    public Guid? ContraAccountId { get; set; }

    public string? ContraAccountNo { get; set; }

    public string? ContraAccountName { get; set; }

    public string? FinanceGroupAccountNo { get; set; }

    public string? ContraGroupAccountNo { get; set; }

    public bool IsDefault { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
    public Guid? AccountingBalanceSheetTemplateDetailId { get; set; }

    public virtual ICollection<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>? AccountingBalanceSheetTemplateDetailClosingBalanceMappings { get; set; } = new List<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>();

    public virtual ICollection<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>? AccountingBalanceSheetTemplateDetailOpeningBalanceMappings { get; set; } = new List<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>();

    public virtual ICollection<BusinessActivityResultTemplateDetailClosingBalanceMapping>? BusinessActivityResultTemplateDetailClosingBalanceMappings { get; set; } = new List<BusinessActivityResultTemplateDetailClosingBalanceMapping>();

    public virtual ICollection<BusinessActivityResultTemplateDetailOpeningBalanceMapping>? BusinessActivityResultTemplateDetailOpeningBalanceMappings { get; set; } = new List<BusinessActivityResultTemplateDetailOpeningBalanceMapping>();

    public virtual ICollection<CashFlowTemplateDetailCurrentYearBalanceMapping>? CashFlowTemplateDetailCurrentYearBalanceMappings { get; set; } = new List<CashFlowTemplateDetailCurrentYearBalanceMapping>();

    public virtual ICollection<CashFlowTemplateDetailPreviousYearBalanceMapping>? CashFlowTemplateDetailPreviousYearBalanceMappings { get; set; } = new List<CashFlowTemplateDetailPreviousYearBalanceMapping>();

    public virtual FinancialAccount? ContraAccount { get; set; }

    public virtual FinancialAccount? FinanceAccount { get; set; }

    public virtual Formula Formula { get; set; } = null!;
}
