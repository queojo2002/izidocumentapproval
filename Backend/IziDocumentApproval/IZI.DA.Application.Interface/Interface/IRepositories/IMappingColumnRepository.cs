using IZI.DA.Application.Dto.DTOs;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IMappingColumnRepository : IRepository<MappingColumnDTO>
    {
        public Task<List<MappingColumnDTO>> GetByAllByAppId(Guid AppId);

    }
}
