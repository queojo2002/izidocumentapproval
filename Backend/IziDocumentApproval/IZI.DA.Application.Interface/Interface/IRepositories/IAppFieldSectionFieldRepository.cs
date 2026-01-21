using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IAppFieldSectionFieldRepository : IRepository<AppFieldSectionFieldDTO>
{
    Task<TemplateApi<AppFieldSectionFieldDTO>> UpdateFieldsInSectionAsync(Guid appFieldSectionId, List<Guid> fieldIds);
    Task<TemplateApi<AppFieldSectionFieldDTO>> UpdateSort(Guid appFieldSectionId, int sort);
    Task<TemplateApi<AppFieldSectionFieldDTO>> RemoveFieldsInSectionAsync(Guid appFieldSectionId, List<Guid> fieldIds);
    Task<TemplateApi<AppFieldSectionFieldDTO>> GetAllByAppFieldSectionId(Guid appFieldSectionId);
    Task<TemplateApi<AppFieldDTO>> GetAllAppFieldSectionFieldUsed(Guid appFieldSectionId);
    Task<TemplateApi<AppFieldDTO>> GetAllAppFieldSectionFieldUnused(Guid appId);
    Task<TemplateApi<AppFieldDTO>> GetAllAppFieldSectionFieldByAppId(Guid appId);

}

