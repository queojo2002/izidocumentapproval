using IZI.DA.Domain.Kernel.Constans;

namespace IZI.DA.Application.Dto.Args;

public class ReportFormulaArgs
{
    public Guid? AccountingBalanceSheetTemplateDetailId { get; set; }
    public Guid? Id { get; set; }
    public CONST.FINANCIAL_REPORT_TYPE? ReportType { get; set; }
    public int? Index { get; set; }
    public string Operator { get; set; } = null!;
    public Guid FormulaId { get; set; } // Internal thì Id của AccountingBalanceSheetTemplateDetail
    public string? FormulaName { get; set; }
    public string? Description { get; set; }
    public Guid? FinanceAccountId { get; set; }
    public Guid? ContraAccountId { get; set; }
    public string? FinanceGroupAccountNo { get; set; }
    public string? ContraGroupAccountNo { get; set; }
}

