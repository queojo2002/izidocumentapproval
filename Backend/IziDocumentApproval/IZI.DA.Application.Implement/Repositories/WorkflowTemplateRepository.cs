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

public class WorkflowTemplateRepository : IWorkflowTemplateRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;

    #endregion

    #region ===[ Constructor ]=================================================================

    public WorkflowTemplateRepository(IConfiguration configuration, IAuditService auditService)
    {
        _configuration = configuration;
        _auditService = auditService;
    }

    #endregion

    #region ===[ WorkflowTemplateRepository Methods ]==================================================

    public async Task<TemplateApi<WorkflowTemplateDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<WorkflowTemplateDTO>()), datas.Count);
    }

    public async Task<TemplateApi<WorkflowTemplateDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var workflowTemplate = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = id });

        var result = workflowTemplate.Adapt<WorkflowTemplateDTO>();

        return new Pagination().HandleGetByIdRespond(result);
    }

    public Task<TemplateApi<WorkflowTemplateDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<WorkflowTemplateDTO>> UpdateAsync(WorkflowTemplateDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var workflowTemplate = model.Adapt<WorkflowTemplate>();

            var workflowInstances = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByTemplateId, new { TemplateId = workflowTemplate.Id }, tran);

            if (workflowInstances != null)
            {
                return new TemplateApi<WorkflowTemplateDTO>(null, null, "Mẫu này đã tồn tại dữ liệu quy trình nên không thể chỉnh sửa.", false, 0, 0, 0, 0);
            }

            await _auditService.SetAuditFields(workflowTemplate, idUserCurrent, false);


            await connection.ExecuteAsync(WorkflowTemplateSqlQueries.QueryUpdate, workflowTemplate, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng WorkflowTemplate",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "WorkflowTemplate",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<WorkflowTemplateDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<WorkflowTemplateDTO>> InsertAsync(WorkflowTemplateDTO model, Guid idUserCurrent,
        string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(WorkflowTemplateSqlQueries.QueryInsert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng WorkflowTemplate",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "WorkflowTemplate",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<WorkflowTemplateDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<WorkflowTemplateDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            foreach (Guid id in ids)
            {
                var workflowTemplate = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = id }, tran);

                if (workflowTemplate == null)
                {
                    tran.Rollback();

                    return new TemplateApi<WorkflowTemplateDTO>(null, null, $@"Quy trình có ID: {id} không tồn tại trong hệ thống!", false, 0, 0, 0, 0);
                }

                var workflowApp = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetWorkflowAppByTemplateId, new { TemplateId = id }, tran);

                var workflowInstances = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByTemplateId, new { TemplateId = id }, tran);

                if (workflowInstances != null || workflowApp != null)
                {
                    tran.Rollback();

                    return new TemplateApi<WorkflowTemplateDTO>(null, null, $@"Quy trình đã được áp dụng không thể xóa!", false, 0, 0, 0, 0);
                }
                var workflowTemplateWithDocument = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByTemplateId, new { TemplateId = id }, tran);
                if (workflowTemplateWithDocument != null)
                {
                    tran.Rollback();

                    return new TemplateApi<WorkflowTemplateDTO>(null, null, $@"Quy trình đã được áp dụng trong văn bản không thể xóa!", false, 0, 0, 0, 0);
                }

                var workflowStep = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = id }, tran);

                if (workflowStep != null)
                {
                    await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryDeleteByTemplateId, new { TemplateId = id }, tran);
                }

                await connection.ExecuteAsync(WorkflowTemplateSqlQueries.QueryDelete, new { Id = id }, tran);
            }


            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng WorkflowTemplate",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "WorkflowTemplate",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<WorkflowTemplateDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public Task<TemplateApi<WorkflowTemplateDTO>> HideByList(List<Guid> ids, bool isLock, Guid idUserCurrent,
        string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }


    #endregion
}