using IZI.DA.Application.Dto.Args.BusinessPlan.Actual;
using IZI.DA.Application.Dto.DTOs.BusinessPlan.Actual;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories.IBusinessPlan;

public interface IBusinessPlanActualRepository : IRepository<BusinessPlanActualDTO>
{
    public Task<TemplateApi<BusinessPlanActualDTO>> GenerateBusinessPlanActual(GenerateBusinessPlanActualArgs args, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<BusinessPlanActualDTO>> SaveBusinessPlanActual(SaveBusinessPlanActualArgs args, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<BusinessPlanActualDTO>> LockBusinessPlanActual(Guid id, Guid idUserCurrent, string fullName);
}

