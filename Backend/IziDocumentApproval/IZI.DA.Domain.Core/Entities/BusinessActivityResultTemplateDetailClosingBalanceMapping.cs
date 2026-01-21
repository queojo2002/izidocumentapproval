namespace IZI.DA.Domain.Core.Entities;

public partial class BusinessActivityResultTemplateDetailClosingBalanceMapping
{
    public Guid Id { get; set; }

    public Guid BusinessActivityResultTemplateDetailId { get; set; }

    public Guid ReportFormulaId { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual BusinessActivityResultTemplateDetail BusinessActivityResultTemplateDetail { get; set; } = null!;

    public virtual ReportFormula ReportFormula { get; set; } = null!;
}
