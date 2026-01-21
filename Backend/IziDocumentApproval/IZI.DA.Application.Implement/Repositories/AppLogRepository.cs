using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

public class AppLogRepository : IAppLogRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public AppLogRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #endregion
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppLogDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<AppLog>(AppLogSqlQueries.QueryGetAll))
            .ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<AppLogDTO>()), datas.Count);
    }

    public async Task<TemplateApi<AppLogDTO>> GetAppLogByAppId(Guid appId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var appLogs = (await connection.QueryAsync<AppLog>(AppLogSqlQueries.QueryGetByAppId, new { AppId = appId })).ToList();

        return new Pagination().HandleGetAllRespond(0, 0, appLogs.Select(u => u.Adapt<AppLogDTO>()), appLogs.Count);

    }
    public Task<TemplateApi<AppLogDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<AppLogDTO>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppLogDTO>> InsertAsync(AppLogDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(AppLogSqlQueries.QueryInsert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng AppLog",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "AppLog",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AppLogDTO>(null, null, "Thêm dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public Task<TemplateApi<AppLogDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<AppLogDTO>> UpdateAsync(AppLogDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppLogDTO>> GetAppLogByItemId(Guid itemId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var appLogs = (await connection.QueryAsync<AppLog>(AppLogSqlQueries.QueryGetByAppItemId, new { ItemId = itemId })).ToList();

        return new Pagination().HandleGetAllRespond(0, 0, appLogs.Select(u => u.Adapt<AppLogDTO>()), appLogs.Count);
    }
}

