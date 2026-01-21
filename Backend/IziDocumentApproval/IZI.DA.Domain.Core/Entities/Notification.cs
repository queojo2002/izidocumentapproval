namespace IZI.DA.Domain.Core.Entities;

public class Notification
{
    public Guid Id { get; set; }
    public Guid? AppId { get; set; }
    public Guid? ItemId { get; set; }
    public Guid? DocumentIncomingTextId { get; set; }
    public Guid? DocumentInternalTextId { get; set; }
    public Guid? DocumentOutgoingTextId { get; set; }
    public Guid? TaskManagementId { get; set; }
    public Guid? WorkflowInstanceId { get; set; }
    public Guid? WorkflowDocumentInstanceId { get; set; }
    public Guid UserId { get; set; }
    public string? Title { get; set; }
    public string? MainContent { get; set; }
    public Guid SenderId { get; set; }
    public string? Url { get; set; }
    public bool IsRead { get; set; }
    public int? Status { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? ReadDate { get; set; }
}

