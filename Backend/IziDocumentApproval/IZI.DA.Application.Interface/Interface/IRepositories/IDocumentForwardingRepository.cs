using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IDocumentForwardingRepository : IRepository<DocumentForwardingDTO>
{
    Task<List<Guid>> GetAllListUserAllowAsync(Guid userId);
    Task<TemplateApi<DocumentForwardingDTO>> GetAllByDocumentIdAsync(int pageNumber, int pageSize, Guid documentId);
}

