using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IGeneralJournalsDraftrRepository : IRepository<GeneralJournalsDraftDTO>
    {
        public Task<TemplateApi<KHMasterDataDTO>> GetAllKHMasterDatasAsync(int pageNumber, int pageSize);
        public Task<TemplateApi<FinancialAccountsDTO>> GetAllFinancialAccountsAsync(int pageNumber, int pageSize);
        public Task<TemplateApi<GeneralJournalTypeDTO>> GetAllGeneralJournalTypeAsync(int pageNumber, int pageSize);
        public Task<TemplateApi<ObjectMasterDTO>> GetAllObjectMasterAsync(int pageNumber, int pageSize);
        public Task<TemplateApi<GeneralJournalsDraftDTO>> InsertMappingData(Guid idGeneralJournalsDraft, Guid idUserCurrent, string fullName);
        public Task<TemplateApi<GeneralJournalsDraftDTO>> UpdateByTableNewAsync(GeneralJournalsDraftDTO model, Guid idUserCurrent, string fullName);
        public Task<TemplateApi<GeneralJournalsDraftDTO>> GetByByIdTableNew(Guid idTableNew);
        Task<TemplateApi<GeneralJournalsDraftDTO>> InsertAndUpdateAsync(GeneralJournalsDraftRequestAdd model, Guid idUserCurrent, string fullName);
    }
}
