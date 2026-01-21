using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IUserRepository : IRepository<UserDTO>
{
    #region ===[ CRUD TABLE USER ]=============================================================

    Task<TemplateApi<UserAndRole>> GetUserAndRole(Guid idUser);
    Task<TemplateApi<UserDTO>> UserByIdInternal(Guid id);
    Task<TemplateApi<UserDTO>> InsertUser(UserDTO newUser, Guid idUserCurrent, string fullName, string password, string salt);

    Task<TemplateApi<UserDTO>> GetListUserByIdUnit(Guid idUnit, int pageNumber, int pageSize);

    Task<TemplateApi<UserDTO>> GetListUserByIdUnitParentAndChildren(Guid idUnit, int pageNumber, int pageSize);
    #endregion

    #region ===[ LOGIN AND REGISTER ACCOUNT ]=============================================================

    Task<TemplateApi<UserDTO>> UserByEmail(string email);
    Task<TemplateApi<UserDTO>> UserByUserName(string userName);
    Task<TemplateApi<UserDTO>> ActiveUserByCode(string email, string code);
    Task<TemplateApi<UserDTO>> UpdateActiveCode(string code, string email);
    Task<TemplateApi<UserDTO>> UpdatePassword(string email, string newPassword, string salt);

    Task<TemplateApi<UserDTO>> HideByList(List<Guid> ids, bool isLock, Guid idUserCurrent, string fullName);


    #endregion
}


