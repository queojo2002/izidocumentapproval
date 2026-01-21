using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IFinancialAccountRepository : IRepository<FinancialAccountDTO>
{
    Task<TemplateApi<FinancialAccountDTO>> GetAllFinancialAccountByIdParent(Guid idUnitParent, int pageNumber, int pageSize);
    Task<TemplateApi<FinancialAccountDTO>> GetOrCreateAccountAsync(string accountNo, Guid idUserCurrent, string fullName);
    Task<TemplateApi<FinancialAccountDTO>> GetListFinancialAccountleaf(int pageNumber, int pageSize);
}

