using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IAppDataLinkMappingRepository : IRepository<AppDataLinkMappingDTO>
{
    public Task<TemplateApi<AppDataLinkMappingDTO>> GetLinkMappingByConfigAndTarget(Guid appDataLinkConfigId, Guid appFieldTargetId);
    public Task<TemplateApi<AppDataLinkMappingDTO>> DeleteByConfigAndSource(Guid appDataLinkConfigId, Guid appFieldSourceId);

}

