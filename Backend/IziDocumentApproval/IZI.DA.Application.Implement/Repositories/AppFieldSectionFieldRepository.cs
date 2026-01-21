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

public class AppFieldSectionFieldRepository : IAppFieldSectionFieldRepository
{
    private readonly IConfiguration _configuration;
    public AppFieldSectionFieldRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppFieldSectionFieldDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        var datas = (await connection.QueryAsync<AppFieldSectionField>(AppFieldSectionFieldSqlQueries.QueryGetAll)).ToList();
        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<AppFieldSectionFieldDTO>()), datas.Count);
    }

    public Task<TemplateApi<AppFieldSectionFieldDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<AppFieldSectionFieldDTO>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppFieldSectionFieldDTO>> GetAllByAppFieldSectionId(Guid appFieldSectionId)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var result = await conn.QueryAsync<AppFieldSection>("SELECT * FROM AppFieldSectionField Where AppFieldSectionId = @AppFieldSectionId ORDER BY Sort", new { AppFieldSectionId = appFieldSectionId });

        return new Pagination().HandleGetAllRespond(0, 0, result.Select(e => e.Adapt<AppFieldSectionFieldDTO>()), result.ToList().Count);
    }

    public Task<TemplateApi<AppFieldSectionFieldDTO>> InsertAsync(AppFieldSectionFieldDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<AppFieldSectionFieldDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<AppFieldSectionFieldDTO>> UpdateAsync(AppFieldSectionFieldDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppFieldSectionFieldDTO>> UpdateFieldsInSectionAsync(Guid appFieldSectionId, List<Guid> appFieldIds)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        await conn.OpenAsync();
        using var tran = conn.BeginTransaction();

        try
        {
            var maxSort = await conn.ExecuteScalarAsync<int?>(@"SELECT MAX(Sort) FROM AppFieldSectionField WHERE AppFieldSectionId = @AppFieldSectionId", new { AppFieldSectionId = appFieldSectionId }, tran);

            int sort = (maxSort ?? 0) + 1;

            foreach (var appFieldId in appFieldIds)
            {
                var exists = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM AppFieldSectionField WHERE AppFieldId = @AppFieldId", new { AppFieldId = appFieldId }, tran);

                if (exists > 0)
                {
                    var fieldName = await conn.ExecuteScalarAsync<string>("SELECT Name FROM AppField WHERE Id = @Id", new { Id = appFieldId }, tran);

                    return new TemplateApi<AppFieldSectionFieldDTO>(null, null, $"Trường dữ liệu \"{fieldName ?? appFieldId.ToString()}\" đã thuộc một section khác!", true, 0, 0, 0, 0);
                }

                var sectionField = new AppFieldSectionFieldDTO
                {
                    Id = Guid.NewGuid(),
                    AppFieldSectionId = appFieldSectionId,
                    AppFieldId = appFieldId,
                    Sort = sort++,
                    CreatedAt = DateTime.Now
                };

                await conn.ExecuteAsync(
                    @"INSERT INTO AppFieldSectionField (Id, AppFieldSectionId, AppFieldId, Sort, CreatedAt)
                        VALUES 
                     (@Id, @AppFieldSectionId, @AppFieldId, @Sort, @CreatedAt)",
                    sectionField, tran
                );
            }

            tran.Commit();

            return new TemplateApi<AppFieldSectionFieldDTO>(null, null, "Thao tác dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            throw;
        }
    }



    public async Task<TemplateApi<AppFieldSectionFieldDTO>> RemoveFieldsInSectionAsync(Guid appFieldSectionId, List<Guid> appFieldIds)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        await conn.OpenAsync();
        using var tran = conn.BeginTransaction();

        try
        {
            await conn.ExecuteAsync("DELETE FROM AppFieldSectionField WHERE AppFieldSectionId = @AppFieldSectionId AND AppFieldId IN @AppFieldIds", new { AppFieldSectionId = appFieldSectionId, AppFieldIds = appFieldIds }, tran);

            tran.Commit();

            return new TemplateApi<AppFieldSectionFieldDTO>(null, null, "Thao tác xóa dữ liệu thành công !", true, 0, 0, 0, 0);

        }
        catch (Exception ex)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AppFieldDTO>> GetAllAppFieldSectionFieldUsed(Guid appFieldSectionId)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var result = await conn.QueryAsync<AppField>(@"
                                                                SELECT  
                                                                    af.*,
                                                                    afsf.Sort as 'SortAFSF',
                                                                    afsf.Id as 'AppFieldSectionFieldId'
                                                                FROM 
                                                                    AppField af
                                                                JOIN 
                                                                    AppFieldSectionField afsf ON af.Id = afsf.AppFieldId
                                                                WHERE 
                                                                    afsf.AppFieldSectionId = @AppFieldSectionId
                                                                ORDER BY afsf.Sort;", new { AppFieldSectionId = appFieldSectionId });

        return new Pagination().HandleGetAllRespond(0, 0, result.Select(e => e.Adapt<AppFieldDTO>()), result.ToList().Count);
    }

    public async Task<TemplateApi<AppFieldDTO>> GetAllAppFieldSectionFieldUnused(Guid appId)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));


        var result = await conn.QueryAsync<AppFieldDTO>(@"SELECT * 
                                                    FROM AppField 
                                                    WHERE Id NOT IN (
                                                        Select  
		                                                    afsf.AppFieldId 
	                                                    From 
		                                                    AppFieldSection afs 
	                                                    INNER JOIN 
		                                                    AppFieldSectionField afsf ON afsf.AppFieldSectionId = afs.Id 
	                                                    Where afs.AppId = @AppId
                                                    ) AND AppId = @AppId;", new { AppId = appId });

        return new Pagination().HandleGetAllRespond(0, 0, result.Select(e => e.Adapt<AppFieldDTO>()), result.ToList().Count);
    }

    public async Task<TemplateApi<AppFieldDTO>> GetAllAppFieldSectionFieldByAppId(Guid appId)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var result = await conn.QueryAsync<AppField>(AppFieldSectionFieldSqlQueries.GetByAppId, new { AppId = appId });

        return new Pagination().HandleGetAllRespond(0, 0, result.Select(e => e.Adapt<AppFieldDTO>()), result.ToList().Count);
    }

    public async Task<TemplateApi<AppFieldSectionFieldDTO>> UpdateSort(Guid appFieldSectionId, int sort)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        await conn.OpenAsync();
        using var tran = conn.BeginTransaction();

        try
        {
            await conn.ExecuteAsync(AppFieldSectionFieldSqlQueries.QueryUpdateSort, new { Id = appFieldSectionId, Sort = sort }, tran);

            tran.Commit();

            return new TemplateApi<AppFieldSectionFieldDTO>(null, null, "Cập nhật lại số thứ tự thành công!", true, 0, 0, 0, 0);

        }
        catch (Exception ex)
        {
            tran.Rollback();
            throw;
        }
    }
}

