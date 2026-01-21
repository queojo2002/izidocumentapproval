namespace IZI.DA.Application.Dto.DTOs
{
    public class WorkflowDocumentHistoryDTO
    {
        public Guid Id { get; set; }
        public Guid CurrentStepId { get; set; }
        public Guid WorkFlowInstanceId { get; set; }
        public Guid? UserAssignmentId { get; set; }
        public Guid UserId { get; set; }
        public string? TypeDocument { get; set; }
        public string? Action { get; set; }
        public string? Note { get; set; }
        public string? Message { get; set; }
        public int Round { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsTerminated { get; set; }
        public bool IsRequestToChange { get; set; }
        public bool IsAssignment { get; set; }
        public DateTimeOffset Created { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid CreatedById { get; set; }
        public Guid? ModifiedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public string? CreatedByFullName { get; set; }
        public string? ModifiedByFullName { get; set; }
    }
}
