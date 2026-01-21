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

public class AppDataLinkConfigRepository : IAppDataLinkConfigRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public AppDataLinkConfigRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #endregion
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppDataLinkConfigDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = (await connection.QueryAsync<AppDataLinkConfig>(AppDataLinkConfigQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, data.Select(u => u.Adapt<AppDataLinkConfigDTO>()), data.Count);
    }

    public Task<TemplateApi<AppDataLinkConfigDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppDataLinkConfigDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<AppDataLinkConfig>(AppDataLinkConfigQueries.QueryGetById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(data.Adapt<AppDataLinkConfigDTO>());
    }

    public async Task<TemplateApi<AppDataLinkConfigDTO>> InsertAsync(AppDataLinkConfigDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var checkDup = await connection.QueryFirstOrDefaultAsync(AppDataLinkConfigQueries.QueryCheckDupInsert, new { SourceAppId = model.SourceAppId, TargetAppId = model.TargetAppId }, tran);

            if (checkDup != null)
            {
                tran.Rollback();
                return new TemplateApi<AppDataLinkConfigDTO>(null, null, "Ứng dụng bạn chọn đã tồn tại trong cấu hình sinh dữ liệu của ứng dụng này.", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(AppDataLinkConfigQueries.Insert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng AppDataLinkConfig",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "AppDataLinkConfig",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AppDataLinkConfigDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AppDataLinkConfigDTO>> UpdateAsync(AppDataLinkConfigDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var checkDup = await connection.QueryFirstOrDefaultAsync(AppDataLinkConfigQueries.QueryCheckDupUpdate, new { SourceAppId = model.SourceAppId, TargetAppId = model.TargetAppId, Id = model.Id }, tran);

            if (checkDup != null)
            {
                tran.Rollback();
                return new TemplateApi<AppDataLinkConfigDTO>(null, null, "Ứng dụng bạn chọn đã tồn tại trong cấu hình sinh dữ liệu của ứng dụng này.", false, 0, 0, 0, 0);
            }
            await connection.ExecuteAsync(AppDataLinkConfigQueries.Update, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng AppDataLinkConfig",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "AppDataLinkConfig",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AppDataLinkConfigDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }


    public async Task<TemplateApi<AppDataLinkConfigDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (var id in ids)
            {
                var data = await connection.QueryFirstOrDefaultAsync<AppDataLinkConfig>(AppDataLinkConfigQueries.QueryGetById, new { Id = id }, tran);

                List<Guid> appDataLinkMappingIds = new List<Guid>() { data.Id };

                await connection.ExecuteAsync(AppDataLinkMappingQueries.DeleteListByAppDataLinkConfigId, new { Ids = appDataLinkMappingIds }, tran);
            }

            await connection.ExecuteAsync(AppDataLinkConfigQueries.DeleteList, new { Ids = ids }, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa bảng AppDataLinkConfig",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa CSDL",
                Operation = "Delete",
                Table = "AppDataLinkConfig",
                IsSuccess = true,
                WithId = ids.FirstOrDefault()
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AppDataLinkConfigDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AppDataLinkConfigDTO>> GetListAppDataLinkConfigBySourceAppId(Guid sourceAppId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        List<AppDataLinkConfigDTO> appDataLinks = new List<AppDataLinkConfigDTO>();

        var data = (await connection.QueryAsync<AppDataLinkConfig>(AppDataLinkConfigQueries.QueryGetBySourceAppId, new { SourceAppId = sourceAppId })).ToList();

        if (data != null)
        {
            foreach (var item in data)
            {
                var sourceApp = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = item.TargetAppId });

                var targetApp = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = item.TargetAppId });

                if (sourceApp != null && targetApp != null)
                {
                    item.SourceApp = sourceApp;
                    item.TargetApp = targetApp;
                }

            }
        }

        return new Pagination().HandleGetAllRespond(0, 0, data.Select(u => u.Adapt<AppDataLinkConfigDTO>()), data.Count);
    }
}

