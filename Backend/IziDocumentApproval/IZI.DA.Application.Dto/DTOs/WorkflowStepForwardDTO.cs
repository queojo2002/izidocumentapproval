namespace IZI.DA.Application.Dto.DTOs
{
    public class WorkflowStepForwardDTO
    {
        public Guid? WorkflowStepId { get; set; }
        public string WorkflowStepName { get; set; } = null!;
        public int StepOrder { get; set; }

        public List<WorkflowOpinionDTO> Opinions { get; set; } = new();
    }

    public class WorkflowOpinionDTO
    {
        public Guid Id { get; set; }
        public Guid ForwardUserId { get; set; }
        public Guid RequestUserId { get; set; }
        public string ForwardUserName { get; set; } = null!;
        public string? Opinion { get; set; }
        public string OpinionStatus { get; set; } = null!;
        public DateTimeOffset? CreatedDate { get; set; }
        public DateTimeOffset? CommentedDate { get; set; }
    }
}
