using IZI.DA.Application.Dto.Args;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IAccountingBalanceSheetRepository : IRepository<AccountingBalanceSheetDTO>
{
    public Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> GetListAccountingBalanceSheetTemplate(int pageNumber, int pageSize);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> GetAccountingBalanceSheetTemplateById(Guid id);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> GetListAccountingBalanceSheetTemplateDetails(Guid accountingBalanceSheetTemplateId);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> DeleteAccountingBalanceSheetTemplateByDetailId(Guid id);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> GetListAccountingBalanceSheetTemplateDetailByType(Guid accountingBalanceSheetTemplateId, string type);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> GetFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailId(Guid accountingBalanceSheetTemplateDetailId);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> GetFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailId(Guid accountingBalanceSheetTemplateDetailId);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> UpSertFormulaOpeningBalance(AccountingBalanceSheetTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> UpSertFormulaClosingBalance(AccountingBalanceSheetTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> UpSertAccountingBalanceSheetTemplate(AccountingBalanceSheetTemplateArgs args, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<ArrayResultDTO>> GenerateAccountingBalanceSheet(GenerateAccountingBalanceSheetArgs args, Guid idUserCurrent, string fullName);
    public Task<byte[]> ExportAccountingBalanceSheet(Guid id, string TEMPLATE_PATH);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> CloneAccountingBalanceSheetTemplate(Guid id, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> SetDefaultAccountBalanceSheetTemplate(Guid id, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> DeleteAccountingBalanceSheetTemplate(Guid id, Guid idUserCurrent, string fullName);
    public Task<Dictionary<string, dynamic>> GetAccountingBalanceSheetData(DateTime fromDate, DateTime toDate, Guid idUserCurrent, Guid? departmentId = null);

}
