using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;


public interface IAppLogRepository : IRepository<AppLogDTO>
{
    Task<TemplateApi<AppLogDTO>> GetAllAsync(int pageNumber, int pageSize);
    Task<TemplateApi<AppLogDTO>> GetAppLogByAppId(Guid id);
    Task<TemplateApi<AppLogDTO>> GetAppLogByItemId(Guid itemId);
}

