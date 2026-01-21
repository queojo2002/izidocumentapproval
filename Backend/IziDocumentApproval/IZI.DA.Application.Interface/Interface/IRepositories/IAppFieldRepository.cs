using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IAppFieldRepository : IRepository<AppFieldDTO>
{
    public Task<TemplateApi<AppFieldDTO>> GetByAppIdAsync(Guid appId);
    public Task<TemplateApi<AppFieldDTO>> GetByIdCategoryAsync(Guid idCategory);
    public Task<TemplateApi<AppFieldCustom>> GetCustomAppFieldByAppIdAsync(Guid appId);
    public Task<TemplateApi<AppFieldCustom>> GetAppFieldByAppCode(string? appCode, Guid idUserCurrent, int typeGet);
    public Task<TemplateApi<AppFieldCustom>> GetAppFieldByAppCodeHistory(string? appCode, Guid idUserCurrent);
    public Task<bool> IsCalculableFieldAsync(string key);
    public Task<TemplateApi<ProvinceWithWardsDTO>> GetAllProvincesWithWardsAsync();
    public Task<TemplateApi<AppFieldCustom>> GetDataInApp(Guid appId);
    public Task<TemplateApi<AppFieldDTO>> GetAllAppFieldByCategoryIdAsync(Guid categoryId);

}

