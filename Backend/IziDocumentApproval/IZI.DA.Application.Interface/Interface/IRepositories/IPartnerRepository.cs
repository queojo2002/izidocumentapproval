using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IPartnerRepository : IRepository<PartnerDTO>
{
    Task<TemplateApi<PartnerDTO>> GetAllPartnerByDocumentIdAsync(int pageNumber, int pageSize, Guid documentId);
}

