namespace IZI.DA.Application.Dto.Args;

public class AccountingBalanceSheetTemplateDetailArgs
{
    public Guid? Id { get; set; }

    public Guid AccountingBalanceSheetTemplateId { get; set; }

    public string? MaSo { get; set; }

    public int Index { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }

    public bool IsInternalFormula { get; set; }

    public string? ExplanationDetailName { get; set; }
}

