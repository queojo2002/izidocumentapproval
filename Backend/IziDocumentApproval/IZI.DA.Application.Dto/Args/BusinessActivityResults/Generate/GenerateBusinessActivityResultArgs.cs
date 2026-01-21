using IZI.DA.Application.Dto.DTOs.Custom;
using System.ComponentModel.DataAnnotations;

namespace IZI.DA.Application.Dto.Args.BusinessActivityResults.Generate;
public class GenerateBusinessActivityResultArgs
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }  // Tên báo cáo
    public string? Type { get; set; }  // Loại filter: Năm, 6 tháng, quý, tháng, ngày
    public int? Year { get; set; }  // Chọn năm
    public string? SixMonths { get; set; }  // Chọn 6 tháng đầu hoặc cuối
    public string? SelectedQuarter { get; set; }  // Chọn quý
    public int? StartMonth { get; set; }  // Tháng bắt đầu
    public int? EndMonth { get; set; }  // Tháng kết thúc
    public DateTime? StartDate { get; set; }  // Ngày bắt đầu
    public DateTime? EndDate { get; set; }  // Ngày kết thúc
    [Required]
    public Guid BusinessActivityResultTemplateId { get; set; }
    public Guid? CompanyId { get; set; }  // ID công ty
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
