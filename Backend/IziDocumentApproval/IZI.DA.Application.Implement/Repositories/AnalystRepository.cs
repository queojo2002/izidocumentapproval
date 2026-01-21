using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Menulication.Queries.Queries;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

public class AnalystRepository : IAnalystRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public AnalystRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #endregion

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AnalystDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = (await connection.QueryAsync<Analyst>(AnalystSqlQueries.GetAllAnalyst)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, data.Select(u => u.Adapt<AnalystDTO>()), data.Count);
    }

    public async Task<TemplateApi<AnalystDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = (await connection.QueryAsync<Analyst>(AnalystSqlQueries.GetAllAnalyst)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, data.Select(u => u.Adapt<AnalystDTO>()), data.Count);
    }

    public async Task<TemplateApi<AnalystDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var analyst = await connection.QueryFirstOrDefaultAsync<Analyst>(AnalystSqlQueries.GetAnalystById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(analyst.Adapt<AnalystDTO>());
    }

    public async Task<TemplateApi<AnalystDTO>> InsertAsync(AnalystDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(AnalystSqlQueries.InsertAnalyst, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng Analyst",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "Analyst",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AnalystDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AnalystDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (Guid id in ids)
            {
                var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenusSqlQueries.QueryGetMenuAnalystByAnalystId, new { AnalystId = id }, transaction: tran);

                if (menuAnalyst != null)
                {
                    await connection.ExecuteAsync(MenuAppSqlQueries.QueryDeleteMenuAppByMenuId, new { MenuId = menuAnalyst.MenuId }, tran);

                    await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuAnalystByAnalystId, new { AnalystId = id }, tran);

                    await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenus, new { Id = menuAnalyst.MenuId }, tran);

                    await connection.ExecuteAsync(MappingMenuQueries.QueryDeleteMappingMenuByIdMenu, new { IdMenu = menuAnalyst.MenuId }, tran);
                }
            }

            await connection.ExecuteAsync(AnalystSqlQueries.DeleteListAnalyst, new { Ids = ids }, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa bảng Analyst",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa CSDL",
                Operation = "Delete",
                Table = "Analyst",
                IsSuccess = true,
                WithId = ids.FirstOrDefault()
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AnalystDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AnalystDTO>> UpdateAsync(AnalystDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            await connection.ExecuteAsync(AnalystSqlQueries.UpdateAnalyst, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Analyst",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Analyst",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AnalystDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }


}