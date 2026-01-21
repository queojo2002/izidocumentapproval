using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Constans;
using System.Data;

namespace DPD.HumanResources.Interface.Interfaces;

public interface IWorkflowDocumentRepository
{
    Task<List<dynamic>> FilterAndSortItemData(IDbConnection connection, IEnumerable<dynamic> datas, Guid idUserCurrent, bool isAdminOrUserRequest, int typeGet = StatusConst.App.TYPE_GET_TODO);
    Task<TemplateApi<WorkflowTemplateDTO>> UpdateStepWorkFlow(string typeDocument, Guid itemId, Guid? userIdApprove, bool isTerminated, bool isRequestToChange, bool isAssignment, string message, Guid idUserCurrent);
    Task<TemplateApi<WorkflowDocumentInstancesDTO>> GetWorkflowDocumentInstancesByTemplateId(Guid templateId);
    Task<TemplateApi<ValidApproversDTO>> GetValidApproversAsync(Guid itemId, string typeDocument, Guid idUserCurrent);
    Task<TemplateApi<WorkflowTemplateDTO>> UpdateStepWorkFlowOfApp(Guid idWorkFlowInstance, bool isTerminated, bool isRequestToChange, bool IsAssignment, string message, Guid idUserCurrent);
    Task<TemplateApi<WorkflowDocumentInstancesDTO>> InsertStepWorkFlowOfApp(string typeDocument, Guid itemId, Guid idUserCurrent, Guid templateId, Guid userIdApprove, string message);
    Task<TemplateApi<WorkflowDocumentInstancesDTO>> ResubmitWorkflowAsync(Guid itemId, string typeDocument, Guid idUserCurrent, Guid templateId, Guid userIdApprove, string message);
    Task<TemplateApi<WorkflowDocumentInstancesDTO>> GetWorkflowDocumentInstancesByItemId(Guid itemId);

}

