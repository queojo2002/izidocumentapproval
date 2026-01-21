using IZI.DA.Application.Dto.Args.CashFlow;
using IZI.DA.Application.Dto.DTOs.CashFlow;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface ICashFlowTemplateRepository : IRepository<CashFlowTemplateDTO>
{
    public Task<TemplateApi<CashFlowTemplateDetailDTO>> GetListCashFlowTemplateDetailByCashFlowTemplateId(Guid cashFlowTemplateId);
    public Task<TemplateApi<CashFlowTemplateDetailDTO>> UpSertCashFlowTemplate(CashFlowTemplateArgs args, Guid userId, string fullName);
    public Task<TemplateApi<CashFlowTemplateDetailDTO>> DeleteCashFlowTemplateDetailById(Guid id, Guid userId, string fullName);
    public Task<TemplateApi<CashFlowTemplateDTO>> DeleteCashFlowTemplate(Guid id, Guid userId, string fullName);
    public Task<TemplateApi<CashFlowTemplateDetailDTO>> SetDefaultCashFlowTemplate(Guid id, Guid userId, string fullName);
    public Task<TemplateApi<CashFlowTemplateDetailDTO>> UpSertFormulaCurrentYear(CashFlowTemplateDetailArgsV2 args, Guid userId, string fullName);
    public Task<TemplateApi<CashFlowTemplateDetailDTO>> UpSertFormulaPreviousYear(CashFlowTemplateDetailArgsV2 args, Guid userId, string fullName);
    public Task<TemplateApi<CashFlowTemplateDetailDTO>> GetFormulaCurrentYearByCashFlowTemplateDetailId(Guid id);
    public Task<TemplateApi<CashFlowTemplateDetailDTO>> GetFormulaPreviousYearByCashFlowTemplateDetailId(Guid id);
    public Task<TemplateApi<CashFlowTemplateDTO>> CloneCashFlowTemplate(Guid id, Guid userId, string fullName);

}

