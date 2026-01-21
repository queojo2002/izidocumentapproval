using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IAppFieldSectionRepository : IRepository<AppFieldSectionDTO>
{
    Task<List<AppFieldSectionDTO>> GetSectionsByAppIdAsync(Guid appId);
    Task<List<AppFieldDTO>> GetFieldsBySectionIdAsync(Guid sectionId);
    Task<List<AppFieldSectionWithFieldsDTO>> GetSectionsWithFieldsByAppIdAsync(Guid appId);


    // Duc Fix
    public Task<TemplateApi<AppFieldSectionDTO>> GetAllByAppId(Guid appId);
}

