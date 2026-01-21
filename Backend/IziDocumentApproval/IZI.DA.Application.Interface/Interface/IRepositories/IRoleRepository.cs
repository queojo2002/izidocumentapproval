using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IRoleRepository : IRepository<RoleDTO>
{
    #region ===[ CRUD TABLE ROLE ]=============================================================

    Task<IEnumerable<InformationRoleOfUser>> GetRoleByIdUser(Guid idUser);
    Task<RoleDTO> GetUserRole(string roleType);
    Task<RoleDTO> GetUserRoleById(Guid idRole);
    Task<List<RoleDTO>> GetAllRole();
    Task<TemplateApi<RoleDTO>> InsertRoleAndNavigationRole(RoleDTO RoleDTO, List<Guid> idNavigationRole, Guid idUserCurrent, string fullName);
    Task<TemplateApi<RoleDTO>> UpdateRoleAndNavigationRole(RoleDTO RoleDTO, List<Guid> idNavigationRole, Guid idUserCurrent, string fullName);
    Task<TemplateApi<RoleDTO>> DeleteRoleAndNavigationRole(List<Guid> roleIds, Guid idUserCurrent, string fullName);
    Task<TemplateApi<RoleAndNavigation>> GetRoleAndNavigation(Guid roleId);

    #endregion
}