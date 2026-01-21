using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IMenuRepository : IRepository<MenuDTO>
{
    Task<TemplateApi<MenuDTO>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
    Task<TemplateApi<MenuDTO>> GetAllMenuParentAsync(int pageNumber, int pageSize, string? searchTerm);
    Task<TemplateApi<MenuDTO>> GetMenuNoIsParenAsync(Guid id);
    Task<TemplateApi<MenuDTO>> GetMenuByAppIdAsync(Guid id);
    Task<TemplateApi<MenuDTO>> GetListMenuHaveAppAsync(int pageNumber, int pageSize, string? searchTerm);
    Task<TemplateApi<MenuDTO>> ActiveListMenu(List<Guid> idsApp, Guid idUserCurrent, string fullName);
    Task<TemplateApi<MenuDTO>> GetListMenuByUserAsync(Guid idUserCurrent, string fullName);
    Task<TemplateApi<MenuDTO>> InsertPermissions(MenuPermissions menuPermissions, Guid idUserCurrent, string nameUserCurrent);
    Task<TemplateApi<MenuPermissions>> GetListRolePermissionByMenuId(Guid menuId);
    Task<TemplateApi<MenuPermissions>> GetListUnitPermissionByMenuId(Guid menuId);
    Task<TemplateApi<MenuPermissions>> GetListUserPermissionByMenuId(Guid menuId);
    Task<TemplateApi<MenuDTO>> InsertMenuCustom(MenuAddRequestDTO menuAddData, Guid idUserCurrent, string fullName);
    Task<TemplateApi<MenuDTO>> SortMenu(List<MenuDTO> models, Guid idUserCurrent, string fullName);
    Task<TemplateApi<MappingMenuDTO>> SortMappingMenu(List<MappingMenuDTO> models, Guid idUserCurrent, string fullName);
    Task<TemplateApi<MappingMenuDTO>> GetMappingMenuByIdAsync(Guid id);
    Task<TemplateApi<MappingMenuDTO>> UpdateMappingMenuAsync(MappingMenuDTO model, Guid idUserCurrent, string fullName);
}
