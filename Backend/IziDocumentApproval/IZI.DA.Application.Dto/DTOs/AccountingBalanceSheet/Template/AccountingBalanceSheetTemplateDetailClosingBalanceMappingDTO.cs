using IZI.DA.Application.Dto.DTOs.Formula;

namespace IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet.Template;

public partial class AccountingBalanceSheetTemplateDetailClosingBalanceMappingDTO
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

    public int? ReportType
    {
        get
        {
            return ReportFormula != null ? ReportFormula.ReportType : ReportType;
        }
        set
        {

        }
    }

    public int? Index
    {
        get
        {
            return ReportFormula != null ? ReportFormula.Index : null;
        }
    }

    public string? Operator
    {
        get
        {
            return ReportFormula != null ? ReportFormula.Operator : null;
        }
    }

    public Guid? FormulaId
    {
        get
        {
            return ReportFormula != null ? ReportFormula.FormulaId : null;
        }
    }

    public string? FormulaName
    {
        get
        {
            return ReportFormula != null ? ReportFormula.FormulaName : null;
        }
    }

    public string? Description
    {
        get
        {
            return ReportFormula != null ? ReportFormula.Description : null;
        }
    }

    public Guid? FinanceAccountId
    {
        get
        {
            return ReportFormula != null ? ReportFormula.FinanceAccountId : null;
        }
    }

    public string? FinanceAccountNo
    {
        get
        {
            return ReportFormula != null ? ReportFormula.FinanceAccountNo : null;
        }
    }

    public string? FinanceAccountName
    {
        get
        {
            return ReportFormula != null ? ReportFormula.ContraAccountName : null;
        }
    }

    public Guid? ContraAccountId
    {
        get
        {
            return ReportFormula != null ? ReportFormula.ContraAccountId : null;
        }
    }

    public string? ContraAccountNo
    {
        get
        {
            return ReportFormula != null ? ReportFormula.ContraAccountNo : null;
        }
    }

    public string? ContraAccountName
    {
        get
        {
            return ReportFormula != null ? ReportFormula.ContraAccountName : null;
        }
    }

    /*public virtual AccountingBalanceSheetTemplateDetailDTO AccountingBalanceSheetTemplateDetail { get; set; } = null!;*/

    public virtual ReportFormulaDTO ReportFormula { get; set; } = null!;
}
