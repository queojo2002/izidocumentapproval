using IZI.DA.Application.Dto.DTOs.Formula;

namespace IZI.DA.Application.Dto.DTOs.BusinessActivityResults;

public partial class BusinessActivityResultTemplateDetailClosingBalanceMappingDTO
{
    public Guid Id { get; set; }

    public Guid BusinessActivityResultTemplateDetailId { get; set; }

    public Guid ReportFormulaId { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
    public int? ReportType => ReportFormula != null ? ReportFormula.ReportType : ReportType;
    public int? Index => ReportFormula != null ? ReportFormula.Index : null;
    public string? Operator => ReportFormula != null ? ReportFormula.Operator : null;
    public Guid? FormulaId => ReportFormula != null ? ReportFormula.FormulaId : null;
    public string? FormulaName => ReportFormula != null ? ReportFormula.FormulaName : null;
    public string? Description => ReportFormula != null ? ReportFormula.Description : null;
    public Guid? FinanceAccountId => ReportFormula != null ? ReportFormula.FinanceAccountId : null;
    public string? FinanceAccountNo => ReportFormula != null ? ReportFormula.FinanceAccountNo : null;
    public string? FinanceAccountName => ReportFormula != null ? ReportFormula.ContraAccountName : null;
    public Guid? ContraAccountId => ReportFormula != null ? ReportFormula.ContraAccountId : null;
    public string? ContraAccountNo => ReportFormula != null ? ReportFormula.ContraAccountNo : null;
    public string? ContraAccountName => ReportFormula != null ? ReportFormula.ContraAccountName : null;
    public virtual ReportFormulaDTO ReportFormula { get; set; } = null!;
    public string? FinanceGroupAccountNo => ReportFormula?.FinanceGroupAccountNo;
    public string? ContraGroupAccountNo => ReportFormula?.ContraGroupAccountNo;
}
