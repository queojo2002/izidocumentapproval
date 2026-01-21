using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IGeneralJournalsDraftMappingRepository : IRepository<GeneralJournalsDraftMappingDTO>
    {
        public Task<TemplateApi<GeneralJournalsDraftMappingDTO>> GetLinkMappingByGeneralJournalsDraft(Guid appDataLinkConfigId, Guid appFieldTargetId);
        public Task<TemplateApi<GeneralJournalsDraftMappingDTO>> GetByAppId(Guid appId);
    }
}
