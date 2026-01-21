namespace IZI.DA.Application.Dto.Args.BusinessPlan.Actual;

public partial class BusinessPlanActualDetailArgs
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
    public Guid[]? ModifyLineIds { get; set; }
    public virtual ICollection<BusinessPlanActualDetailMonthlyValueArgs> BusinessPlanActualDetailMonthlyValues { get; set; } = new List<BusinessPlanActualDetailMonthlyValueArgs>();
}
