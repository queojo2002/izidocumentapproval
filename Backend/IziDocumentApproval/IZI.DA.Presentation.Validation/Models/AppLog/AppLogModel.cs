namespace IZI.DA.Presentation.Validation.Models.AppLog;

public class AppLogModel
{
    public Guid Id { get; set; }
    public Guid? AppId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? Action { get; set; }
    public string? UserName { get; set; }
    public string? Description { get; set; }
    public Guid? UserId { get; set; }
}

