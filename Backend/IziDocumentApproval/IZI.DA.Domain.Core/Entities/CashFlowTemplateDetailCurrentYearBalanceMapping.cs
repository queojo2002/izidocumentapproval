namespace IZI.DA.Domain.Core.Entities;


public class CashFlowTemplateDetailCurrentYearBalanceMapping
{
    public Guid Id { get; set; }

    public Guid CashFlowTemplateDetailId { get; set; }

    public Guid ReportFormulaId { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual CashFlowTemplateDetail CashFlowTemplateDetail { get; set; } = null!;

    public virtual ReportFormula ReportFormula { get; set; } = null!;
}
