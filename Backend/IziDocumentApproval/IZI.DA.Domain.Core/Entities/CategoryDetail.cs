namespace IZI.DA.Domain.Core.Entities;

public class CategoryDetail
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public bool? IsDeleted { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<DocumentsIncomingText> DocumentRegistries { get; set; } = new List<DocumentsIncomingText>();

    public virtual ICollection<DocumentTemplate> DocumentTemplateDocumentTypes { get; set; } = new List<DocumentTemplate>();

    public virtual ICollection<DocumentTemplate> DocumentTemplateRegistries { get; set; } = new List<DocumentTemplate>();

    public virtual ICollection<DocumentTemplate> DocumentTemplateSecurityLevels { get; set; } = new List<DocumentTemplate>();

    public virtual ICollection<DocumentTemplate> DocumentTemplateUrgencyLevels { get; set; } = new List<DocumentTemplate>();

    public virtual ICollection<DocumentsIncomingText> DocumentUrgencyLevels { get; set; } = new List<DocumentsIncomingText>();

    public virtual ICollection<TaskManagement> TaskManagements { get; set; } = new List<TaskManagement>();
}
