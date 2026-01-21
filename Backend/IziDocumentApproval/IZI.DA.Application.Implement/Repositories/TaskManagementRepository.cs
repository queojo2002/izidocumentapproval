using Dapper;
using IZI.DA.Application.Dto.Args.Task;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Dto.DTOs.Task;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Constans;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Threading.Channels;

namespace IZI.DA.Application.Implement.Repositories;

public class TaskManagementRepository : ITaskManagementRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;


    #endregion

    #region ===[ Constructor ]=================================================================

    public TaskManagementRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _channel = channel;
        _referenceService = referenceService;
        _auditService = auditService;
    }

    #endregion

    #region ===[ TaskManagementRepository Methods ]==========================================


    //public async Task<TemplateApi<TaskManagementDTO>> GetAllAsync(int pageNumber, int pageSize, Guid userId)
    //{
    //    using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
    //    connection.Open();

    //    try
    //    {
    //        //bool IsDone(TaskManagementDTO t) => t.PercentCompleted >= 100 && t.Status == StatusConst.Task.COMPLETED;


    //        var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userId });

    //        if (user == null)
    //        {
    //            throw new Exception("Người dùng không tồn tại trong hệ thống.");
    //        }

    //        var allTasks = (await connection.QueryAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetAll)).ToList();

    //        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = userId })).ToList();

    //        var isAdmin = roles.Any(x => x.IsAdmin == true);

    //        foreach (var item in allTasks)
    //        {
    //            var taskDepartmentDatas = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
    //            if (taskDepartmentDatas.Any()) item.TaskDepartmentMappings = taskDepartmentDatas;

    //            var taskExtendDatas = (await connection.QueryAsync<TaskExtendDTO>(TaskExtendSqlQueries.GetTaskExtendByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
    //            if (taskExtendDatas.Any())
    //            {
    //                item.TaskExtends = taskExtendDatas;

    //                foreach (var itemExtend in taskExtendDatas)
    //                {
    //                    var taskkExtendAttachmentDatas = (await connection.QueryAsync<TaskExtendAttachmentMapping>(TaskExtendAttachmentMappingSqlQueries.QueryGetByTaskExtendId, new { TaskExtendId = itemExtend.Id })).ToList();

    //                    if (taskkExtendAttachmentDatas.Any()) itemExtend.TaskExtendAttachmentMappings = taskkExtendAttachmentDatas;
    //                }
    //            }

    //            var taskAttachmentDatas = (await connection.QueryAsync<TaskAttachmentMappingDTO>(TaskAttachmentMappingSqlQueries.QueryGetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
    //            if (taskAttachmentDatas.Any())
    //            {
    //                foreach (var itemTaskAttachment in taskAttachmentDatas)
    //                {
    //                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = itemTaskAttachment.AttachmentFileId });

    //                    if (findAttachment != null)
    //                    {
    //                        itemTaskAttachment.Description = findAttachment.Description;
    //                    }
    //                }

    //                item.TaskAttachmentMappings = taskAttachmentDatas;
    //            }

    //            if (item.DocumentInternalTextId.HasValue)
    //            {
    //                var documentsInternalText = (await connection.QueryFirstOrDefaultAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = item.DocumentInternalTextId }));
    //                if (documentsInternalText != null) item.DocumentsInternalText = documentsInternalText;
    //            }

    //            if (item.AppId.HasValue && item.ItemId.HasValue)
    //            {
    //                var app = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = item.AppId.Value });

    //                if (app != null && !string.IsNullOrEmpty(app.AppCode))
    //                {
    //                    item.ReferenceCode = await connection.QueryFirstOrDefaultAsync<string>($@"SELECT ReferenceCode FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
    //                    item.StatusActionApp = await connection.QueryFirstOrDefaultAsync<int>($@"SELECT Status FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
    //                    item.AppCode = app.AppCode;
    //                }
    //            }
    //        }



    //        var userMappings = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByUserId, new { UserId = userId })).ToList();

    //        if (isAdmin)
    //        {
    //            var treeAdmin = BuildTaskTree(allTasks);
    //            return new Pagination().HandleGetAllRespond(
    //                pageNumber,
    //                pageSize,
    //                treeAdmin,
    //                treeAdmin.Count
    //            );
    //        }

    //        var rootProjects = allTasks.Where(t => t.ParentTaskId == null && t.CreatedById == userId).Select(t => t.Id).ToList();

    //        var tasksInProjects = allTasks.Where(t => t.ParentTaskId != null && rootProjects.Contains(GetRootParentId(allTasks, t.Id))).ToList();

    //        List<TaskManagementDTO> visibleTasks = new List<TaskManagementDTO>();

    //        if (!isAdmin)
    //        {
    //            var userUnitMappings = await connection.QueryAsync<Guid>(UserSqlQueries.GetListUnitByUserId, new { UserId = userId });

    //            if (!userUnitMappings.Any())
    //            {
    //                throw new Exception("Người dùng không có đơn vị nào trong hệ thống.");
    //            }

    //            var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.QueryUnitParentAndChill, new { ID = userUnitMappings })).ToList();

    //            if (!units.Any())
    //            {
    //                throw new Exception("Không tìm thấy đơn vị cha hoặc đơn vị con của người dùng.");
    //            }

    //            List<Guid> listUnits = units.Select(u => u.Id).ToList();

    //            switch (type)
    //            {
    //                case StatusConst.Task.TASK_TAB_ALL:
    //                    visibleTasks = allTasks.Where(task => task.CreatedById == userId || userMappings.Any(m => m.TaskManagementId == task.Id) || tasksInProjects.Any(p => p.Id == task.Id)).ToList();
    //                    break;

    //                case StatusConst.Task.TASK_TAB_MY_TASK:
    //                    visibleTasks = allTasks.Where(t => t.MainAssigneeId == userId).ToList();
    //                    break;

    //                case StatusConst.Task.TASK_TAB_ASSIGNED_BY_ME:
    //                    visibleTasks = allTasks.Where(t => t.CreatedById == userId).ToList();
    //                    break;

    //                case StatusConst.Task.TASK_TAB_COLLABORATE:
    //                    visibleTasks = allTasks.Where(t => t.TaskDepartmentMappings.Any(d => d.UserId == userId)).ToList();
    //                    break;

    //                case StatusConst.Task.TASK_TAB_NOT_COMPLETED:
    //                    visibleTasks = allTasks.Where(t => !IsDone(t) && t.MainAssigneeId == userId).ToList();
    //                    break;

    //                case StatusConst.Task.TASK_TAB_DONE_ON_TIME:
    //                    visibleTasks = allTasks.Where(t => IsDone(t) && t.ToDate.HasValue && t.Modified <= t.ToDate && t.MainAssigneeId == userId).ToList();
    //                    break;

    //                case StatusConst.Task.TASK_TAB_DONE_EARLY:
    //                    visibleTasks = allTasks.Where(t => IsDone(t) && t.ToDate.HasValue && t.Modified < t.ToDate && t.MainAssigneeId == userId).ToList();
    //                    break;

    //                case StatusConst.Task.TASK_TAB_DONE_LATE:
    //                    visibleTasks = allTasks.Where(t => IsDone(t) && t.ToDate.HasValue && t.Modified > t.ToDate && t.MainAssigneeId == userId).ToList();
    //                    break;

    //                case StatusConst.Task.TASK_TAB_MY_DEPARTMENT_TASK:
    //                    visibleTasks = allTasks.Where(t => t.TaskDepartmentMappings.Any(d => listUnits.Contains(d.DepartmentId))).ToList();
    //                    break;

    //                default:
    //                    visibleTasks = allTasks;
    //                    break;
    //            }
    //        }

    //        visibleTasks = visibleTasks.Distinct().OrderByDescending(e => e.Status).ThenByDescending(e => e.Created).ToList();

    //        var parentTasks = visibleTasks.SelectMany(t => GetAllParents(allTasks, t)).ToList();

    //        var fullVisibleTasks = visibleTasks.Union(parentTasks).GroupBy(t => t.Id).Select(g => g.First()).ToList();

    //        var fullTree = BuildTaskTree(fullVisibleTasks);

    //        return new Pagination().HandleGetAllRespond(
    //            pageNumber,
    //            pageSize,
    //            fullTree.Select(u => u.Adapt<TaskManagementDTO>()),
    //            fullTree.Count
    //        );
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new Exception(ex.Message);
    //    }
    //}
    public async Task<TemplateApi<TaskManagementDTO>> GetAllAsync(int pageNumber, int pageSize, Guid userId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        try
        {
            var userUnitMappings = await connection.QueryAsync<Guid>(UserSqlQueries.GetListUnitByUserId, new { UserId = userId });

            if (!userUnitMappings.Any())
            {
                throw new Exception("Người dùng không có đơn vị nào trong hệ thống.");
            }

            var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.QueryUnitParentAndChill, new { ID = userUnitMappings })).ToList();

            if (!units.Any())
            {
                throw new Exception("Không tìm thấy đơn vị cha hoặc đơn vị con của người dùng.");
            }

            List<Guid> listUnits = units.Select(u => u.Id).ToList();

            var allTasks = (await connection.QueryAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetAll)).ToList();

            foreach (var item in allTasks)
            {
                var taskDepartmentDatas = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
                if (taskDepartmentDatas.Any()) item.TaskDepartmentMappings = taskDepartmentDatas;

                var taskExtendDatas = (await connection.QueryAsync<TaskExtendDTO>(TaskExtendSqlQueries.GetTaskExtendByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
                if (taskExtendDatas.Any())
                {
                    item.TaskExtends = taskExtendDatas;

                    foreach (var itemExtend in taskExtendDatas)
                    {
                        var taskkExtendAttachmentDatas = (await connection.QueryAsync<TaskExtendAttachmentMapping>(TaskExtendAttachmentMappingSqlQueries.QueryGetByTaskExtendId, new { TaskExtendId = itemExtend.Id })).ToList();

                        if (taskkExtendAttachmentDatas.Any()) itemExtend.TaskExtendAttachmentMappings = taskkExtendAttachmentDatas;
                    }
                }

                var taskAttachmentDatas = (await connection.QueryAsync<TaskAttachmentMappingDTO>(TaskAttachmentMappingSqlQueries.QueryGetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
                if (taskAttachmentDatas.Any())
                {
                    foreach (var itemTaskAttachment in taskAttachmentDatas)
                    {
                        var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = itemTaskAttachment.AttachmentFileId });

                        if (findAttachment != null)
                        {
                            itemTaskAttachment.Description = findAttachment.Description;
                        }
                    }

                    item.TaskAttachmentMappings = taskAttachmentDatas;
                }

                if (item.DocumentInternalTextId.HasValue)
                {
                    var documentsInternalText = (await connection.QueryFirstOrDefaultAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = item.DocumentInternalTextId }));
                    if (documentsInternalText != null) item.DocumentsInternalText = documentsInternalText;
                }

                if (item.AppId.HasValue && item.ItemId.HasValue)
                {
                    var app = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = item.AppId.Value });

                    if (app != null && !string.IsNullOrEmpty(app.AppCode))
                    {
                        item.ReferenceCode = await connection.QueryFirstOrDefaultAsync<string>($@"SELECT ReferenceCode FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
                        item.StatusActionApp = await connection.QueryFirstOrDefaultAsync<int>($@"SELECT Status FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
                        item.AppCode = app.AppCode;
                    }
                }
            }

            var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = userId })).ToList();

            var isAdmin = roles.Any(x => x.IsAdmin == true);

            var userMappings = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByUserId, new { UserId = userId })).ToList();

            var rootProjects = allTasks.Where(t => t.ParentTaskId == null && t.CreatedById == userId).Select(t => t.Id).ToList();

            var tasksInProjects = allTasks.Where(t => t.ParentTaskId != null && rootProjects.Contains(GetRootParentId(allTasks, t.Id))).ToList();

            List<TaskManagementDTO> visibleTasks = new List<TaskManagementDTO>();

            if (isAdmin)
            {
                visibleTasks = allTasks
                    .Where(task =>
                        task.CreatedById == userId ||
                        userMappings.Any(m => m.TaskManagementId == task.Id) ||
                        tasksInProjects.Any(p => p.Id == task.Id) ||
                        task.TaskDepartmentMappings.Any(d => listUnits.Contains(d.DepartmentId))
                    )
                    .Distinct()
                    .OrderByDescending(e => e.Status)
                    .ThenByDescending(e => e.Created)
                    .ToList();
            }
            else
            {
                visibleTasks = allTasks
                    .Where(task =>
                        task.CreatedById == userId ||
                        userMappings.Any(m => m.TaskManagementId == task.Id) ||
                        tasksInProjects.Any(p => p.Id == task.Id)
                    )
                    .Distinct()
                    .OrderByDescending(e => e.Status)
                    .ThenByDescending(e => e.Created)
                    .ToList();
            }

            var parentTasks = visibleTasks.SelectMany(t => GetAllParents(allTasks, t)).ToList();

            var fullVisibleTasks = visibleTasks
                .Union(parentTasks)
                .GroupBy(t => t.Id)
                .Select(g => g.First())
                .ToList();

            var fullTree = BuildTaskTree(fullVisibleTasks);


            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, fullTree.Select(u => u.Adapt<TaskManagementDTO>()), fullTree.Count);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetById, new { Id = id });

        if (data == null)
        {
            return new Pagination().HandleGetByIdRespond(new TaskManagementDTO());
        }

        var taskDepartmentDatas = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByTaskManagementId, new { TaskManagementId = data.Id })).ToList();
        if (taskDepartmentDatas.Any()) data.TaskDepartmentMappings = taskDepartmentDatas;

        var taskExtendDatas = (await connection.QueryAsync<TaskExtendDTO>(TaskExtendSqlQueries.GetTaskExtendByTaskManagementId, new { TaskManagementId = data.Id })).ToList();
        if (taskExtendDatas.Any())
        {
            data.TaskExtends = taskExtendDatas;

            foreach (var itemExtend in taskExtendDatas)
            {
                var taskkExtendAttachmentDatas = (await connection.QueryAsync<TaskExtendAttachmentMapping>(TaskExtendAttachmentMappingSqlQueries.QueryGetByTaskExtendId, new { TaskExtendId = itemExtend.Id })).ToList();

                if (taskkExtendAttachmentDatas.Any()) itemExtend.TaskExtendAttachmentMappings = taskkExtendAttachmentDatas;
            }
        }

        var taskAttchmentDatas = (await connection.QueryAsync<TaskAttachmentMappingDTO>(TaskAttachmentMappingSqlQueries.QueryGetByTaskManagementId, new { TaskManagementId = data.Id })).ToList();
        if (taskAttchmentDatas.Any())
        {
            foreach (var itemTaskAttachment in taskAttchmentDatas)
            {
                var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = itemTaskAttachment.AttachmentFileId });

                if (findAttachment != null)
                {
                    itemTaskAttachment.Description = findAttachment.Description;
                }
            }

            data.TaskAttachmentMappings = taskAttchmentDatas;
        }

        if (data.DocumentInternalTextId.HasValue)
        {
            var documentsInternalText = (await connection.QueryFirstOrDefaultAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = data.DocumentInternalTextId }));
            if (documentsInternalText != null) data.DocumentsInternalText = documentsInternalText;
        }

        if (data.AppId.HasValue && data.ItemId.HasValue)
        {
            var app = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = data.AppId.Value });

            if (app != null && !string.IsNullOrEmpty(app.AppCode))
            {
                data.ReferenceCode = await connection.QueryFirstOrDefaultAsync<string>($@"SELECT ReferenceCode FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = data.ItemId.Value });
                data.StatusActionApp = await connection.QueryFirstOrDefaultAsync<int>($@"SELECT Status FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = data.ItemId.Value });
                data.AppCode = app.AppCode;
            }
        }

        var childDatas = (await connection.QueryAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetAllChildById, new { ParentTaskId = data.Id })).ToList();

        if (childDatas.Any())
        {
            data.Children = childDatas;
        }
        else
        {
            data.Children = null;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<TaskManagementDTO>());
    }

    public async Task<TemplateApi<TaskManagementDTO>> SearchTaskAsync(SearchTaskDTO searchParams, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        bool IsDone(TaskManagementDTO t) => t.PercentCompleted >= 100 && t.Status == StatusConst.Task.COMPLETED;

        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent })).ToList();

        if (!roles.Any())
        {
            throw new Exception("Người dùng chưa có quyền nào trong hệ thống.");
        }

        var isAdmin = roles.Any(x => x.IsAdmin == true);

        var userUnitMappings = await connection.QueryAsync<Guid>(UserSqlQueries.GetListUnitByUserId, new { UserId = idUserCurrent });

        if (!userUnitMappings.Any())
        {
            throw new Exception("Người dùng không có đơn vị nào trong hệ thống.");
        }

        var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.QueryUnitParentAndChill, new { ID = userUnitMappings })).ToList();

        if (!units.Any())
        {
            throw new Exception("Không tìm thấy đơn vị cha hoặc đơn vị con của người dùng.");
        }

        List<Guid> listUnits = units.Select(u => u.Id).ToList();

        var userDepartmentMappings = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByUserId, new { UserId = idUserCurrent })).ToList();

        var allTasks = (await connection.QueryAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetAll)).ToList();

        foreach (var item in allTasks)
        {
            var taskDepartmentDatas = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
            if (taskDepartmentDatas.Any()) item.TaskDepartmentMappings = taskDepartmentDatas;

            var taskExtendDatas = (await connection.QueryAsync<TaskExtendDTO>(TaskExtendSqlQueries.GetTaskExtendByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
            if (taskExtendDatas.Any())
            {
                item.TaskExtends = taskExtendDatas;

                foreach (var itemExtend in taskExtendDatas)
                {
                    var taskkExtendAttachmentDatas = (await connection.QueryAsync<TaskExtendAttachmentMapping>(TaskExtendAttachmentMappingSqlQueries.QueryGetByTaskExtendId, new { TaskExtendId = itemExtend.Id })).ToList();

                    if (taskkExtendAttachmentDatas.Any()) itemExtend.TaskExtendAttachmentMappings = taskkExtendAttachmentDatas;
                }
            }

            var taskAttachmentDatas = (await connection.QueryAsync<TaskAttachmentMappingDTO>(TaskAttachmentMappingSqlQueries.QueryGetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
            if (taskAttachmentDatas.Any())
            {
                foreach (var itemTaskAttachment in taskAttachmentDatas)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = itemTaskAttachment.AttachmentFileId });

                    if (findAttachment != null)
                    {
                        itemTaskAttachment.Description = findAttachment.Description;
                    }
                }

                item.TaskAttachmentMappings = taskAttachmentDatas;
            }

            if (item.DocumentInternalTextId.HasValue)
            {
                var documentsInternalText = await connection.QueryFirstOrDefaultAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = item.DocumentInternalTextId });
                if (documentsInternalText != null) item.DocumentsInternalText = documentsInternalText;
            }

            if (item.AppId.HasValue && item.ItemId.HasValue)
            {
                var app = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = item.AppId.Value });

                if (app != null && !string.IsNullOrEmpty(app.AppCode))
                {
                    item.ReferenceCode = await connection.QueryFirstOrDefaultAsync<string>($@"SELECT ReferenceCode FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
                    item.StatusActionApp = await connection.QueryFirstOrDefaultAsync<int>($@"SELECT Status FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
                    item.AppCode = app.AppCode;
                }
            }
        }

        IEnumerable<TaskManagementDTO> filtered = allTasks;

        if (!string.IsNullOrEmpty(searchParams.Name))
        {
            filtered = filtered.Where(t => t.Name != null && t.Name.Contains(searchParams.Name, StringComparison.OrdinalIgnoreCase));
        }


        if (!string.IsNullOrEmpty(searchParams.Status))
        {
            switch (searchParams.Status)
            {
                case StatusConst.Task.TASK_TAB_ASSIGNED_BY_ME:
                    filtered = filtered.Where(t => t.CreatedById == idUserCurrent);
                    break;

                case StatusConst.Task.TASK_TAB_NOT_COMPLETED:
                    filtered = filtered.Where(t => !IsDone(t) && t.MainAssigneeId == idUserCurrent);
                    break;

                case StatusConst.Task.TASK_TAB_DONE_ON_TIME:
                    filtered = filtered.Where(t =>
                        IsDone(t) &&
                        t.ToDate.HasValue &&
                        t.Modified <= t.ToDate &&
                        t.MainAssigneeId == idUserCurrent);
                    break;

                case StatusConst.Task.TASK_TAB_DONE_EARLY:
                    filtered = filtered.Where(t =>
                        IsDone(t) &&
                        t.ToDate.HasValue &&
                        t.Modified < t.ToDate &&
                        t.MainAssigneeId == idUserCurrent);
                    break;

                case StatusConst.Task.TASK_TAB_DONE_LATE:
                    filtered = filtered.Where(t =>
                        IsDone(t) &&
                        t.ToDate.HasValue &&
                        t.Modified > t.ToDate &&
                        t.MainAssigneeId == idUserCurrent);
                    break;

                case StatusConst.Task.TASK_TAB_MY_DEPARTMENT_TASK:
                    if (isAdmin) filtered = filtered.Where(t => t.TaskDepartmentMappings.Any(d => listUnits.Contains(d.DepartmentId)));
                    break;

                default:
                    filtered = filtered.Where(t => t.Status != null && t.Status.Contains(searchParams.Status, StringComparison.OrdinalIgnoreCase));
                    break;
            }
        }


        if (searchParams.FromDate.HasValue)
        {
            var from = searchParams.FromDate.Value.Date;
            filtered = filtered.Where(t => t.FromDate.HasValue && t.FromDate.Value.Date >= from);
        }

        if (searchParams.ToDate.HasValue)
        {
            var to = searchParams.ToDate.Value.Date;
            filtered = filtered.Where(t => t.ToDate.HasValue && t.ToDate.Value.Date <= to);
        }

        if (searchParams.MainAssigneeId.HasValue)
        {
            filtered = filtered.Where(t => t.MainAssigneeId == searchParams.MainAssigneeId.Value);
        }

        if (searchParams.UserCoordinatedIds != null && searchParams.UserCoordinatedIds.Any())
        {
            var coordIds = searchParams.UserCoordinatedIds;

            filtered = filtered.Where(t => t.TaskDepartmentMappings != null && t.TaskDepartmentMappings.Any(m => coordIds.Contains(m.UserId) && m.IsCoordinated == true));
        }

        if (searchParams.AppTaskId.HasValue)
        {
            filtered = filtered.Where(t => t.AppId == searchParams.AppTaskId.Value);
        }

        var filteredList = filtered.ToList();

        var filteredIds = new HashSet<Guid>(filteredList.Select(x => x.Id));

        if (filteredIds.Count == 0 && isAdmin)
        {
            var rootProjects = allTasks.Where(t => t.ParentTaskId == null && t.CreatedById == idUserCurrent).Select(t => t.Id).ToList();

            var tasksInProjects = allTasks.Where(t => t.ParentTaskId != null && rootProjects.Contains(GetRootParentId(allTasks, t.Id))).ToList();

            var visibleTasks = allTasks.Where(task => task.CreatedById == idUserCurrent || userDepartmentMappings.Any(m => m.TaskManagementId == task.Id) || tasksInProjects.Any(p => p.Id == task.Id) || task.TaskDepartmentMappings.Any(d => listUnits.Contains(d.DepartmentId)))
                .Distinct()
                .OrderByDescending(e => e.Status)
                .ThenByDescending(e => e.Created)
                .ToList();

            var parentTasks = visibleTasks.SelectMany(t => GetAllParents(allTasks, t)).ToList();

            var fullVisibleTasks = visibleTasks.Union(parentTasks).GroupBy(t => t.Id).Select(g => g.First()).ToList();

            var fullTree = BuildTaskTree(fullVisibleTasks);

            return new Pagination().HandleGetAllRespond(searchParams.PageNumber, searchParams.PageSize, fullTree.Select(u => u.Adapt<TaskManagementDTO>()), fullTree.Count);
        }
        else
        {
            var parentTasks = filteredList.SelectMany(t => GetAllParents(allTasks, t)).ToList();

            var fullFilteredTasks = filteredList.Union(parentTasks).GroupBy(t => t.Id).Select(g => g.First()).ToList();

            var visibleTree = BuildTaskTree(fullFilteredTasks);

            return new Pagination().HandleGetAllRespond(searchParams.PageNumber, searchParams.PageSize, visibleTree.Select(u => u.Adapt<TaskManagementDTO>()), visibleTree.Count);
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> GetAllByWorkScheduleAsync(int pageNumber, int pageSize, Guid userId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var dataWorkSchedule = (await connection.QueryAsync<WorkSchedule>(WorkScheduleQueries.GetAll)).ToList();

        var listIdTask = dataWorkSchedule.Where(x => x.IdUser == userId).Select(x => x.IdTaskManagement).ToList();

        var allTasksGet = (await connection.QueryAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetAllChildTasks)).Where(t => !listIdTask.Contains(t.Id)).ToList();

        var allTasks = allTasksGet.Where(e => e.Status != StatusConst.Task.COMPLETED).ToList();

        foreach (var item in allTasks)
        {
            var taskDepartmentDatas = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
            if (taskDepartmentDatas.Any()) item.TaskDepartmentMappings = taskDepartmentDatas;

            var taskExtendDatas = (await connection.QueryAsync<TaskExtendDTO>(TaskExtendSqlQueries.GetTaskExtendByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
            if (taskExtendDatas.Any())
            {
                item.TaskExtends = taskExtendDatas;

                foreach (var itemExtend in taskExtendDatas)
                {
                    var taskkExtendAttachmentDatas = (await connection.QueryAsync<TaskExtendAttachmentMapping>(TaskExtendAttachmentMappingSqlQueries.QueryGetByTaskExtendId, new { TaskExtendId = itemExtend.Id })).ToList();

                    if (taskkExtendAttachmentDatas.Any()) itemExtend.TaskExtendAttachmentMappings = taskkExtendAttachmentDatas;
                }
            }

            var taskAttachmentDatas = (await connection.QueryAsync<TaskAttachmentMappingDTO>(TaskAttachmentMappingSqlQueries.QueryGetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
            if (taskAttachmentDatas.Any())
            {
                foreach (var itemTaskAttachment in taskAttachmentDatas)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = itemTaskAttachment.AttachmentFileId });

                    if (findAttachment != null)
                    {
                        itemTaskAttachment.Description = findAttachment.Description;
                    }
                }

                item.TaskAttachmentMappings = taskAttachmentDatas;
            }

            if (item.DocumentInternalTextId.HasValue)
            {
                var documentsInternalText = (await connection.QueryFirstOrDefaultAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = item.DocumentInternalTextId }));
                if (documentsInternalText != null) item.DocumentsInternalText = documentsInternalText;
            }

            if (item.AppId.HasValue && item.ItemId.HasValue)
            {
                var app = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = item.AppId.Value });

                if (app != null && !string.IsNullOrEmpty(app.AppCode))
                {
                    item.ReferenceCode = await connection.QueryFirstOrDefaultAsync<string>($@"SELECT ReferenceCode FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
                    item.StatusActionApp = await connection.QueryFirstOrDefaultAsync<int>($@"SELECT Status FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
                    item.AppCode = app.AppCode;
                }
            }
        }

        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = userId })).ToList();

        var isAdmin = roles.Any(x => x.IsAdmin == true);

        var userMappings = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByUserId, new { UserId = userId })).ToList();

        if (isAdmin)
        {
            return new Pagination().HandleGetAllRespond(
                pageNumber,
                pageSize,
                allTasks,
                allTasks.Count
            );
        }

        var visibleTasks = allTasks
            .Where(task =>
                task.CreatedById == userId ||
                userMappings.Any(m => m.TaskManagementId == task.Id)
            )
            .Distinct()
            .ToList();

        return new Pagination().HandleGetAllRespond(
            pageNumber,
            pageSize,
            visibleTasks,
            visibleTasks.Count
        );
    }

    public async Task<TemplateApi<TaskManagementDTO>> GetListByIdDocumentInternal(int pageNumber, int pageSize, Guid idDocumentInternal, Guid userId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var allTasks = (await connection.QueryAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetByIdDocumentInternal, new { DocumentInternalTextId = idDocumentInternal })).ToList();

        foreach (var item in allTasks)
        {
            var taskDepartmentDatas = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
            if (taskDepartmentDatas.Any()) item.TaskDepartmentMappings = taskDepartmentDatas;

            var taskExtendDatas = (await connection.QueryAsync<TaskExtendDTO>(TaskExtendSqlQueries.GetTaskExtendByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
            if (taskExtendDatas.Any())
            {
                item.TaskExtends = taskExtendDatas;

                foreach (var itemExtend in taskExtendDatas)
                {
                    var taskkExtendAttachmentDatas = (await connection.QueryAsync<TaskExtendAttachmentMapping>(TaskExtendAttachmentMappingSqlQueries.QueryGetByTaskExtendId, new { TaskExtendId = itemExtend.Id })).ToList();

                    if (taskkExtendAttachmentDatas.Any()) itemExtend.TaskExtendAttachmentMappings = taskkExtendAttachmentDatas;
                }
            }

            var taskAttachmentDatas = (await connection.QueryAsync<TaskAttachmentMappingDTO>(TaskAttachmentMappingSqlQueries.QueryGetByTaskManagementId, new { TaskManagementId = item.Id })).ToList();
            if (taskAttachmentDatas.Any())
            {
                foreach (var itemTaskAttachment in taskAttachmentDatas)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = itemTaskAttachment.AttachmentFileId });

                    if (findAttachment != null)
                    {
                        itemTaskAttachment.Description = findAttachment.Description;
                    }
                }

                item.TaskAttachmentMappings = taskAttachmentDatas;
            }

            if (item.DocumentInternalTextId.HasValue)
            {
                var documentsInternalText = (await connection.QueryFirstOrDefaultAsync<DocumentsInternalTextDTO>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = item.DocumentInternalTextId }));
                if (documentsInternalText != null) item.DocumentsInternalText = documentsInternalText;
            }

            if (item.AppId.HasValue && item.ItemId.HasValue)
            {
                var app = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = item.AppId.Value });

                if (app != null && !string.IsNullOrEmpty(app.AppCode))
                {
                    item.ReferenceCode = await connection.QueryFirstOrDefaultAsync<string>($@"SELECT ReferenceCode FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
                    item.StatusActionApp = await connection.QueryFirstOrDefaultAsync<int>($@"SELECT Status FROM dbo.{app.AppCode} WHERE Id = @ItemId", new { ItemId = item.ItemId.Value });
                    item.AppCode = app.AppCode;
                }
            }
        }

        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = userId })).ToList();

        var isAdmin = roles.Any(x => x.IsAdmin == true);

        var userMappings = (await connection.QueryAsync<TaskDepartmentMappingDTO>(TaskDepartmentSqlQueries.GetByUserId, new { UserId = userId })).ToList();

        if (isAdmin)
        {
            var treeAdmin = BuildTaskTree(allTasks);
            return new Pagination().HandleGetAllRespond(
                pageNumber,
                pageSize,
                treeAdmin,
                treeAdmin.Count
            );
        }

        var rootProjects = allTasks
            .Where(t => t.ParentTaskId == null && t.CreatedById == userId)
            .Select(t => t.Id)
            .ToList();

        var tasksInProjects = allTasks
            .Where(t => t.ParentTaskId != null && rootProjects.Contains(GetRootParentId(allTasks, t.Id)))
            .ToList();

        var visibleTasks = allTasks
            .Where(task =>
                task.CreatedById == userId ||
                userMappings.Any(m => m.TaskManagementId == task.Id) ||
                tasksInProjects.Any(p => p.Id == task.Id)
            )
            .Distinct()
            .ToList();

        var visibleTree = BuildTaskTree(visibleTasks);

        return new Pagination().HandleGetAllRespond(
            pageNumber,
            pageSize,
            visibleTree.Select(u => u.Adapt<TaskManagementDTO>()),
            visibleTree.Count
        );
    }

    public async Task<TemplateApi<TaskManagementLogDTO>> GetAllByTaskIdAsync(int pageNumber, int pageSize, Guid taskId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<TaskManagementLog>(TaskManagementLogQueries.QueryGetAllTaskLog, new { IdTaskManagement = taskId })).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<TaskManagementLogDTO>()), datas.Count);
    }

    public async Task<TemplateApi<TaskDepartmentMappingDTO>> GetByTaskManagementDepartmentMappings(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<TaskDepartmentMapping>(TaskDepartmentSqlQueries.GetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<TaskDepartmentMappingDTO>()), datas.Count);
    }



    public async Task<TemplateApi<TaskManagementDTO>> InsertAsync(TaskManagementDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (!model.FromDate.HasValue || !model.ToDate.HasValue)
            {
                throw new Exception("Vui lòng nhập đầy đủ ngày bắt đầu và ngày kết thúc.");
            }
            else
            {
                if (model.FromDate.Value > model.ToDate.Value)
                {
                    throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                }
                else if (model.FromDate.Value.Date < DateTime.Now.Date)
                {
                    throw new Exception("Ngày bắt đầu không được nhỏ hơn ngày hiện tại.");
                }
            }


            model.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "TaskManagement", "T");

            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(TaskManagementSqlQueries.QueryInsert, model, tran);

            if (model.TaskDepartmentMappings != null && model.TaskDepartmentMappings.Any())
            {
                foreach (var taskDepartmentMapping in model.TaskDepartmentMappings)
                {
                    var findUserAssign = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = taskDepartmentMapping.UserId }, tran);

                    if (findUserAssign == null)
                    {
                        throw new Exception(@"Không tìm thấy người dùng hỗ trợ.");
                    }

                    var findUnitByUserAssign = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetByIdUnit, new { Id = findUserAssign.UnitId }, tran);

                    if (findUnitByUserAssign == null)
                    {
                        throw new Exception(@"Có người dùng chưa gán đơn vị/phòng ban.");
                    }

                    var addTaskDepartmentMapping = new TaskDepartmentMapping()
                    {
                        Id = Guid.NewGuid(),
                        DepartmentId = findUnitByUserAssign.Id,
                        TaskManagementId = model.Id,
                        UserId = findUserAssign.Id,
                        IsCoordinated = taskDepartmentMapping.IsCoordinated,
                        IsProcessed = taskDepartmentMapping.IsProcessed,
                    };

                    await _auditService.SetAuditFields(addTaskDepartmentMapping, idUserCurrent, true);

                    await connection.ExecuteAsync(TaskDepartmentSqlQueries.QueryInsert, addTaskDepartmentMapping, tran);

                    await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
                    {
                        Id = Guid.NewGuid(),
                        TaskManagementId = model.Id,
                        UserId = taskDepartmentMapping.UserId,
                        SenderId = model.CreatedById,
                        Title = $"[Công việc] - {model.Name}",
                        MainContent = $"Bạn vừa được tham gia với vai trò hỗ trợ vào dự án công việc: {model.Name}",
                        Url = $"/admin/QUAN_LY_CONG_VIEC_HE_THONG",
                        IsRead = false,
                        CreatedDate = DateTime.Now
                    }, transaction: tran);
                }
            }

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng TaskManagement",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "TaskManagement",
                IsSuccess = true,
                WithId = model.Id
            };

            await AddHistory(connection, tran, model.Id, TaskManagementHistoriesType.CREATE, model.PercentCompleted, null, model.Status!, model.Content!, idUserCurrent);

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            if (model.AttachmentFileIds != null && model.AttachmentFileIds.Any())
            {
                foreach (var attachmentFileId in model.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);
                    if (findAttachment != null)
                    {
                        var newDocumentAttachmentMapping = new TaskAttachmentMapping()
                        {
                            Id = Guid.NewGuid(),
                            AttachmentFileId = findAttachment.Id,
                            TaskManagementId = model.Id,
                            Type = 1
                        };

                        await _auditService.SetAuditFields(newDocumentAttachmentMapping, idUserCurrent, true);

                        await connection.ExecuteAsync(TaskAttachmentMappingSqlQueries.QueryInsert, newDocumentAttachmentMapping, tran);
                    }
                }
            }


            tran.Commit();
            return new TemplateApi<TaskManagementDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TaskManagementDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<TaskManagementLogDTO>> InsertLogAsync(TaskManagementLogDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(TaskManagementLogQueries.InsertLog, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng TaskManagement",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "TaskManagement",
                IsSuccess = true,
                WithId = model.Id
            };

            tran.Commit();
            return new TemplateApi<TaskManagementLogDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TaskManagementLogDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> UpdateAsync(TaskManagementDTO args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (!args.FromDate.HasValue || !args.ToDate.HasValue)
            {
                throw new Exception("Vui lòng nhập đầy đủ ngày bắt đầu và ngày kết thúc.");
            }
            else
            {
                if (args.FromDate.Value > args.ToDate.Value)
                {
                    throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                }
                else if (args.FromDate.Value.Date < DateTime.Now.Date)
                {
                    throw new Exception("Ngày bắt đầu không được nhỏ hơn ngày hiện tại.");
                }
            }

            var findCurrentTask = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetById, new { Id = args.Id }, tran);

            if (findCurrentTask == null)
            {
                throw new Exception(@"Không tìm thấy công việc hiện tại.");
            }
            else if (findCurrentTask.MainAssigneeId != idUserCurrent && findCurrentTask.CreatedById != idUserCurrent)
            {
                throw new Exception(@"Bạn không có quyền chỉnh sửa.");
            }
            else if (findCurrentTask.Status == StatusConst.Task.COMPLETED)
            {
                throw new Exception("Công việc này đã hoàn thành rồi nên không thể chỉnh sửa!");
            }

            if (args.FromDate.HasValue)
            {
                findCurrentTask.FromDate = args.FromDate.Value;
            }

            if (args.ToDate.HasValue)
            {
                findCurrentTask.ToDate = args.ToDate.Value;
            }

            findCurrentTask.Name = args.Name;
            findCurrentTask.Type = args.Type;
            findCurrentTask.FromDate = args.FromDate;
            findCurrentTask.ToDate = args.ToDate;
            findCurrentTask.ClassifyId = args.ClassifyId;
            findCurrentTask.CriticalLevel = args.CriticalLevel;
            findCurrentTask.Content = args.Content;
            findCurrentTask.Hour = args.Hour;
            findCurrentTask.MainAssigneeId = args.MainAssigneeId;

            await connection.ExecuteAsync(TaskManagementSqlQueries.QueryUpdate, new
            {
                Id = findCurrentTask.Id,
                Name = findCurrentTask.Name,
                Type = findCurrentTask.Type,
                FromDate = findCurrentTask.FromDate,
                ToDate = findCurrentTask.ToDate,
                MainAssigneeId = findCurrentTask.MainAssigneeId,
                ClassifyId = findCurrentTask.ClassifyId,
                CriticalLevel = findCurrentTask.CriticalLevel,
                Content = findCurrentTask.Content,
                Hour = findCurrentTask.Hour,
                Status = findCurrentTask.Status,
                Modified = DateTime.Now,
                ModifiedById = idUserCurrent,
                ModifiedBy = fullName,
                ModifiedByFullName = fullName,
            }, tran);

            if (args.TaskDepartmentMappings != null && args.TaskDepartmentMappings.Any())
            {
                var oldDepartmentMapping = await connection.QueryAsync<TaskDepartmentMapping>(TaskDepartmentSqlQueries.GetByTaskManagementId, new { TaskManagementId = findCurrentTask.Id }, tran);

                if (oldDepartmentMapping != null)
                {
                    foreach (var item in oldDepartmentMapping)
                    {
                        await connection.ExecuteAsync(TaskDepartmentSqlQueries.QueryDelete, new { Id = item.Id }, tran);
                    }
                }

                foreach (var taskDepartmentMapping in args.TaskDepartmentMappings)
                {
                    var findUserAssign = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = taskDepartmentMapping.UserId }, tran);

                    if (findUserAssign == null)
                    {
                        throw new Exception(MessageConst.NOT_FOUND_PROCESSOR);
                    }

                    await connection.ExecuteAsync(TaskDepartmentSqlQueries.QueryInsert, new TaskDepartmentMapping()
                    {
                        Id = Guid.NewGuid(),
                        TaskManagementId = findCurrentTask.Id,
                        UserId = findUserAssign.Id,
                        IsCoordinated = taskDepartmentMapping.IsCoordinated,
                        IsProcessed = taskDepartmentMapping.IsProcessed,
                        Created = DateTime.Now,
                        Modified = DateTime.Now,
                        CreatedById = idUserCurrent,
                        CreatedBy = fullName,
                        CreatedByFullName = fullName,
                        ModifiedById = idUserCurrent,
                        ModifiedBy = fullName,
                        ModifiedByFullName = fullName,
                    }, tran);
                }
            }

            if (args.AttachmentFileIds != null && args.AttachmentFileIds.Any())
            {
                var oldAttachmentFiles = await connection.QueryAsync<TaskAttachmentMappingDTO>(TaskAttachmentMappingSqlQueries.QueryGetByTaskManagementId, new { TaskManagementId = findCurrentTask.Id }, tran);
                if (oldAttachmentFiles != null)
                {
                    foreach (var item in oldAttachmentFiles) await connection.ExecuteAsync(TaskAttachmentMappingSqlQueries.QueryDelete, new { Id = item.Id }, tran);
                }

                foreach (var attachmentFileId in args.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);
                    if (findAttachment != null)
                    {
                        var newDocumentAttachmentMapping = new TaskAttachmentMapping()
                        {
                            Id = Guid.NewGuid(),
                            AttachmentFileId = findAttachment.Id,
                            TaskManagementId = findCurrentTask.Id,
                            Type = 1
                        };

                        await _auditService.SetAuditFields(newDocumentAttachmentMapping, idUserCurrent, true);

                        await connection.ExecuteAsync(TaskAttachmentMappingSqlQueries.QueryInsert, newDocumentAttachmentMapping, tran);
                    }
                }
            }

            tran.Commit();

            return new TemplateApi<TaskManagementDTO>(null, null, "Chỉnh sửa thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TaskManagementDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> ProcessTask(TaskManagementDTO args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            DateTime today = DateTime.Now.Date;

            var findCurrentTask = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetById, new { Id = args.Id }, tran);

            if (findCurrentTask == null)
            {
                throw new Exception(@"Không tìm thấy công việc hiện tại.");
            }
            else if (findCurrentTask.Status == StatusConst.Task.COMPLETED)
            {
                throw new Exception("Công việc này đã hoàn thành rồi nên không thể cập nhật tiến độ!");
            }

            var findExistTaskExtend = await connection.QueryFirstOrDefaultAsync<TaskExtend>(TaskExtendSqlQueries.GetUncompletedTaskExtendByTaskManagementId, new { TaskManagementId = findCurrentTask.Id }, tran);

            if (findExistTaskExtend != null)
            {
                throw new Exception(MessageConst.TASK_EXTEND_IS_EXISTS);
            }

            bool isChangePercentCompleted = findCurrentTask.PercentCompleted != null && args.PercentCompleted != null && findCurrentTask.PercentCompleted != args.PercentCompleted.Value ? true : false;

            if (findCurrentTask.PercentCompleted != null)
            {
                var listStatusValid = new List<string>() { StatusConst.Task.NEW, StatusConst.Task.VIEWED };

                if ((listStatusValid.Contains(findCurrentTask.Status) && args.PercentCompleted != null && args.PercentCompleted.Value > 0) ||
                    (findCurrentTask.PercentCompleted > 0 && listStatusValid.Contains(findCurrentTask.Status)))
                {
                    findCurrentTask.Status = StatusConst.Task.IN_PROCESS;
                    if (findCurrentTask.ParentTaskId != null && findCurrentTask.ParentTaskId.HasValue)
                    {
                        var parentTask = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetById, new { Id = findCurrentTask.ParentTaskId }, tran);

                        if (parentTask != null && parentTask.Status != StatusConst.Task.COMPLETED)
                        {
                            parentTask.Status = StatusConst.Task.IN_PROCESS;

                            await connection.ExecuteAsync(TaskManagementSqlQueries.QueryUpdateProcessTask, new
                            {
                                Id = parentTask.Id,
                                Content = parentTask.Content,
                                PercentCompleted = parentTask.PercentCompleted,
                                Status = parentTask.Status,
                                Modified = DateTime.Now,
                                ModifiedById = idUserCurrent,
                                ModifiedBy = fullName,
                                ModifiedByFullName = fullName,
                            }, tran);
                        }
                    }
                }
            }

            findCurrentTask.PercentCompleted = args.PercentCompleted ?? 0;


            var updatedItem = await connection.ExecuteAsync(TaskManagementSqlQueries.QueryUpdateProcessTask, new
            {
                Id = findCurrentTask.Id,
                Content = findCurrentTask.Content,
                PercentCompleted = findCurrentTask.PercentCompleted,
                Status = findCurrentTask.Status,
                Modified = DateTime.Now,
                ModifiedById = idUserCurrent,
                ModifiedBy = fullName,
                ModifiedByFullName = fullName,
            }, tran);

            var users = await connection.QueryAsync<NotificationDTO>(
                    @"SELECT *
                      FROM Notification 
                      WHERE AppId = @AppId",
                    new { AppId = args.Id },
                    transaction: tran
                );

            var distinctUsers = users.GroupBy(x => x.UserId).Select(g => g.First()).ToList();

            var userByIdUserCurrent = await connection.QueryFirstOrDefaultAsync<UserDTO>(
                    @"SELECT *
                      FROM dbo.[User]
                      WHERE Id = @Id",
                    new { Id = idUserCurrent },
                    transaction: tran
                );

            foreach (var user in distinctUsers)
            {
                await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
                {
                    Id = Guid.NewGuid(),
                    TaskManagementId = args.Id,
                    UserId = user.UserId,
                    SenderId = user.SenderId,
                    Title = user.Title,
                    MainContent = $"Công việc của bạn vừa được cập nhật tiến độ bởi {userByIdUserCurrent.FullName}",
                    Url = $"/admin/QUAN_LY_CONG_VIEC_HE_THONG",
                    IsRead = false,
                    CreatedDate = DateTime.Now
                }, transaction: tran);
            }


            if (isChangePercentCompleted) await AddHistory(connection, tran, findCurrentTask.Id, TaskManagementHistoriesType.UPDATE, findCurrentTask.PercentCompleted, null, findCurrentTask.Status!, args.Content!, idUserCurrent);

            if (args.AttachmentFileIds != null && args.AttachmentFileIds.Any())
            {
                foreach (var attachmentFileId in args.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);

                    if (findAttachment != null)
                    {
                        var newDocumentAttachmentMapping = new TaskAttachmentMapping()
                        {
                            Id = Guid.NewGuid(),
                            AttachmentFileId = findAttachment.Id,
                            TaskManagementId = findCurrentTask.Id,
                            Type = 1
                        };

                        await _auditService.SetAuditFields(newDocumentAttachmentMapping, idUserCurrent, true);

                        await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryUpdateDescription, new { Description = args.Content, Id = findAttachment.Id }, tran);

                        await connection.ExecuteAsync(TaskAttachmentMappingSqlQueries.QueryInsert, newDocumentAttachmentMapping, tran);
                    }
                }
            }

            tran.Commit();

            return new TemplateApi<TaskManagementDTO>(null, null, "Cập nhật tiến độ công việc thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TaskManagementDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> AssignTask(TaskManagementDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (!model.FromDate.HasValue || !model.ToDate.HasValue)
            {
                throw new Exception("Vui lòng nhập đầy đủ ngày bắt đầu và ngày kết thúc.");
            }
            else
            {
                if (model.FromDate.Value > model.ToDate.Value)
                {
                    throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                }
                else if (model.FromDate.Value.Date < DateTime.Now.Date)
                {
                    throw new Exception("Ngày bắt đầu không được nhỏ hơn ngày hiện tại.");
                }
            }


            var findCurrentTask = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetById, new { Id = model.ParentTaskId }, tran);

            var findCurrentTaskByAppId = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetByAppId, new { AppId = model.AppId }, tran);

            if (model.AppId != null)
            {
                if (findCurrentTaskByAppId != null)
                {
                    model.ParentTaskId = findCurrentTaskByAppId.Id;
                }
                else
                {
                    var listApp = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = model.AppId }, tran);
                    var taskManagement = model.Adapt<TaskManagementDTO>();
                    taskManagement.Name = listApp.AppName;
                    taskManagement.MainAssigneeId = new Guid("A47469CC-DE34-40BC-A6D4-8E301EB43709");
                    taskManagement.Id = Guid.NewGuid();
                    taskManagement.ItemId = null;
                    var result = await connection.ExecuteAsync(TaskManagementSqlQueries.QueryInsert, taskManagement, tran);
                    model.ParentTaskId = taskManagement.Id;
                }
            }

            if (findCurrentTask == null)
            {
                throw new Exception(@"Không tìm thấy công việc hiện tại.");
            }
            else if (findCurrentTask.MainAssigneeId != idUserCurrent && findCurrentTask.CreatedById != idUserCurrent && (!model.AppId.HasValue) && (!model.ItemId.HasValue))
            {
                throw new Exception(@"Bạn không có quyền giao công việc.");
            }
            else if (findCurrentTask.Status == StatusConst.Task.COMPLETED)
            {
                throw new Exception("Công việc này đã hoàn thành rồi nên không thể giao việc thêm!");
            }

            var findExistTaskExtend = await connection.QueryFirstOrDefaultAsync<TaskExtend>(TaskExtendSqlQueries.GetUncompletedTaskExtendByTaskManagementId, new { TaskManagementId = findCurrentTask.Id }, tran);

            if (findExistTaskExtend != null)
            {
                throw new Exception(MessageConst.TASK_EXTEND_IS_EXISTS);
            }

            var refNumber = await _referenceService.GenerateAsync(connection, tran, "TaskManagement", "T");

            model.ReferenceNumber = refNumber;

            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(TaskManagementSqlQueries.QueryInsert, model, tran);

            if (model.TaskDepartmentMappings != null && model.TaskDepartmentMappings.Any())
            {
                foreach (var taskDepartmentMapping in model.TaskDepartmentMappings)
                {
                    var findUserAssign = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = taskDepartmentMapping.UserId }, tran);

                    if (findUserAssign == null)
                    {
                        throw new Exception(@"Không tìm thấy người dùng hỗ trợ.");
                    }

                    var findUnitByUserAssign = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetByIdUnit, new { Id = findUserAssign.UnitId }, tran);

                    if (findUnitByUserAssign == null)
                    {
                        throw new Exception(@"Có người dùng chưa gán đơn vị/phòng ban.");
                    }

                    var addTaskDepartmentMapping = new TaskDepartmentMapping()
                    {
                        Id = Guid.NewGuid(),
                        DepartmentId = findUnitByUserAssign.Id,
                        TaskManagementId = model.Id,
                        UserId = findUserAssign.Id,
                        IsCoordinated = taskDepartmentMapping.IsCoordinated,
                        IsProcessed = taskDepartmentMapping.IsProcessed
                    };

                    await _auditService.SetAuditFields(addTaskDepartmentMapping, idUserCurrent, true);

                    await connection.ExecuteAsync(TaskDepartmentSqlQueries.QueryInsert, addTaskDepartmentMapping, tran);

                    await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
                    {
                        Id = Guid.NewGuid(),
                        TaskManagementId = model.Id,
                        UserId = taskDepartmentMapping.UserId,
                        SenderId = model.CreatedById,
                        Title = $"[Công việc] - {model.Name}",
                        MainContent = $"Bạn vừa được giao công việc: {model.Name}",
                        Url = $"/admin/QUAN_LY_CONG_VIEC_HE_THONG",
                        IsRead = false,
                        CreatedDate = DateTime.Now
                    }, transaction: tran);
                }
            }


            if (model.AttachmentFileIds != null && model.AttachmentFileIds.Any())
            {
                foreach (var attachmentFileId in model.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);
                    if (findAttachment != null)
                    {
                        var newDocumentAttachmentMapping = new TaskAttachmentMapping()
                        {
                            Id = Guid.NewGuid(),
                            AttachmentFileId = findAttachment.Id,
                            TaskManagementId = model.Id,
                            Type = 1
                        };

                        await _auditService.SetAuditFields(newDocumentAttachmentMapping, idUserCurrent, true);

                        await connection.ExecuteAsync(TaskAttachmentMappingSqlQueries.QueryInsert, newDocumentAttachmentMapping, tran);
                    }
                }
            }

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng TaskManagement",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "TaskManagement",
                IsSuccess = true,
                WithId = model.Id
            };

            await AddHistory(connection, tran, model.Id, TaskManagementHistoriesType.ASSIGN_TASK, null, null, model.Status!, model.Content!, idUserCurrent);

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<TaskManagementDTO>(null, null, "Giao công việc thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TaskManagementDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> ExtendTasks(ExtendTaskArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (args is null)
            {
                throw new Exception(MessageConst.NOT_FOUND_PARAM);
            }

            if (args.TaskManagementId == Guid.Empty)
            {
                throw new Exception(MessageConst.CANNOT_FIND_ID);
            }
            else if (!args.ToDate.HasValue)
            {
                throw new Exception("Ngày gia hạn không được để trống!");
            }
            else if (args.ToDate.Value.Date < DateTime.Now.Date)
            {
                throw new Exception("Ngày gia hạn không được nhỏ hơn ngày hiện tại!");
            }

            var findTask = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetById, new { Id = args.TaskManagementId }, tran);

            if (findTask == null)
            {
                throw new Exception(MessageConst.CANNOT_FIND_ID);
            }
            else if (args.ToDate.HasValue && args.ToDate.Value <= findTask.ToDate!.Value)
            {
                throw new Exception("Ngày gia hạn phải sau ngày kết thúc");
            }
            else if (findTask.Status == StatusConst.Task.COMPLETED)
            {
                throw new Exception("Công việc này đã hoàn thành rồi!");
            }
            else if (string.IsNullOrEmpty(args.Content))
            {
                throw new Exception("Vui lòng nhập nội dung gia hạn!");
            }
            else if (args.ToDate.Value.Date < findTask.ToDate!.Value.Date)
            {
                throw new Exception("Ngày gia hạn không được bé hơn ngày kết thúc công việc này!");
            }



            var findExistTaskExtend = await connection.QueryFirstOrDefaultAsync<TaskExtend>(TaskExtendSqlQueries.GetUncompletedTaskExtendByTaskManagementId, new { TaskManagementId = findTask.Id }, tran);

            if (findExistTaskExtend != null)
            {
                throw new Exception(MessageConst.TASK_EXTEND_IS_EXISTS);
            }

            var newExtendTask = new TaskExtend();
            newExtendTask.Id = Guid.NewGuid();
            newExtendTask.ToDate = args.ToDate!.Value;
            newExtendTask.Note = args.Content;
            newExtendTask.NumberOfDaysIncurred = args.NumberOfDaysIncurred;
            newExtendTask.TaskManagementId = args.TaskManagementId;
            newExtendTask.AssignToUserId = findTask.CreatedById;
            newExtendTask.Created = DateTime.Now;
            newExtendTask.Modified = DateTime.Now;
            newExtendTask.CreatedById = idUserCurrent;
            newExtendTask.ModifiedById = idUserCurrent;
            newExtendTask.CreatedBy = fullName;
            newExtendTask.ModifiedBy = fullName;
            newExtendTask.CreatedByFullName = fullName;
            newExtendTask.ModifiedByFullName = fullName;

            await connection.ExecuteAsync(TaskExtendSqlQueries.InsertTaskExtend, newExtendTask, tran);

            await AddHistory(connection, tran, findTask.Id, TaskManagementHistoriesType.EXTEND_TO_DATE, null, args.ToDate, findTask.Status!, args.Content!, idUserCurrent);

            await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
            {
                Id = Guid.NewGuid(),
                TaskManagementId = findTask.Id,
                UserId = findTask.CreatedById,
                SenderId = idUserCurrent,
                Title = $"[Công việc] - {findTask.Name}",
                MainContent = $"Bạn có yêu cầu gia hạn cần phê duyệt ở công việc: {findTask.Name}",
                Url = $"/admin/QUAN_LY_CONG_VIEC_HE_THONG",
                IsRead = false,
                CreatedDate = DateTime.Now
            }, transaction: tran);

            if (args.AttachmentFileIds != null && args.AttachmentFileIds.Any())
            {
                foreach (var attachmentFileId in args.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);

                    if (findAttachment != null)
                    {
                        TaskExtendAttachmentMapping taskExtendAttachment = new TaskExtendAttachmentMapping()
                        {
                            Id = Guid.NewGuid(),
                            AttachmentFileId = findAttachment.Id,
                            TaskExtendId = newExtendTask.Id
                        };

                        var newDocumentAttachmentMapping = new TaskAttachmentMapping()
                        {
                            Id = Guid.NewGuid(),
                            AttachmentFileId = findAttachment.Id,
                            TaskManagementId = newExtendTask.TaskManagementId,
                            Type = 1
                        };

                        await _auditService.SetAuditFields(taskExtendAttachment, idUserCurrent, true);

                        await _auditService.SetAuditFields(newDocumentAttachmentMapping, idUserCurrent, true);

                        await connection.ExecuteAsync(TaskExtendAttachmentMappingSqlQueries.QueryInsert, taskExtendAttachment, tran);

                        await connection.ExecuteAsync(TaskAttachmentMappingSqlQueries.QueryInsert, newDocumentAttachmentMapping, tran);

                        await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryUpdateDescription, new { Description = args.Content, Id = findAttachment.Id }, tran);
                    }
                }
            }

            tran.Commit();

            return new TemplateApi<TaskManagementDTO>(null, null, "Gửi gia hạn công việc thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TaskManagementDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> ApproveExtendTask(ApproveExtendTaskArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (args is null)
            {
                throw new Exception(MessageConst.NOT_FOUND_PARAM);
            }

            if (args.TaskManagementId == Guid.Empty)
            {
                throw new Exception(MessageConst.CANNOT_FIND_ID);
            }
            else if (!args.ApproverExtendToDate.HasValue)
            {
                throw new Exception("Cho phép gia hạn đến ngày không được để trống!");
            }
            else if (args.ApproverExtendToDate.Value.Date < DateTime.Now.Date)
            {
                throw new Exception("Cho phép gia hạn đến ngày không được bé hơn ngày hiện tại!");
            }

            var findTask = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetById, new { Id = args.TaskManagementId }, tran);

            if (findTask == null)
            {
                throw new Exception(MessageConst.CANNOT_FIND_ID);
            }
            else if (findTask.Status == StatusConst.Task.COMPLETED)
            {
                throw new Exception("Công việc này đã hoàn thành!");
            }
            else if (args.ApproverExtendToDate.Value.Date < findTask.ToDate!.Value.Date)
            {
                throw new Exception("Cho phép gia hạn đến ngày không được bé hơn ngày kết thúc công việc này!");
            }

            var findTaskExtend = await connection.QueryFirstOrDefaultAsync<TaskExtend>(TaskExtendSqlQueries.GetUnapprovedTaskExtendByTaskManagementId, new { TaskManagementId = findTask.Id }, tran);

            if (findTaskExtend == null)
            {
                throw new Exception(MessageConst.NOT_FOUND_ITEM);
            }
            else if (findTaskExtend.IsCompleted == true)
            {
                throw new Exception("Gia hạn của phiếu này đã được duyệt!");
            }

            findTaskExtend.ApproverExtendToDate = args.ApproverExtendToDate;
            findTaskExtend.ApproverNote = args.ApproverNote;
            findTaskExtend.IsApproved = args.IsApproved;
            findTaskExtend.IsCompleted = true;

            await connection.ExecuteAsync(TaskExtendSqlQueries.QueryUpdateTaskExtend, findTaskExtend, tran);

            if (args.IsApproved)
            {
                await connection.ExecuteAsync(TaskManagementSqlQueries.QueryUpdateToDate, new
                {
                    Id = findTask.Id,
                    ToDate = args.ApproverExtendToDate != null && args.ApproverExtendToDate.HasValue ? args.ApproverExtendToDate : findTaskExtend.ToDate,
                    Modified = DateTime.Now,
                    ModifiedById = idUserCurrent,
                    ModifiedBy = fullName,
                    ModifiedByFullName = fullName,
                }, tran);
            }

            await AddHistory(connection, tran, findTask.Id, args.IsApproved ? TaskManagementHistoriesType.APPROVE_EXTEND_TO_DATE : TaskManagementHistoriesType.REJECT_EXTEND_TO_DATE, null, args.ApproverExtendToDate, findTask.Status!, args.ApproverNote!, idUserCurrent);

            await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
            {
                Id = Guid.NewGuid(),
                TaskManagementId = findTask.Id,
                UserId = findTaskExtend.CreatedById ?? Guid.Empty,
                SenderId = idUserCurrent,
                Title = $"[Công việc] - {findTask.Name}",
                MainContent = args.IsApproved ? $"Gia hạn công việc của bạn đã được phê duyệt: {findTask.Name}" : $"Gia hạn công việc của bạn đã bị từ chối: {findTask.Name}",
                Url = $"/admin/QUAN_LY_CONG_VIEC_HE_THONG",
                IsRead = false,
                CreatedDate = DateTime.Now
            }, transaction: tran);

            tran.Commit();

            var message = args.IsApproved ? "Gia hạn đã được phê duyệt thành công." : "Gia hạn đã bị từ chối.";

            return new TemplateApi<TaskManagementDTO>(null, null, message, true, 0, 0, 0, 0);

        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TaskManagementDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> UpdateStatusTask(UpdateStatusTaskArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (args is null)
            {
                throw new Exception(MessageConst.NOT_FOUND_PARAM);
            }
            if (args.Id == Guid.Empty)
            {
                throw new Exception(MessageConst.CANNOT_FIND_ID);
            }

            var findTask = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetById, new { Id = args.Id }, tran);

            if (findTask == null)
            {
                throw new Exception(MessageConst.CANNOT_FIND_ID);
            }
            else if (findTask.Status == StatusConst.Task.COMPLETED)
            {
                throw new Exception("Công việc này đã hoàn thành rồi!");
            }

            var findExistTaskExtend = await connection.QueryFirstOrDefaultAsync<TaskExtend>(TaskExtendSqlQueries.GetUncompletedTaskExtendByTaskManagementId, new { TaskManagementId = findTask.Id }, tran);

            if (findExistTaskExtend != null)
            {
                throw new Exception(MessageConst.TASK_EXTEND_IS_EXISTS);
            }

            var statusInvalid = new List<string>()
            {
                StatusConst.Task.VIEWED,
                StatusConst.Task.REPORTING,
                StatusConst.Task.COMPLETED,
                StatusConst.Task.IN_PROCESS
            };

            if (!statusInvalid.Contains(args.Status))
            {
                throw new Exception(MessageConst.PARAM_INVALID_FOR_THIS_ACTION);
            }

            findTask.Status = args.Status;

            if (findTask.Status.Equals(StatusConst.Task.COMPLETED))
                findTask.PercentCompleted = 100;

            await connection.ExecuteAsync(TaskManagementSqlQueries.QueryUpdateStatus, new
            {
                Id = findTask.Id,
                Status = findTask.Status,
                PercentCompleted = findTask.PercentCompleted,
                Modified = DateTime.Now,
                ModifiedById = idUserCurrent,
                ModifiedBy = fullName,
                ModifiedByFullName = fullName,
            }, tran);

            var users = await connection.QueryAsync<NotificationDTO>(
                    @"SELECT  *
                      FROM Notification 
                      WHERE AppId = @AppId",
                    new { AppId = args.Id },
                    transaction: tran
                );

            var distinctUsers = users.GroupBy(x => x.UserId).Select(g => g.First()).ToList();

            foreach (var user in distinctUsers)
            {
                await connection.ExecuteAsync(NotificationSqlQueries.QueryInsertNotification, new NotificationDTO
                {
                    Id = Guid.NewGuid(),
                    TaskManagementId = args.Id,
                    UserId = user.UserId,
                    SenderId = user.SenderId,
                    Title = user.Title,
                    MainContent = $"Công việc của bạn đã hoàn thành",
                    Url = $"/admin/QUAN_LY_CONG_VIEC_HE_THONG",
                    IsRead = false,
                    CreatedDate = DateTime.Now
                }, transaction: tran);
            }

            await AddHistory(connection, tran, findTask.Id, TaskManagementHistoriesType.UPDATE, findTask.PercentCompleted, null, findTask.Status, null, idUserCurrent);

            tran.Commit();

            return new TemplateApi<TaskManagementDTO>(null, null, "Kết thúc công việc thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TaskManagementDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> UpdateScaleTask(UpdateScaleTaskArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            await connection.ExecuteAsync(TaskManagementSqlQueries.QueryUpdateScale, new
            {
                Id = args.Id,
                Scale = args.Scale,
                Modified = DateTime.Now,
                ModifiedById = idUserCurrent,
                ModifiedBy = fullName,
                ModifiedByFullName = fullName,
            }, tran);


            tran.Commit();

            return new TemplateApi<TaskManagementDTO>(null, null, "Đánh giá thang điểm công việc thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TaskManagementDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<TaskManagementHistoryDTO>> GetTaskManagementHistories(Guid taskManagementId, int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var taskManagement = await connection.QueryFirstOrDefaultAsync<TaskManagement>(TaskManagementSqlQueries.GetById, new { Id = taskManagementId }, transaction: tran);

            if (taskManagement != null)
            {
                if (taskManagement.Status == StatusConst.Task.NEW)
                {
                    taskManagement.Status = StatusConst.Task.VIEWED;

                    await connection.ExecuteAsync(TaskManagementSqlQueries.QueryUpdate, taskManagement, tran);
                }

            }

            var datas = (await connection.QueryAsync<TaskManagementHistoryDTO>(TaskManagementHistorySqlQueries.QueryGetByTaskManagementId, new { TaskManagementId = taskManagementId }, transaction: tran)).ToList();

            tran.Commit();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<TaskManagementHistoryDTO>()), datas.Count);

        }
        catch (Exception ex)
        {
            tran.Rollback();
            throw;
        }
    }

    public Task<TemplateApi<TaskManagementDTO>> CreateTask(AssignTaskArgs args)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<TaskManagementDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TaskManagementDTO> GetById(Guid Id)
    {
        throw new NotImplementedException();
    }

    public Task<List<TaskManagementDTO>> GetTaskByParentTaskId(Guid parentTaskId)
    {
        throw new NotImplementedException();
    }
    public Task<TemplateApi<TaskManagementDTO>> UpdateTask(AssignTaskArgs args, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<TaskManagementDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var allDeleteIds = new List<Guid>();
            foreach (var taskId in ids)
            {
                if (taskId == Guid.Parse("a0b71bee-e450-416b-9845-556f007b3283"))
                {
                    return new TemplateApi<TaskManagementDTO>(null, null, "Không được xóa công việc nội bộ!", false, 0, 0, 0, 0);
                }
            }

            foreach (var taskId in ids)
            {
                var listDelete = (await connection.QueryAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetAllChildrenByIdRoot, new { ParentId = taskId }, tran)).ToList();

                allDeleteIds.AddRange(listDelete.Select(x => x.Id));

                allDeleteIds.Add(taskId);
            }

            await connection.ExecuteAsync(
                TaskManagementSqlQueries.QueryDeleteTaskManagement,
                new { Ids = allDeleteIds.Distinct().ToList() }, tran);

            var diaries = ids.Select(item => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng TaskManagement",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "TaskManagement",
                IsSuccess = true,
                WithId = item
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);




            tran.Commit();
            return new TemplateApi<TaskManagementDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<TaskManagementDTO>> RemoveTaskAttachmentMappingAsync(List<Guid> ids, string uploadedFilesFolder, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (Guid id in ids)
            {
                var taskAttachmentMapping = await connection.QueryFirstOrDefaultAsync<TaskAttachmentMapping>(TaskAttachmentMappingSqlQueries.QueryGetById, new { Id = id }, tran);

                if (taskAttachmentMapping != null)
                {
                    await connection.ExecuteAsync(TaskAttachmentMappingSqlQueries.QueryDelete, new { Id = id }, tran);

                    var dataAttachmentFile = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = taskAttachmentMapping.AttachmentFileId }, transaction: tran);

                    if (dataAttachmentFile != null)
                    {
                        await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryDelete, new { Id = taskAttachmentMapping.AttachmentFileId }, tran);

                        string filePath = Path.Combine(uploadedFilesFolder, dataAttachmentFile.FileUniqueName ?? string.Empty);

                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                    }
                }
            }

            tran.Commit();
            return new TemplateApi<TaskManagementDTO>(null, null, "Thao tác xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }



    private async Task AddHistory(IDbConnection connection, IDbTransaction tran, Guid taskManagementId, string type, int? percentCompleted, DateTimeOffset? extendToDate, string status, string note, Guid idUserCurrent)
    {
        var addLog = new TaskManagementHistory()
        {
            Id = Guid.NewGuid(),
            TaskManagementId = taskManagementId,
            Type = type
        };
        if (percentCompleted != null && percentCompleted.HasValue) addLog.PercentCompleted = percentCompleted;
        if (!string.IsNullOrEmpty(status)) addLog.Status = status;
        if (!string.IsNullOrEmpty(note)) addLog.Note = note;
        if (extendToDate != null) addLog.ExtendToDate = extendToDate;

        await _auditService.SetAuditFields(addLog, idUserCurrent, true);

        await connection.ExecuteAsync(TaskManagementHistorySqlQueries.QueryInsertTaskManagementHistory, addLog, tran);
    }

    //private async Task UpdateParentPercentCompleted(IDbConnection connection, IDbTransaction tran, Guid? parentTaskId, Guid idUserCurrent, string fullName)
    //{
    //    if (parentTaskId == null) return;

    //    // Lấy parent
    //    var parentTask = await connection.QueryFirstOrDefaultAsync<TaskManagementDTO>(TaskManagementSqlQueries.GetById, new { Id = parentTaskId }, tran);
    //    if (parentTask == null) return;

    //    // Lấy tất cả task con của parent
    //    var children = (await connection.QueryAsync<TaskManagementDTO>(
    //        TaskManagementSqlQueries.GetChildrenByParentId,
    //        new { ParentTaskId = parentTask.Id },
    //        tran
    //    )).ToList();

    //    if (!children.Any()) return;

    //    // Trung bình cộng PercentCompleted của các con
    //    parentTask.PercentCompleted = (int)children.Average(c => c.PercentCompleted ?? 0);

    //    if (parentTask.PercentCompleted >= 100)
    //    {
    //        parentTask.Status = StatusConst.Task.COMPLETED;
    //    }

    //    // Cập nhật DB
    //    await connection.ExecuteAsync(TaskManagementSqlQueries.QueryUpdateProcessTask, new
    //    {
    //        Id = parentTask.Id,
    //        Content = parentTask.Content,
    //        PercentCompleted = parentTask.PercentCompleted,
    //        Status = parentTask.Status,
    //        Modified = DateTime.Now,
    //        ModifiedById = idUserCurrent,
    //        ModifiedBy = fullName,
    //        ModifiedByFullName = fullName
    //    }, tran);

    //    await AddHistory(connection, tran, parentTask.Id, TaskManagementHistoriesType.UPDATE, parentTask.PercentCompleted, null, parentTask.Status!, null, idUserCurrent);

    //    // Đệ quy lên cấp trên nữa nếu có
    //    await UpdateParentPercentCompleted(connection, tran, parentTask.ParentTaskId, idUserCurrent, fullName);
    //}

    public async Task<TemplateApi<TaskManagementDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<TaskManagement>(TaskManagementSqlQueries.GetAll))
            .ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            datas.Select(u => u.Adapt<TaskManagementDTO>()),
            datas.Count);
    }


    #endregion

    #region Helper functions
    private Guid GetRootParentId(List<TaskManagementDTO> allTasks, Guid taskId)
    {
        var current = allTasks.FirstOrDefault(t => t.Id == taskId);
        while (current != null && current.ParentTaskId != null)
        {
            current = allTasks.FirstOrDefault(t => t.Id == current.ParentTaskId);
        }
        return current?.Id ?? taskId;
    }

    private List<TaskManagementDTO> BuildTaskTree(List<TaskManagementDTO> flatList)
    {
        var lookup = flatList.ToDictionary(x => x.Id, x => x);

        foreach (var item in flatList)
        {
            if (item.ParentTaskId != null && lookup.ContainsKey(item.ParentTaskId.Value))
            {
                var parent = lookup[item.ParentTaskId.Value];
                parent.Children ??= new List<TaskManagementDTO>();
                parent.Children.Add(item);
            }
        }

        var roots = flatList.Where(x => x.ParentTaskId == null || !lookup.ContainsKey(x.ParentTaskId.Value)).ToList();

        void CleanNullChildren(IEnumerable<TaskManagementDTO> nodes)
        {
            foreach (var n in nodes)
            {
                if (n.Children != null && n.Children.Count == 0)
                    n.Children = null;

                if (n.Children != null)
                    CleanNullChildren(n.Children);
            }
        }

        CleanNullChildren(roots);
        return roots;
    }

    private static List<TaskManagementDTO> GetAllParents(List<TaskManagementDTO> allTasks, TaskManagementDTO task)
    {
        var result = new List<TaskManagementDTO>();
        var current = task;

        while (current.ParentTaskId.HasValue)
        {
            var parent = allTasks.FirstOrDefault(x => x.Id == current.ParentTaskId.Value);
            if (parent == null) break;

            result.Add(parent);
            current = parent;
        }

        return result;
    }


    private List<TaskManagementDTO> GetAllDescendants(Guid parentId, List<TaskManagementDTO> allTasks)
    {
        var descendants = new List<TaskManagementDTO>();
        var children = allTasks.Where(x => x.ParentTaskId == parentId).ToList();

        foreach (var child in children)
        {
            descendants.Add(child);
            descendants.AddRange(GetAllDescendants(child.Id, allTasks));
        }

        return descendants;
    }

    #endregion

}

