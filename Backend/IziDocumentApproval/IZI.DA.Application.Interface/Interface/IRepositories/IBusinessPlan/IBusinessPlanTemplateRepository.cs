using IZI.DA.Application.Dto.Args.BusinessPlan;
using IZI.DA.Application.Dto.DTOs.BusinessPlan;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories.IBusinessPlan;

public interface IBusinessPlanTemplateRepository : IRepository<BusinessPlanTemplateDTO>
{
    public Task<TemplateApi<BusinessPlanTemplateDTO>> UpSertBusinessPlanTemplate(BusinessPlanTemplateArgs args, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<BusinessPlanTemplateDTO>> CloneBusinessPlanTemplate(Guid id, Guid idUserCurrent, string fullName);
    public Task<TemplateApi<BusinessPlanTemplateDTO>> DeleteBusinessPlanTemplate(Guid id, Guid userId, string fullName);
    public Task<TemplateApi<BusinessPlanTemplateDTO>> SetDefaultBusinessPlanTemplate(Guid id, Guid userId, string fullName);

}

