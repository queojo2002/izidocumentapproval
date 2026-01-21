namespace IZI.DA.Domain.Core.Entities;

public class BusinessActivityResultTemplate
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

    public virtual ICollection<BusinessActivityResultTemplateDetail> BusinessActivityResultTemplateDetails { get; set; } = new List<BusinessActivityResultTemplateDetail>();

    public virtual ICollection<BusinessActivityResult> BusinessActivityResults { get; set; } = new List<BusinessActivityResult>();
}
