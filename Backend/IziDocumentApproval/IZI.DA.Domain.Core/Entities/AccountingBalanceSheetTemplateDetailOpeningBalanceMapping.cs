namespace IZI.DA.Domain.Core.Entities;

public partial class AccountingBalanceSheetTemplateDetailOpeningBalanceMapping
{
    public Guid Id { get; set; }

    public Guid AccountingBalanceSheetTemplateDetailId { get; set; }

    public Guid ReportFormulaId { get; set; }

    public bool IsDefault { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual AccountingBalanceSheetTemplateDetail? AccountingBalanceSheetTemplateDetail { get; set; } = null!;

    public virtual ReportFormula? ReportFormula { get; set; } = null!;
}
