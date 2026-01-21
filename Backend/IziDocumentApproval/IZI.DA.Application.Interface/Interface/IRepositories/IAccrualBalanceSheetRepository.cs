using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IAccrualBalanceSheetRepository : IRepository<AccrualBalanceSheetDTO>
{
    public Task<TemplateApi<AccrualBalanceSheetDTO>> GenerateAccrualBalanceSheet(DateTime fromDate, DateTime toDate, Guid? departmentId = null);
    public Task<Dictionary<string, dynamic>> GetAccrualBalanceSheetExportData(List<string> accountNos, DateTime fromDate, DateTime toDate, Guid idUserCurrent, Guid? departmentId = null);
    public (DateTime Start, DateTime End) GetCurrentRange(string jsonInput);
    public Task<Dictionary<string, dynamic>> ExportAccrualBalanceSheet(Guid id, List<string> accountNos, string TEMPLATE_PATH, Guid idUserCurrent);
}

