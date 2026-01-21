using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IAppRepository : IRepository<AppDTO>
{
    Task<TemplateApi<AppDTO>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
    Task<TemplateApi<AppDTO>> GetAllAppType(int pageNumber, int pageSize, string? searchTerm);
    Task<TemplateApi<AppDTO>> GetAllAsyncAppNoMenuApp(int pageNumber, int pageSize, string? searchTerm);
    Task<TemplateApi<AppDTO>> GetAllAsyncCreatedBy(Guid createdBy, int pageNumber, int pageSize);
    Task<TemplateApi<AppDTO>> GetAllByTypeAsync(int pageNumber, int pageSize, short type);
    Task<TemplateApi<InsertDataDTO>> InsertDataInAppAsync(Dictionary<string, object> formData, AppDTO app, Guid idUserCurrent, string nameUserCurrent);
    Task<TemplateApi<InsertDataDTO>> UpdateDataInAppAsync(Dictionary<string, object> formData, AppDTO app, Guid idUserCurrent, string nameUserCurrent);
    Task<TemplateApi<AppDTO>> InsertPermissions(AppPermissions appPermissions, Guid idUserCurrent, string nameUserCurrent);
    Task<TemplateApi<AppAndDataCustom>> GetAppByAddIdAsync(Guid appId, Guid IdTableNew);
    Task<TemplateApi<AppDTO>> RemoveListDataAsync(List<Guid> ids, Guid appId, Guid idUserCurrent, string fullName);
    Task<TemplateApi<AppDTO>> ActiveListApp(List<Guid> idsApp, Guid idUserCurrent, string fullName);
    Task<TemplateApi<AppPermissions>> GetListRolePermissionByAppId(Guid appId);
    Task<TemplateApi<AppPermissions>> GetListUnitPermissionByAppId(Guid appId);
    Task<TemplateApi<AppFieldCustom>> GetDataInApp(Guid appId, int? status, DateTime? fromDate, DateTime? toDate, Guid idUserCurrent);
    Task<TemplateApi<AppFileDynamicDTO>> InsertAppFile(AppFileDynamic appFile, Guid idUserCurrent, string nameUserCurrent);
    Task<TemplateApi<AppFileDynamicDTO>> DeleteListAppFile(List<Guid> ids, Guid idUserCurrent, string nameUserCurrent);
    Task<TemplateApi<AppFileDynamicDTO>> GetAllAppFileByAppId(int pageNumber, int pageSize, Guid appId, Guid itemId);
    Task<TemplateApi<AppDTO>> GetByAllByIdAsync(Guid id);
    Task<TemplateApi<AppTaskStatistics>> GetDatasAppsByRecordCountAsync(Guid idUserCurrent);
    Task<TemplateApi<WorkflowAppDTO>> InsertWorkflowApp(WorkflowAppDTO model, Guid idUserCurrent, string nameUserCurrent);
    Task<TemplateApi<WorkflowTemplateDTO>> GetWorkFlowAppByAppId(Guid appId);
    //public Task<Dictionary<string, dynamic>> ExportAccrualBalanceSheet(string TEMPLATE_PATH, Guid idUserCurrent, Dictionary<string, string> data);
    public byte[] ExportTemplate(string templatePath, Dictionary<string, string> data);
    Task<TemplateApi<PrintAttachmentMappingsDTO>> InsertPrinterFile(PrintAttachmentMappingsDTO model, Guid idUserCurrent, string fullName);
    Task<TemplateApi<PrintFile>> GetByPrintFileIdAppAsync(Guid appId);

}


