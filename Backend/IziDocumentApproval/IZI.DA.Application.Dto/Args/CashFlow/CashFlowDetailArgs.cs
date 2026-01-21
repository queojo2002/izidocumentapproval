namespace IZI.DA.Application.Dto.Args.CashFlow;

public partial class CashFlowDetailArgs
{
    public Guid Id { get; set; }

    public Guid CashFlowId { get; set; }

    public Guid? CashFlowTemplateDetailId { get; set; }
    public string? IndexCode { get; set; }
    public bool IsBold { get; set; }
    public decimal? CurrentYearBalance { get; set; }
    public decimal? PreviousYearBalance { get; set; }
    public int Index { get; set; }

    public string? IndexName { get; set; }
    public string? Name { get; set; }
    public string? MaSo { get; set; }
    public string? ExplanationDetailName { get; set; }

    public Guid? ExplanationDetailId { get; set; }

    public string? FormulaJson { get; set; }

    public bool IsInternalFormula { get; set; }
}
