using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Dto.DTOs
{
    public class DocumentDraftDTO
    {
        public Guid Id { get; set; }
        public int Type { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Name { get; set; }
        public DateTimeOffset? IssueDate { get; set; }
        public DateTimeOffset? ExpectedDate { get; set; }
        public Guid? RegistryId { get; set; }
        public string? Status { get; set; }
        public Guid? DocumentTypeId { get; set; }
        public string? ArrivalNumber { get; set; }
        public DateTimeOffset? ArrivalDate { get; set; }
        public bool? IsDirect { get; set; }
        public bool? IsEmail { get; set; }
        public bool? IsFax { get; set; }
        public bool? IsPostOffice { get; set; }
        public string? SentBy { get; set; }
        public Guid? SendingDepartmentId { get; set; }
        public string? SendingDepartmentCode { get; set; }
        public string? SendingDepartmentName { get; set; }
        public string? SendingOtherDepartment { get; set; }
        public DateTimeOffset? DocumentDate { get; set; }
        public Guid? SecurityLevelId { get; set; }
        public Guid? UrgencyLevelId { get; set; }
        public int? BanBo { get; set; }
        public int? PageCount { get; set; }
        public string? Description { get; set; }
        public Guid? ProfileId { get; set; }
        public Guid? CreateFromDocumentId { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTimeOffset? Created { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? CreatedById { get; set; }
        public Guid? ModifiedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public string? CreatedByFullName { get; set; }
        public string? ModifiedByFullName { get; set; }
        public List<Guid>? ReceivingDepartments { get; set; }
        public List<Guid>? AttachmentFileIds { get; set; }
        public List<DocumentAttachmentMapping>? DocumentAttachmentMapping { get; set; }
        public Guid? RequestedUserIds { get; set; }
        public Guid? IdWorkflowTemplate { get; set; }
        public Guid? ApproverId { get; set; }
        public WorkflowInstances? WorkflowInstances { get; set; }
        public WorkflowStep? CurrentWorkflowStep { get; set; }
        public List<WorkflowHistory>? WorkflowHistories { get; set; }
        public int WorkflowStepCount { get; set; }
    }
}
