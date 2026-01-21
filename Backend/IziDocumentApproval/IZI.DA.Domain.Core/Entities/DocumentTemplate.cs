namespace IZI.DA.Domain.Core.Entities;

public class DocumentTemplate
{
    public Guid Id { get; set; }

    public int? Type { get; set; }

    public Guid? RegistryId { get; set; }

    public Guid? DocumentTypeId { get; set; }

    public Guid? SecurityLevelId { get; set; }

    public Guid? UrgencyLevelId { get; set; }

    public int? BanBo { get; set; }

    public int? PageCount { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual CategoryDetail? DocumentType { get; set; }

    public virtual CategoryDetail? Registry { get; set; }

    public virtual CategoryDetail? SecurityLevel { get; set; }

    public virtual CategoryDetail? UrgencyLevel { get; set; }
}
