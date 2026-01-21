namespace IZI.DA.Presentation.Validation.Models.DocumentForwarding;

public class DocumentForwardingModel
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public Guid FromUserId { get; set; }
    public Guid ToUserId { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
    public int? Type { get; set; }
}

