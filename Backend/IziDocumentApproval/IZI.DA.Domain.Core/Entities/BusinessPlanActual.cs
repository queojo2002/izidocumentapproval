namespace IZI.DA.Domain.Core.Entities;

public partial class BusinessPlanActual
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }
    public Guid BusinessPlanTemplateId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public string Name { get; set; } = null!;
    public string ReferenceNumber { get; set; } = null!;

    public string? Note { get; set; }

    public bool IsBlocked { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual ICollection<BusinessPlanActualDetail> BusinessPlanActualDetails { get; set; } = new List<BusinessPlanActualDetail>();

    public virtual ICollection<BusinessPlanActualMapping> BusinessPlanActualMappings { get; set; } = new List<BusinessPlanActualMapping>();
}
