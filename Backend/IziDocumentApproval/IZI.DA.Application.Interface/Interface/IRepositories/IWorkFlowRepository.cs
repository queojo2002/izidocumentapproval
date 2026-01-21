using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Constans;
using System.Data;

namespace DPD.HumanResources.Interface.Interfaces;

public interface IWorkFlowRepository
{
    Task<List<dynamic>> FilterAndSortItemData(IDbConnection connection, IEnumerable<dynamic> datas, Guid idUserCurrent, bool isAdminOrUserRequest, int typeGet = StatusConst.App.TYPE_GET_TODO);
    Task<TemplateApi<WorkflowTemplateDTO>> UpdateStepWorkFlow(Guid appId, Guid itemId, Guid? userIdApprove, bool isTerminated, bool isRequestToChange, bool isAssignment, string message, Guid idUserCurrent);
    Task<TemplateApi<WorkflowInstancesDTO>> GetWorkflowInstancesByTemplateId(Guid templateId);
    Task<TemplateApi<WorkflowAppDTO>> GetListWorkflowAppByAppId(Guid appId);
    Task<TemplateApi<WorkflowAppDTO>> GetListWorkflowAppByAppId(Guid appId, Guid idTableNew);
    Task<TemplateApi<ValidApproversDTO>> GetValidApproversAsync(Guid itemId, Guid appId, Guid idUserCurrent);
    Task<TemplateApi<WorkflowTemplateDTO>> UpdateStepWorkFlowOfApp(Guid idWorkFlowInstance, bool isTerminated, bool isRequestToChange, bool IsAssignment, string message, Guid idUserCurrent);
    Task<TemplateApi<WorkflowInstancesDTO>> InsertStepWorkFlowOfApp(IDbConnection connection, IDbTransaction tran, Guid appId, Guid itemId, Guid idUserCurrent, Guid templateId, Guid userIdApprove, string message);
    Task<TemplateApi<WorkflowInstancesDTO>> ResubmitWorkflowAsync(IDbConnection connection, IDbTransaction tran, Guid appId, Guid itemId, Guid idUserCurrent, Guid templateId, Guid userIdApprove, string message);
    Task SendNotificationByDocumentAsync(IDbConnection connection, IDbTransaction tran, DocumentsIncomingText? documentsIncomingText, DocumentsInternalText? documentsInternalText, DocumentsOutgoingText? documentsOutgoingText, User user, User unitOfCreator, string HOST_URL);
    Task<TemplateApi<WorkflowInstancesDTO>> SendWorkflowOpinionAsync(Guid appId, Guid itemId, string message, Guid idUserCurrent);
    Task<TemplateApi<WorkflowStepForwardDTO>> GetOpinionsByInstanceAndStepAsync(Guid workflowInstanceId, Guid currentStepId, int pageNumber, int pageSize);
    Task<TemplateApi<WorkflowInstancesDTO>> WorkflowForward(Guid appId, Guid itemId, Guid? userIdApprove, string message, Guid idUserCurrent);
    Task<TemplateApi<WorkflowInstancesDTO>> GetWorkflowInstancesById(Guid itemId);
}