using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IUserRoleRepository 
{
    Task<TemplateApi<UserRoleDTO>> InsertListUserRole(List<Guid> idRole, Guid idUser, Guid idUserCurrent, string fullName);
    Task<TemplateApi<UserRoleDTO>> GetByIdRole(Guid idRole);

}