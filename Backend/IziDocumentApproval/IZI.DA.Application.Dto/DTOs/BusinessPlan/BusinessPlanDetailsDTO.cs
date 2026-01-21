using IZI.DA.Application.Dto.DTOs.Formula;
using Newtonsoft.Json;

namespace IZI.DA.Application.Dto.DTOs.BusinessPlan;

public partial class BusinessPlanDetailsDTO
{
    public Guid Id { get; set; }

    public Guid BusinessPlanId { get; set; }

    public Guid? BusinessPlanTemplateDetailId { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }
    public int Index { get; set; }

    public Guid? KhId { get; set; }

    public Guid? UomId { get; set; }

    public Guid? VatRateId { get; set; }

    public bool IsTitle { get; set; }

    public bool IsUseKh { get; set; }

    public bool IsSumChild { get; set; }

    public decimal? TotalGeneralJournal { get; set; }

    public decimal? Total { get; set; }

    public double? Average { get; set; }

    public string? Description { get; set; }

    public bool? IsDefault { get; set; }

    public decimal? Sddk { get; set; }

    public decimal? TotalPlan { get; set; }

    public bool IsInternalFormula { get; set; }
    public string? InternalFormula { get; set; }
    public string? ModifyLineIdsStr { get; set; }
    public Guid[]? ModifyLineIds
    {
        get;
        set;
    }
    // public Guid[]? ModifyLineIds => !string.IsNullOrEmpty(ModifyLineIdsStr) ? JsonConvert.DeserializeObject<Guid[]>(ModifyLineIdsStr) : [];

    public DateTimeOffset? Created { get; set; }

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
    public virtual ICollection<BusinessPlanDetailMonthlyValuesDTO> BusinessPlanDetailMonthlyValues { get; set; } = new List<BusinessPlanDetailMonthlyValuesDTO>();
}