using IZI.DA.Application.Dto.Args.BusinessActivityResults;
using IZI.DA.Application.Dto.DTOs.BusinessActivityResults;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IBusinessActivityResultTemplateRepository : IRepository<BusinessActivityResultTemplateDTO>
{
    public Task<TemplateApi<BusinessActivityResultTemplateDTO>> DeleteBusinessActivityResultTemplate(Guid id, Guid userId, string fullName);
    public Task<TemplateApi<BusinessActivityResultTemplateDTO>> CloneBusinessActivityResultTemplate(Guid id, Guid userId, string fullName);

    public Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> GetListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateId(Guid businessActivityResultTemplateId);
    public Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> UpSertBusinessActivityResultTemplate(BusinessActivityResultTemplateArgs args, Guid userId, string fullName);
    public Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> DeleteBusinessActivityResultTemplateDetailById(Guid id, Guid userId, string fullName);
    public Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> SetDefaultBusinessActivityResultTemplate(Guid id, Guid userId, string fullName);
    public Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> UpSertFormulaOpeningBalance(BusinessActivityResultTemplateDetailArgsV2 args, Guid userId, string fullName);
    public Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> UpSertFormulaClosingBalance(BusinessActivityResultTemplateDetailArgsV2 args, Guid userId, string fullName);
    public Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> GetFormulaOpeningBalanceByBusinessActivityResultTemplateDetailId(Guid id);
    public Task<TemplateApi<BusinessActivityResultTemplateDetailDTO>> GetFormulaClosingBalanceByBusinessActivityResultTemplateDetailId(Guid id);
}

