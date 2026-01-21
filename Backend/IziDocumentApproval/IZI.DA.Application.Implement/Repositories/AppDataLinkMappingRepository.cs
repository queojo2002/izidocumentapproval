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

public class AppDataLinkMappingRepository : IAppDataLinkMappingRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public AppDataLinkMappingRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #endregion

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppDataLinkMappingDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = (await connection.QueryAsync<AppDataLinkMapping>(AppDataLinkMappingQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, data.Select(u => u.Adapt<AppDataLinkMappingDTO>()), data.Count);
    }

    public Task<TemplateApi<AppDataLinkMappingDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppDataLinkMappingDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<AppDataLinkMapping>(AppDataLinkMappingQueries.QueryGetById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(data.Adapt<AppDataLinkMappingDTO>());
    }

    public async Task<TemplateApi<AppDataLinkMappingDTO>> GetLinkMappingByConfigAndTarget(Guid appDataLinkConfigId, Guid appFieldTargetId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<AppDataLinkMapping>(AppDataLinkMappingQueries.QueryGetLinkMappingByConfigAndTarget, new { AppDataLinkConfigId = appDataLinkConfigId, AppFieldTargetId = appFieldTargetId });

        return new Pagination().HandleGetByIdRespond(data.Adapt<AppDataLinkMappingDTO>());
    }

    public async Task<TemplateApi<AppDataLinkMappingDTO>> InsertAsync(AppDataLinkMappingDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var appFieldSource = await connection.QueryFirstOrDefaultAsync<AppField>(AppFieldSqlQueries.QueryGetByIdAppField, new { Id = model.AppFieldSourceId }, tran);

            var appFieldTarget = await connection.QueryFirstOrDefaultAsync<AppField>(AppFieldSqlQueries.QueryGetByIdAppField, new { Id = model.AppFieldTargetId }, tran);

            if (appFieldSource == null || appFieldTarget == null)
            {
                return new TemplateApi<AppDataLinkMappingDTO>(null, null, "Trường dữ liệu không hợp lệ !", false, 0, 0, 0, 0);
            }

            var fieldTypeSource = await connection.QueryFirstOrDefaultAsync<Field>(FieldQueries.QueryGetByIdField, new { Id = appFieldSource.FieldId }, tran);

            var fieldTypeTarget = await connection.QueryFirstOrDefaultAsync<Field>(FieldQueries.QueryGetByIdField, new { Id = appFieldTarget.FieldId }, tran);

            if (fieldTypeSource == null || fieldTypeTarget == null)
            {
                return new TemplateApi<AppDataLinkMappingDTO>(null, null, "Trường dữ liệu không hợp lệ !", false, 0, 0, 0, 0);
            }

            if (fieldTypeSource.Type != fieldTypeTarget.Type)
            {
                return new TemplateApi<AppDataLinkMappingDTO>(null, null, "Trường dữ liệu đích phải cùng kiểu trường dữ liệu với trường dữ liệu cha!", false, 0, 0, 0, 0);
            }
            else if (fieldTypeSource.Type == FieldType.Category)
            {
                if (appFieldSource.CategoryId != appFieldTarget.CategoryId)
                {
                    return new TemplateApi<AppDataLinkMappingDTO>(null, null, "Danh mục của trường dữ liệu nguồn và trường dữ liệu đích phải giống nhau.", false, 0, 0, 0, 0);
                }
            }
            else if (fieldTypeSource.Type == FieldType.Details ||
                     fieldTypeSource.Type == FieldType.Dropdown ||
                     fieldTypeSource.Type == FieldType.Calculate ||
                     fieldTypeSource.Type == FieldType.File ||
                     fieldTypeSource.Type == FieldType.Guid ||
                     fieldTypeSource.Type == FieldType.Lookup ||
                     fieldTypeSource.Type == FieldType.Checkbox ||
                     fieldTypeSource.Type == FieldType.Radio
                    )
            {
                return new TemplateApi<AppDataLinkMappingDTO>(null, null, "Trường dữ liệu này chưa được hỗ trợ trong sinh dữ liệu", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(AppDataLinkConfigQueries.DeleteByAppDataLinkConfigIdAndAppFieldTargetId, new { AppDataLinkConfigId = model.AppDataLinkConfigId, AppFieldTargetId = model.AppFieldTargetId }, tran);

            await connection.ExecuteAsync(AppDataLinkMappingQueries.Insert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng AppDataLinkMapping",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "AppDataLinkMapping",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AppDataLinkMappingDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AppDataLinkMappingDTO>> UpdateAsync(AppDataLinkMappingDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            await connection.ExecuteAsync(AppDataLinkConfigQueries.Update, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng AppDataLinkMapping",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "AppDataLinkMapping",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AppDataLinkMappingDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AppDataLinkMappingDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            await connection.ExecuteAsync(AppDataLinkConfigQueries.DeleteList, new { Ids = ids }, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa bảng AppDataLinkMapping",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa CSDL",
                Operation = "Delete",
                Table = "AppDataLinkMapping",
                IsSuccess = true,
                WithId = ids.FirstOrDefault()
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AppDataLinkMappingDTO>(null, null, "Xóa dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AppDataLinkMappingDTO>> DeleteByConfigAndSource(Guid appDataLinkConfigId, Guid appFieldTargetId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            await connection.ExecuteAsync(AppDataLinkConfigQueries.DeleteByAppDataLinkConfigIdAndAppFieldTargetId, new { AppDataLinkConfigId = appDataLinkConfigId, AppFieldTargetId = appFieldTargetId }, tran);

            tran.Commit();

            return new TemplateApi<AppDataLinkMappingDTO>(null, null, "Xóa dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }
}

