namespace IZI.DA.Presentation.Validation.Models.WorkFlow;

public class UpdateStepRequestToHiredMode
{
    public Guid ItemId { get; set; }
    public Guid? UserIdApprove { get; set; }
    public bool IsTerminated { get; set; }
    public bool IsRequestToChange { get; set; }
    public bool IsAssignment { get; set; }
    public string Message { get; set; } = String.Empty;
    public Guid AppId { get; set; }
}