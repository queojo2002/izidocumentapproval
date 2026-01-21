using IZI.DA.Application.Dto.Args;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IGeneralJournalDetailRepository : IRepository<GeneralJournalDetailDTO>
{
    public Task<TemplateApi<GeneralJournalDetailDTO>> GetByIdGeneralJournalId(Guid generalJournalId);
    public Task<TemplateApi<GeneralJournalDetailDTO>> UpdateByGeneralJournalIdAsync(GeneralJournalDetailDTO model, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<GeneralJournalDetailDTO>> SearchAsync(GeneralJournalDetailSearchArgs args);
    public Task<TemplateApi<GeneralJournalDetailDTO>> InsertListAsync(List<GeneralJournalDetailDTO> datas, User user);

}

