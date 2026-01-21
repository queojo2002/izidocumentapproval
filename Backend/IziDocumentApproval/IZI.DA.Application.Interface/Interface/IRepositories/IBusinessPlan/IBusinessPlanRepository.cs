using IZI.DA.Application.Dto.Args.BusinessPlan;
using IZI.DA.Application.Dto.DTOs.BusinessPlan;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories.IBusinessPlan;

public interface IBusinessPlanRepository : IRepository<BusinessPlanDTO>
{
    public Task<TemplateApi<BusinessPlanDetailsDTO>> GenerateBusinessPlan(GenerateBusinessPlanArgs args, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<BusinessPlanDTO>> SaveBusinessPlan(SaveBusinessPlanArgs args, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<BusinessPlanDTO>> LockBusinessPlan(Guid id, Guid idUserCurrent, string fullName);

}

