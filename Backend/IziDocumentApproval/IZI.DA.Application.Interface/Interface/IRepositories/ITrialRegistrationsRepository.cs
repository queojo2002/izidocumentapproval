using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface ITrialRegistrationsRepository : IRepository<TrialRegistrationsDTO>
{
    public Task<TemplateApi<TrialRegistrationsDTO>> UpdateByIdAsync(Guid id, Guid idUserCurrent, string fullName);
}

