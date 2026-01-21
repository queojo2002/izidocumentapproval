using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;
public interface ICategoryItemRepository : IRepository<CategoryItemDTO>
{
    Task<TemplateApi<CategoryItemDTO>> GetByCategoryIdAsync(Guid categoryId, int pageNumber, int pageSize);
    Task<TemplateApi<CategoryItemDTO>> RemoveListByAppAsync(List<Guid> ids,string appCode, Guid idUserCurrent, string fullName);
}
