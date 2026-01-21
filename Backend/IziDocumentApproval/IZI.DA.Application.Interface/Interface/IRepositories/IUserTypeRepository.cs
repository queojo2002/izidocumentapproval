using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IUserTypeRepository : IRepository<UserTypeDTO>
{
    Task<UserTypeDTO> GetTypeUser(string typeCode);
    Task<UserTypeDTO> GetUserType(Guid id);
    Task<TemplateApi<UserTypeDTO>> GetUserTypeByUnitId(Guid unitId, int pageNumber, int pageSize);

}