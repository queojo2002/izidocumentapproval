using IZI.DA.Application.Dto.DTOs.Formula;

namespace IZI.DA.Application.Dto.DTOs.CashFlow;

public partial class CashFlowTemplateDetailPreviousYearBalanceMappingDTO
{
    public Guid Id { get; set; }

    public Guid CashFlowTemplateDetailId { get; set; }

    public Guid ReportFormulaId { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
    public int? ReportType => ReportFormula?.ReportType;
    public int? Index => ReportFormula?.Index;
    public string? Operator => ReportFormula?.Operator;
    public Guid? FormulaId => ReportFormula?.FormulaId;
    public string? FormulaName => ReportFormula?.FormulaName;
    public string? Description => ReportFormula?.Description;
    public Guid? FinanceAccountId => ReportFormula?.FinanceAccountId;
    public string? FinanceAccountName => ReportFormula?.ContraAccountName;
    public string? FinanceContraAccountNo => ReportFormula?.ContraAccountNo;
    public Guid? ContraAccountId => ReportFormula?.ContraAccountId;
    public string? ContraAccountName => ReportFormula?.ContraAccountName;
    public string? FinanceGroupAccountNo => ReportFormula?.FinanceGroupAccountNo;
    public string? ContraGroupAccountNo => ReportFormula?.ContraGroupAccountNo;
    public virtual ReportFormulaDTO ReportFormula { get; set; } = null!;
}
