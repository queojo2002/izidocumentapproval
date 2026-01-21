using IZI.DA.Application.Dto.DTOs.Formula;
using Newtonsoft.Json;

namespace IZI.DA.Application.Dto.DTOs.BusinessPlan.Actual;

public partial class BusinessPlanActualDetailsDTO
{
    public Guid Id { get; set; }

    public Guid BusinessPlanActualId { get; set; }

    public Guid? BusinessPlanTemplateDetailId { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }

    public bool IsInternalFormula { get; set; }
    public string? InternalFormula { get; set; }
    public int Index { get; set; }

    public Guid? KhId { get; set; }

    public Guid? UomId { get; set; }

    public Guid? VatRateId { get; set; }

    public bool? IsDefault { get; set; }

    public bool IsTitle { get; set; }

    public bool IsUseKh { get; set; }

    public decimal? Total { get; set; }

    public decimal? TotalGeneralJournal { get; set; }

    public double? Average { get; set; }

    public string? Description { get; set; }

    public decimal? Sddk { get; set; }

    public decimal? TotalPlan { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
    public Guid[] ModifyLineIds { get; set; }

    public virtual BusinessPlanActualDTO? BusinessPlanActualDto { get; set; } = null!;
    public List<ReportFormulaDTOV2> InternalFormulaDTO =>
        string.IsNullOrEmpty(InternalFormula)
            ? new List<ReportFormulaDTOV2>()
            : JsonConvert.DeserializeObject<List<ReportFormulaDTOV2>>(InternalFormula)
                .OrderBy(x => x.Index)
                .ToList();
    public virtual ICollection<BusinessPlanActualDetailMonthlyValuesDTO> BusinessPlanActualDetailMonthlyValues { get; set; } = new List<BusinessPlanActualDetailMonthlyValuesDTO>();
}
