using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IReceivingDepartmentDocumentRepository : IRepository<ReceivingDepartmentDocumentDTO>
{
    Task<TemplateApi<ReceivingDepartmentDocumentDTO>> RemoveByIdAsync(Guid ids, Guid idUserCurrent, string fullName);
    Task<TemplateApi<DocumentAttachmentMappingDTO>> RemoveDocumentAttachmentMapping(Guid ids, Guid idUserCurrent, string fullName);
    Task<TemplateApi<AttachmentFileDTO>> RemoveByIdAttachmentFile(Guid ids, Guid idUserCurrent, string fullName);
    Task<TemplateApi<ReceivingDepartmentDocumentDTO>> GetByIdDocumentAsync(Guid idDocument, int pageNumber, int pageSize);
    Task<TemplateApi<AttachmentFileDTO>> GetAttachmentFileByIdDocumentAsync(Guid idDocument, int pageNumber, int pageSize);
    Task<TemplateApi<AttachmentFileDTO>> InsertAttachmentFileAsync(AttachmentFileDTO model, Guid idUserCurrent, string fullName);
    Task<TemplateApi<DocumentAttachmentMappingDTO>> InsertDocumentAttachmentMappingAsync(DocumentAttachmentMappingDTO model, Guid idUserCurrent, string fullName);
    Task<TemplateApi<DocumentTemplateDataDTO>> GetByIdAttachmentFileAsync(Guid id);
}

