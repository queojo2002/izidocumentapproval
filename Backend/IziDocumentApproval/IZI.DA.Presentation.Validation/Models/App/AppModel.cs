namespace IZI.DA.Presentation.Validation.Models.App;

public class AppModel
{
    public Guid Id { get; set; }
    public string? AppCode { get; set; }
    public string? AppName { get; set; }
    public string? Prefix { get; set; }
    public string? Description { get; set; }
    public short Status { get; set; }
    public bool HasAttachment { get; set; }
    public bool HasWorkflowConfig { get; set; }
    public bool IsAllowSelectDataWhenLinked { get; set; }
    public bool IsAllowAddFileWhenInWorkflow { get; set; }
    public short Type { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool? IsDeleted { get; set; }
    public bool? IsDuplicate { get; set; }
    public bool? IsMapping { get; set; }
}

