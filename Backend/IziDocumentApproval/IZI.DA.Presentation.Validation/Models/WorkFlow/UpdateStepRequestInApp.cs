namespace IZI.DA.Presentation.Validation.Models.WorkFlow;

public class UpdateStepRequestInApp
{
    public Guid IdWorkFlowInstance { get; set; }
    public bool IsTerminated { get; set; }
    public bool IsRequestToChange { get; set; }
    public bool IsAssignment { get; set; }
    public string Message { get; set; } = String.Empty;
}