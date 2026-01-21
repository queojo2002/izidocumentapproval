using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface INavigationRepository : IRepository<NavigationDTO>
{
    Task<TemplateApi<NavigationAndChild>> GetNavigationByIdUser(Guid idUser, int pageNumber, int pageSize);
    Task<TemplateApi<NavigationDTO>> GetAllByIdParent(Guid id);
    Task<TemplateApi<MappingMenuDTO>> GetListMappingMenuByUserAsync(Guid idUserCurrent, string fullName);
    Task<TemplateApi<MappingMenuDTO>> GetListAllMappingMenuByUserAsync();
}