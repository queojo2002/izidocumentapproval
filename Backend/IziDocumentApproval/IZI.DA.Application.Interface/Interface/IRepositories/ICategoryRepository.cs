using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;
public interface ICategoryRepository : IRepository<CategoryDTO>
{
    Task<TemplateApi<CategoryDTO>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
    Task<TemplateApi<CategoryDTO>> ActiveListCategory(List<Guid> idsCategory, Guid idUserCurrent, string fullName);
}
