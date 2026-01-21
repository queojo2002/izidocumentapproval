using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;
public interface IMenuAppRepository : IRepository<MenuAppDTO>
{
    Task<TemplateApi<AppCustomDTO>> GetAppIdByUrl(string url, Guid idUserCurrent, string fullName);
}


