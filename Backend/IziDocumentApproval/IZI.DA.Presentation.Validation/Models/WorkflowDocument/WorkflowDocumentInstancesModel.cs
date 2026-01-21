namespace IZI.DA.Presentation.Validation.Models.WorkflowDocument
{
    public class WorkflowDocumentInstancesModel
    {
        public Guid Id { get; set; }
        public Guid CurrentStepId { get; set; }
        public Guid TemplateId { get; set; }
        public Guid ItemId { get; set; }
        public Guid? UserId { get; set; }
        public string? TypeDocument { get; set; }
        public string? InstancesName { get; set; }
        public string? InstancesCode { get; set; }
        public string? Message { get; set; }
        public int Round { get; set; }
        public int? Status { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsTerminated { get; set; }
        public bool IsRequestToChange { get; set; }
        public bool IsAssignment { get; set; }
        public DateTime? ApprovalDate { get; set; }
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
