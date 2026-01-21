using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Dto.DTOs;

public class DocumentsIncomingTextDTO
{
    public Guid Id { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? ContactInformation { get; set; }
    public Guid? RegistryId { get; set; }
    public Guid? SecurityLevelId { get; set; }
    public Guid? UrgencyLevelId { get; set; }
    public Guid? DocumentTypeId { get; set; }
    public string? Name { get; set; }
    public string? Status { get; set; }
    public string? ArrivalNumber { get; set; }
    public DateTimeOffset? DurationDate { get; set; }
    public DateTimeOffset? ArrivalDate { get; set; }
    public Guid? SendingDepartmentId { get; set; }
    public string? SendingDepartmentCode { get; set; }
    public string? SendingDepartmentName { get; set; }
    public string? SendingOtherDepartment { get; set; }
    public DateTimeOffset? DocumentDate { get; set; }
    public int? BanBo { get; set; }
    public int? PageCount { get; set; }
    public string? Description { get; set; }
    public Guid? ProfileId { get; set; }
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
    public List<Guid>? ListUserDocumentForwarding { get; set; }
    public List<Guid>? ListUserHandle { get; set; }
    public List<Guid>? ListPartNer { get; set; }
    public DateTimeOffset? ProcessingTime { get; set; }
    public List<string>? ListImportanceAndUrgency { get; set; }
    public string? ImportanceAndUrgency { get; set; }
    public string? ProcessingResults { get; set; }
    public string? FormOfReceipt { get; set; }
    public Guid? IdWorkflowTemplate { get; set; }
    public WorkflowDocumentInstancesDTO? WorkflowDocumentInstances { get; set; }

}
