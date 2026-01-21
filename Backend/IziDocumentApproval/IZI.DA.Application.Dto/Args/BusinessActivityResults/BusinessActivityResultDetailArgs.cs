namespace IZI.DA.Application.Dto.Args.BusinessActivityResults;

public partial class BusinessActivityResultDetailArgs
{
    public Guid? Id { get; set; }

    public Guid BusinessActivityResultId { get; set; }

    public Guid? BusinessActivityResultTemplateDetailId { get; set; }
    public string? IndexCode { get; set; }
    public decimal? OpeningBalance { get; set; }
    public decimal? ClosingBalances { get; set; }
    public bool IsBold { get; set; }
    public int Index { get; set; }

    public string? IndexName { get; set; }
    public string? Name { get; set; }
    public string? MaSo { get; set; }
    public string? ExplanationDetailName { get; set; }

    public Guid? ExplanationDetailId { get; set; }

    public string? FormulaJson { get; set; }

    public bool IsInternalFormula { get; set; }
}
