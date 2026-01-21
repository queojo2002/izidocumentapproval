using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;
namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IGeneralInformationRepository : IRepository<GeneralInformationDTO>
    {
        Task<TemplateApi<GeneralInformationDTO>> GetByIdAsync();
    }
}
