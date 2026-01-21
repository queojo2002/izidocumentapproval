namespace IZI.DA.Application.Dto.Args.BusinessPlan;
public partial class BusinessPlanDetailArgs
{
    public Guid? Id { get; set; }

    public Guid BusinessPlanId { get; set; }

    public Guid? BusinessPlanTemplateDetailId { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; init; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }

    public int Index { get; set; }

    public double? Average { get; set; }

    public Guid? KhId { get; set; }

    public Guid? UomId { get; set; }

    public Guid? VatRateId { get; set; }

    public bool IsTitle { get; set; }

    public bool IsUseKh { get; set; }

    public bool IsSumChild { get; set; }

    public decimal? TotalGeneralJournal { get; set; }

    public decimal? Total { get; set; }

    public string? Description { get; set; }

    public decimal? Sddk { get; set; }
    public string? internalFormula { get; set; }
    public Guid[]? ModifyLineIds { get; set; }
    public virtual ICollection<BusinessPlanDetailMonthlyValueArgs> BusinessPlanDetailMonthlyValues { get; set; } = new List<BusinessPlanDetailMonthlyValueArgs>();
}
