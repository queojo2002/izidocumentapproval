using Dapper;
using DPD.HR.Application.Queries.Queries;
using DPD.HumanResources.Interface.Interfaces;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace DPD.HR.Application.Implement.Repositories;

public class WorkflowStepRepository : IWorkflowStepRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;


    #endregion

    #region ===[ Constructor ]=================================================================

    public WorkflowStepRepository(IConfiguration configuration, IAuditService auditService)
    {
        _configuration = configuration;
        _auditService = auditService;
    }

    #endregion

    #region ===[ WorkflowStepRepository Methods ]==================================================

    public async Task<TemplateApi<WorkflowStepDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<WorkflowStepDTO>()), datas.Count);
    }

    public async Task<TemplateApi<WorkflowStepDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var unit = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByIdWorkflowStep, new { Id = id });
        if (unit == null)
        {
            return new TemplateApi<WorkflowStepDTO>(
            new WorkflowStepDTO(),
            null,
            null,
            false,
            0,
            0,
            0,
            0);
        }

        return new Pagination().HandleGetByIdRespond(unit.Adapt<WorkflowStepDTO>());
    }

    public Task<TemplateApi<WorkflowStepDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<WorkflowStepDTO>> UpdateOrderAsync(List<WorkflowStepDTO> models, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var workflowSteps = await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByIdsWorkflowStep, new { Ids = models.Select(e => e.Id).ToList() }, tran);

            if (workflowSteps != null)
            {
                var workflowInstances = (await connection.QueryAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByTemplateId, new { TemplateId = workflowSteps.Select(e => e.TemplateId).FirstOrDefault() }, tran)).ToList();

                if (workflowInstances != null)
                {
                    var workflowHistories = (await connection.QueryAsync<WorkflowHistory>(WorkflowHistorySqlQueries.QueryGetAllByIdsWorkFlowInstance, new { WorkFlowInstanceIds = workflowInstances.Select(e => e.Id) }, tran)).ToList();

                    if (workflowHistories.Any())
                    {
                        return new TemplateApi<WorkflowStepDTO>(null, null, "Mẫu này đã đi vào hoạt động, không thể chỉnh sửa!", false, 0, 0, 0, 0);
                    }
                }
            }

            for (int i = 0; i < models.Count; i++)
            {
                var step = models.OrderBy(e => e.StepOrder).ElementAt(i);

                await connection.ExecuteAsync("UPDATE WorkflowStep SET [StepOrder] = @StepOrder WHERE Id = @Id", new { StepOrder = i + 1, Id = step.Id }, tran);
            }


            var diaries = new List<Diary>();

            foreach (var step in models)
            {
                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật thứ tự WorkflowStep: {step.StepName} (Order = {step.StepOrder})",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật WorkflowStep",
                    Operation = "Update",
                    Table = "WorkflowStep",
                    IsSuccess = true,
                    WithId = step.Id
                };
                diaries.Add(diary);
            }

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();

            return new TemplateApi<WorkflowStepDTO>(null, null, "Cập nhật thứ tự bước thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<WorkflowStepDTO>> UpdateAsync(WorkflowStepDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var workflowStep = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByIdWorkflowStep, new { Id = model.Id }, tran);

            if (workflowStep == null)
            {
                return new TemplateApi<WorkflowStepDTO>(null, null, "Không tìm thấy bước xử lý cần cập nhật!", false, 0, 0, 0, 0);
            }

            var workflowInstances = (await connection.QueryAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByTemplateId, new { TemplateId = workflowStep.TemplateId }, tran)).ToList();

            if (workflowInstances.Any())
            {
                var workflowHistories = (await connection.QueryAsync<WorkflowHistory>(WorkflowHistorySqlQueries.QueryGetAllByIdsWorkFlowInstance, new { WorkFlowInstanceIds = workflowInstances.Select(e => e.Id) }, tran)).ToList();

                if (workflowHistories.Any())
                {
                    return new TemplateApi<WorkflowStepDTO>(null, null, "Mẫu này đã đi vào hoạt động, không thể chỉnh sửa!", false, 0, 0, 0, 0);
                }
            }

            var workflowStepModel = model.Adapt<WorkflowStep>();

            await _auditService.SetAuditFields(workflowStepModel, idUserCurrent, false);

            await connection.ExecuteAsync(WorkflowStepSqlQueries.QueryUpdate, workflowStepModel, tran);


            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bước WorkflowStep: {workflowStepModel.StepName} (Order = {workflowStepModel.StepOrder})",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật WorkflowStep",
                Operation = "Update",
                Table = "WorkflowStep",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<WorkflowStepDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<WorkflowStepDTO>> InsertAsync(WorkflowStepDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var workflowInstances = (await connection.QueryAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByTemplateId, new { TemplateId = model.TemplateId }, tran)).ToList();

            if (workflowInstances.Any())
            {
                var workflowHistories = (await connection.QueryAsync<WorkflowHistory>(WorkflowHistorySqlQueries.QueryGetAllByIdsWorkFlowInstance, new { WorkFlowInstanceIds = workflowInstances.Select(e => e.Id) }, tran)).ToList();

                if (workflowHistories.Any())
                {
                    return new TemplateApi<WorkflowStepDTO>(null, null, "Mẫu này đã đi vào hoạt động, không thể chỉnh sửa!", false, 0, 0, 0, 0);
                }
            }

            var maxOrder = await connection.ExecuteScalarAsync<int?>("SELECT MAX([StepOrder]) FROM WorkflowStep WHERE TemplateId = @TemplateId", new { TemplateId = model.TemplateId }, tran);

            model.Id = Guid.NewGuid();
            model.StepOrder = (maxOrder ?? 0) + 1;

            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(WorkflowStepSqlQueries.QueryInsert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm bước mới (Order = {model.StepOrder}) trong WorkflowStep.",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới WorkflowStep",
                Operation = "Create",
                Table = "WorkflowStep",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<WorkflowStepDTO>(null, null, "Thêm mới bước thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public Task<TemplateApi<WorkflowStepDTO>> HideByList(List<Guid> ids, bool isLock, Guid idUserCurrent,
        string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<WorkflowStepDTO>> GetAllByIdTemplate(int pageNumber, int pageSize, Guid idTemplate)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = idTemplate })).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<WorkflowStepDTO>()), datas.Count);
    }



    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<WorkflowStepDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            Guid templateId = Guid.Empty;

            foreach (var id in ids)
            {
                var workflowStep = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByIdWorkflowStep, new { Id = id }, tran);

                if (workflowStep == null)
                {
                    return new TemplateApi<WorkflowStepDTO>(null, null, "Không tìm thấy bước xử lý cần cập nhật!", false, 0, 0, 0, 0);
                }

                templateId = workflowStep.TemplateId;

                var workflowInstances = (await connection.QueryAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByTemplateId, new { TemplateId = workflowStep.TemplateId }, tran)).ToList();

                if (workflowInstances.Any())
                {
                    var workflowHistories = (await connection.QueryAsync<WorkflowHistory>(WorkflowHistorySqlQueries.QueryGetAllByIdsWorkFlowInstance, new { WorkFlowInstanceIds = workflowInstances.Select(e => e.Id) }, tran)).ToList();

                    if (workflowHistories.Any())
                    {
                        return new TemplateApi<WorkflowStepDTO>(null, null, "Mẫu này đã đi vào hoạt động, không thể chỉnh sửa!", false, 0, 0, 0, 0);
                    }
                }
            }

            await connection.ExecuteAsync(WorkflowStepSqlQueries.QueryDeleteByIds, new { Ids = ids }, tran);

            var workflowSteps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = templateId }, tran)).ToList();

            for (int i = 0; i < workflowSteps.Count; i++)
            {
                var step = workflowSteps.ElementAt(i);

                await connection.ExecuteAsync("UPDATE WorkflowStep SET [StepOrder] = @StepOrder WHERE Id = @Id", new { StepOrder = i + 1, Id = step.Id }, tran);
            }

            tran.Commit();

            return new TemplateApi<WorkflowStepDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }



    #endregion
}