using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IGeneralJournalRepository : IRepository<GeneralJournalDTO>
{
    Task<TemplateApi<GeneralJournalDTO>> InsertAndUpdateAsync(GeneralJournalsRequestAdd model, Guid idUserCurrent, string fullName);
    Task<TemplateApi<GeneralJournalDetailDTO>> GetListGeneralJournalDetails(int pageNumber, int pageSize);
    Task<TemplateApi<GeneralJournalDetailDTO>> GetGeneralJournalDetailsById(Guid id);
}

