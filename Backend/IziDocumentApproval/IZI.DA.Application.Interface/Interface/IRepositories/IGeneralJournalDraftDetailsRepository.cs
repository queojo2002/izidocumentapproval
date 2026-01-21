using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IGeneralJournalDraftDetailsRepository : IRepository<GeneralJournalDraftDetailsDTO>
{
    Task<TemplateApi<GeneralJournalDraftDetailsDTO>> GetByIdGeneralJournalId(Guid generalJournalId);
    public Task<TemplateApi<GeneralJournalDraftDetailsDTO>> UpdateByGeneralJournalIdAsync(GeneralJournalDraftDetailsDTO model, Guid idUserCurrent, string fullName);
}

