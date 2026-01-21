using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IUnitRepository : IRepository<UnitDTO>
{
    #region ===[ CRUD TABLE UNIT ]==================================================
    Task<TemplateApi<UnitDTO>> GetAllUnitByIdParent(Guid idUnitParent, int pageNumber, int pageSize);
    Task<TemplateApi<UnitDTO>> HideByList(List<Guid> ids, bool isHide, Guid idUserCurrent, string fullName);
    Task<TemplateApi<UnitDTO>> GetByIdUnit(Guid unitId);
    Task<UnitDTO> GetUnitByUnitCode(string unitCode);
    Task<TemplateApi<UnitDTO>> InsertUserByIdUnit(List<Guid> ids, Guid idUnit, Guid idUserCurrent, string fullName);
    Task<TemplateApi<UnitDTO>> DeleteUserByIdUnit(List<Guid> ids, Guid idUnit, Guid idUserCurrent, string fullName);


    #endregion
}
