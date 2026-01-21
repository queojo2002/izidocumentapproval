using IZI.DA.Domain.Kernel.Constans;

namespace IZI.DA.Application.Dto.DTOs.Formula;

public class FormulaDTO
{
    public Guid? Id { get; set; }

    public string Name { get; set; } = null!;

    public CONST.FINANCIAL_REPORT_TYPE ReportType { get; set; }

    public string? Description { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }
}

