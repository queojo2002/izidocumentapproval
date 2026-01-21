namespace IZI.DA.Application.Dto.Args;

public class AccountingBalanceSheetTemplateDetailArgsV2
{
    public Guid? Id { get; set; }
    public bool IsInternalFormula { get; set; } = false;
    public List<ReportFormulaArgs> Details { get; set; } = new List<ReportFormulaArgs>();
}

