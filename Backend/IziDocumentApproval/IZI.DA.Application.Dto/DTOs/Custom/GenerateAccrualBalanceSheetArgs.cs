namespace IZI.DA.Application.Dto.DTOs.Custom;

public class GenerateAccrualBalanceSheetArgs
{
    public string Type { get; set; }  // Loại filter: Năm, 6 tháng, quý, tháng, ngày
    public int? Year { get; set; }  // Chọn năm
    public string? SixMonths { get; set; }  // Chọn 6 tháng đầu hoặc cuối
    public string? SelectedQuarter { get; set; }  // Chọn quý
    public int? StartMonth { get; set; }  // Tháng bắt đầu
    public int? EndMonth { get; set; }  // Tháng kết thúc
    public DateTime? StartDate { get; set; }  // Ngày bắt đầu
    public DateTime? EndDate { get; set; }  // Ngày kết thúc
    public string? Name { get; set; }
    public Guid CompanyId { get; set; }
    public Guid AccountingBalanceSheetTemplateId { get; set; }

    // Phương thức kiểm tra valid
    public bool IsValid()
    {
        switch (Type)
        {
            case FilterType.Year:
                return Year.HasValue;
            case FilterType.SixMonths:
                return Year.HasValue && !string.IsNullOrEmpty(SixMonths);
            case FilterType.Quarter:
                return Year.HasValue && !string.IsNullOrEmpty(SelectedQuarter);
            case FilterType.Month:
                return Year.HasValue && StartMonth.HasValue && EndMonth.HasValue && StartMonth <= EndMonth;
            case FilterType.Day:
                return StartDate.HasValue && EndDate.HasValue && StartDate <= EndDate;
            default:
                return false;
        }
    }
}

public static class FilterType
{
    public const string Year = "year";
    public const string SixMonths = "sixMonths";
    public const string Quarter = "quarter";
    public const string Month = "month";
    public const string Day = "day";
}

public static class HalfYear
{
    public const string FirstHalf = "firstHalf";
    public const string SecondHalf = "secondHalf";
}

public static class Quarter
{
    public const string Q1 = "q1";
    public const string Q2 = "q2";
    public const string Q3 = "q3";
    public const string Q4 = "q4";
}

