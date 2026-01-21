namespace IZI.DA.Domain.Core.Entities;

public class CashFlowTemplate
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Note { get; set; }

    public bool IsDefault { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual ICollection<CashFlowTemplateDetail> CashFlowTemplateDetails { get; set; } = new List<CashFlowTemplateDetail>();

    public virtual ICollection<CashFlow> CashFlows { get; set; } = new List<CashFlow>();
}
