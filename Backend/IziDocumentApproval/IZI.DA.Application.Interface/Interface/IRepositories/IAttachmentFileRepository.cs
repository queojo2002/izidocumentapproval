using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IAttachmentFileRepository : IRepository<AttachmentFileDTO>
{
    Task<TemplateApi<AttachmentFileDTO>> GetByFileNameAsync(string fileName);
    Task<TemplateApi<AttachmentFileDTO>> RemoveListByIdAsync(Guid ids, Guid idUserCurrent, string fullName);
    Task<TemplateApi<AttachmentFileDTO>> UpdateListByFileNameAsync(string fileName, Guid documentId, Guid attachmentId, Guid idUserCurrent);
}

