namespace IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet;

public class AccountingBalanceSheetTemplateDetailInternalFormulas
{
    public Guid Id { get; set; }

    public Guid AccountingBalanceSheetTemplateId { get; set; }

    public string? Type { get; set; }

    public int Index { get; set; }
    public string? IndexCode { get; set; }
    public string? Name { get; set; }
    public string? FullFormula => string.IsNullOrEmpty(IndexCode)
        ? $"{Name} ({GetTypeName(Type)})"
        : $"{IndexCode}. {Name} ({GetTypeName(Type)})";

    private static string GetTypeName(string? type)
    {
        return type switch
        {
            "TAI_SAN" => "Tài sản",
            "NGUON_VON" => "Nguồn vốn",
            "CHI_TIEU" => "Chỉ tiêu",
            _ => "Không xác định"
        };
    }
}


