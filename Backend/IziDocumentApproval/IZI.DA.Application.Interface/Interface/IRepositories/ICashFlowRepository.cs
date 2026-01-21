using IZI.DA.Application.Dto.Args.CashFlow.Generate;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.CashFlow;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface ICashFlowRepository : IRepository<CashFlowDTO>
{
    public Task<TemplateApi<ArrayResultDTO>> GenerateCashFlow(GenerateCashFlowArgs args, Guid idUserCurrent, string nameUserCurrent);

    public Task<byte[]> ExportCashFlow(Guid id, string TEMPLATE_PATH);

    public Task<Dictionary<string, dynamic>> GetCashFlowData(DateTime fromDate, DateTime toDate, Guid idUserCurrent, Guid? departmentId = null);

}

