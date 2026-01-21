namespace IZI.DA.Domain.Core.Entities;

public class CashFlow
{
    public Guid Id { get; set; }

    public Guid? CashFlowTemplateId { get; set; }

    public string? ReferenceNumber { get; set; }

    public int? Year { get; set; }

    public string? Filter { get; set; }

    public Guid CompanyId { get; set; }

    public string? Name { get; set; }

    public bool? IsDeleted { get; set; }
    public string? Status { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
    public string? FileName { get; set; }

    public virtual ICollection<CashFlowDetail> CashFlowDetails { get; set; } = new List<CashFlowDetail>();

    public virtual CashFlowTemplate? CashFlowTemplate { get; set; }

    public virtual Unit Company { get; set; } = null!;
}
