namespace IZI.DA.Application.Dto.DTOs.Formula;
public class ReportFormulaDTO
{
    public Guid? AccountingBalanceSheetTemplateDetailId { get; set; }
    public Guid? Id { get; set; }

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
}


public class ReportFormulaDTOV2
{
    public Guid Id { get; set; }
    public int? Index { get; set; }
    public string? Operator { get; set; }
    public Guid FormulaId { get; set; }
    public string? FormulaName { get; set; }
}
