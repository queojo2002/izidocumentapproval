using IZI.DA.Application.Dto.Args.BusinessPlan;
using IZI.DA.Application.Dto.DTOs.BusinessPlan;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories.IBusinessPlan;

public interface IBusinessPlanTemplateDetailsRepository : IRepository<BusinessPlanTemplateDetailsDTO>
{
    public Task<TemplateApi<BusinessPlanTemplateDetailsDTO>> UpSertFormula(BusinessPlanTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName);
}

