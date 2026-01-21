namespace IZI.DA.Application.Dto.DTOs.Custom;

public class ValidApproversDTO
{
    public WorkflowStepDTO WorkflowStep { get; set; }
    public List<UserDTO> Users { get; set; }
    public bool IsLastStep { get; set; }
    public int TypeApprover { get; set; }
}

