using IZI.DA.Application.Dto.DTOs.Formula;
using Newtonsoft.Json;

namespace IZI.DA.Application.Dto.DTOs.BusinessPlan;


public partial class BusinessPlanTemplateDetailsDTO
{
    public Guid Id { get; set; }

    public Guid BusinessPlanTemplateId { get; set; }

    public int Index { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }
    public bool IsUseKh { get; set; }

    public Guid? KhId { get; set; }

    public Guid? UomId { get; set; }

    public Guid? VatRateId { get; set; }

    public bool? IsTitle { get; set; }

    public bool IsInternalFormula { get; set; }

    public string? InternalFormula { get; set; }
    public string? ModifyLineIdsStr { get; set; }
    public Guid[]? ModifyLineIds { get; set; }

    public DateTimeOffset? Created { get; set; }

    public bool? IsDefault { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public List<ReportFormulaDTOV2> InternalFormulaDTO =>
        string.IsNullOrEmpty(InternalFormula)
            ? new List<ReportFormulaDTOV2>()
            : JsonConvert.DeserializeObject<List<ReportFormulaDTOV2>>(InternalFormula)
                .OrderBy(x => x.Index)
                .ToList();
}

public partial class BusinessPlanTemplateDetailInternalDTO
{
    public Guid Id { get; set; }

    public Guid BusinessPlanTemplateId { get; set; }
    public string? Name { get; set; }

    public int Index { get; set; }
    public string? IndexCode { get; set; }
    public string? FullFormula => string.IsNullOrEmpty(IndexCode) ? Name : $"{IndexCode}. {Name}";
}