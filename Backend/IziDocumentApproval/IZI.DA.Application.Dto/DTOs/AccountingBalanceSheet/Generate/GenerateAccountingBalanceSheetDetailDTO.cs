namespace IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet.Generate;

public class GenerateAccountingBalanceSheetDetailDTO
{
    public Guid Id { get; set; }

    public Guid? AccountingBalanceSheetTemplateDetailId { get; set; }

    public Guid AccountingBalanceSheetId { get; set; }

    public string? Type { get; set; }

    public string? MaSo { get; set; }

    public string? IndexCode { get; set; }

    public decimal? OpeningBalance { get; set; }

    public decimal? ClosingBalances { get; set; }

    public int? Index { get; set; }

    public string? IndexName { get; set; }

    public string? Name { get; set; }

    public Guid? ExplanationDetailId { get; set; }

    public string? FormulaJson { get; set; }

    public string? ExplanationDetailName { get; set; }
}

