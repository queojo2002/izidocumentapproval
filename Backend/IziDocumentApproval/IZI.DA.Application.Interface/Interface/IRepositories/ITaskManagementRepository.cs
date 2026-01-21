using IZI.DA.Application.Dto.Args.Task;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Dto.DTOs.Task;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface ITaskManagementRepository : IRepository<TaskManagementDTO>
{
    Task<TemplateApi<TaskManagementDTO>> GetAllAsync(int pageNumber, int pageSize, Guid userId);
    Task<TemplateApi<TaskManagementDTO>> SearchTaskAsync(SearchTaskDTO searchParams, Guid idUserCurrent);
    Task<TemplateApi<TaskManagementDTO>> GetAllByWorkScheduleAsync(int pageNumber, int pageSize, Guid userId);
    Task<TemplateApi<TaskManagementDTO>> GetListByIdDocumentInternal(int pageNumber, int pageSize, Guid idDocumentInternal, Guid userId);
    Task<TemplateApi<TaskManagementHistoryDTO>> GetTaskManagementHistories(Guid taskManagementId, int pageNumber, int pageSize);
    Task<TemplateApi<TaskManagementDTO>> AssignTask(TaskManagementDTO model, Guid idUserCurrent, string fullName);
    Task<TemplateApi<TaskManagementDTO>> ProcessTask(TaskManagementDTO model, Guid idUserCurrent, string fullName);
    Task<TemplateApi<TaskManagementDTO>> UpdateTask(AssignTaskArgs args, Guid idUserCurrent, string fullName);
    Task<TemplateApi<TaskManagementDTO>> ExtendTasks(ExtendTaskArgs args, Guid idUserCurrent, string fullName);
    Task<TemplateApi<TaskManagementDTO>> ApproveExtendTask(ApproveExtendTaskArgs args, Guid idUserCurrent, string fullName);
    Task<TemplateApi<TaskManagementDTO>> UpdateStatusTask(UpdateStatusTaskArgs args, Guid idUserCurrent, string fullName);
    Task<TemplateApi<TaskManagementDTO>> UpdateScaleTask(UpdateScaleTaskArgs args, Guid idUserCurrent, string fullName);
    Task<TemplateApi<TaskManagementDTO>> CreateTask(AssignTaskArgs args);
    Task<TaskManagementDTO> GetById(Guid Id);
    Task<List<TaskManagementDTO>> GetTaskByParentTaskId(Guid parentTaskId);
    Task<TemplateApi<TaskManagementLogDTO>> GetAllByTaskIdAsync(int pageNumber, int pageSize, Guid taskId);
    Task<TemplateApi<TaskDepartmentMappingDTO>> GetByTaskManagementDepartmentMappings(int pageNumber, int pageSize);
    Task<TemplateApi<TaskManagementLogDTO>> InsertLogAsync(TaskManagementLogDTO model, Guid idUserCurrent, string fullName);
    Task<TemplateApi<TaskManagementDTO>> RemoveTaskAttachmentMappingAsync(List<Guid> ids, string uploadedFilesFolder, Guid idUserCurrent, string fullName);



}

