using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IWorkFlowDocumentHistoryRepository
    {
        Task<TemplateApi<WorkflowDocumentHistoryDTO>> GetWorkFlowHistoryByIdInstance(Guid idWorkFLowInstance, int pageNumber, int pageSize);
        Task<TemplateApi<WorkflowHistoryStepDTO>> GetWorkFlowHistoryStepByIdInstance(Guid idWorkFLowInstance, Guid templateId, int pageNumber, int pageSize);
    }
}
