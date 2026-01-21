using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

internal class ObjectMasterRepository : IObjectMasterRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;

    #endregion

    #region ===[ Constructor ]=================================================================

    public ObjectMasterRepository(IConfiguration configuration, IAuditService auditService)
    {
        this._configuration = configuration;
        _auditService = auditService;
    }

    #endregion
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<ObjectMasterDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var App = (await connection.QueryAsync<ObjectMaster>(ObjectMasterSqlQueries.GetAllObjectMasters))
            .ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            App.Select(u => u.Adapt<ObjectMasterDTO>()),
            App.Count);
    }

    public Task<TemplateApi<ObjectMasterDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<ObjectMasterDTO>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<ObjectMasterDTO>> InsertAsync(ObjectMasterDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        connection.Open();

        using var tran = connection.BeginTransaction();

        try
        {
            model.Id = Guid.NewGuid();
            model.IsDeleted = false;
            await _auditService.SetAuditFields(model, idUserCurrent, true);
            await connection.ExecuteAsync(ObjectMasterSqlQueries.QueryInsertObjectMaster, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng ObjectMasters",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "ObjectMasters",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<ObjectMasterDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }



    public async Task<TemplateApi<ObjectMasterDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(ObjectMasterSqlQueries.QueryDeleteObjectMaster, new { Ids = ids }, tran);

            var diaries = ids.Select(item => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng ObjectMasters",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "ObjectMasters",
                IsSuccess = true,
                WithId = item
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);




            tran.Commit();
            return new TemplateApi<ObjectMasterDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<ObjectMasterDTO>> UpdateAsync(ObjectMasterDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await _auditService.SetAuditFields(model, idUserCurrent, false);

            await connection.ExecuteAsync(ObjectMasterSqlQueries.QueryUpdateObjectMaster, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng ObjectMasters",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "ObjectMasters",
                IsSuccess = true,
                WithId = model.Id
            };
            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<ObjectMasterDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }
}

