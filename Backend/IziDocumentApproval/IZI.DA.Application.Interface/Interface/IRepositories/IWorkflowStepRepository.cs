using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;

namespace DPD.HumanResources.Interface.Interfaces;

public interface IWorkflowStepRepository : IRepository<WorkflowStepDTO>
{
    Task<TemplateApi<WorkflowStepDTO>> GetAllByIdTemplate(int pageNumber, int pageSize, Guid idTemplate);
    Task<TemplateApi<WorkflowStepDTO>> UpdateOrderAsync(List<WorkflowStepDTO> models, Guid idUserCurrent, string fullName);
}