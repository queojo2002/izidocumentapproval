
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace DPD.HumanResources.Interface.Interfaces;

public interface IWorkFlowHistoryRepository
{
    Task<TemplateApi<WorkflowHistoryDTO>> GetWorkFlowHistoryByIdInstance(Guid idWorkFLowInstance, int pageNumber, int pageSize);
    Task<TemplateApi<WorkflowHistoryDTO>> GetWorkFlowHistory(Guid idTableNew, int pageNumber, int pageSize);
    Task<TemplateApi<WorkflowHistoryStepDTO>> GetWorkFlowHistoryStepByIdInstance(Guid idWorkFLowInstance, Guid templateId, int pageNumber, int pageSize);
}