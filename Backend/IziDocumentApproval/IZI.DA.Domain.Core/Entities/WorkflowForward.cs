namespace IZI.DA.Domain.Core.Entities
{
    public class WorkflowForward
    {
        public Guid Id { get; set; }

        public Guid WorkflowStepId { get; set; }

        public Guid WorkFlowInstanceId { get; set; }

        public Guid ForwardUserId { get; set; }
        public Guid RequestUserId { get; set; }

        public string? Opinion { get; set; }

        public string? OpinionStatus { get; set; }

        public DateTimeOffset CreatedDate { get; set; }

        public DateTimeOffset? CommentedDate { get; set; }
    }
}
