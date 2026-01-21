using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IFieldOptionRepository : IRepository<FieldOptionDTO>
    {
        Task<TemplateApi<List<FieldOptionDTO>>> GetByIdField(Guid idField);
    }
}
