namespace IZI.DA.Application.Dto.DTOs.BusinessActivityResults;

public partial class BusinessActivityResultDetailDTO
{
    public Guid Id { get; set; }

    public Guid BusinessActivityResultId { get; set; }

    public Guid? BusinessActivityResultTemplateDetailId { get; set; }

    public string? IndexCode { get; set; }

    public decimal? OpeningBalance { get; set; }

    public decimal? ClosingBalances { get; set; }

    public int Index { get; set; }

    public string? IndexName { get; set; }

    public string? Name { get; set; }

    public string? MaSo { get; set; }

    public string? ExplanationDetailName { get; set; }

    public Guid? ExplanationDetailId { get; set; }

    public string? FormulaJson { get; set; }

    public bool IsInternalFormula { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual BusinessActivityResultDTO BusinessActivityResult { get; set; } = null!;
}
