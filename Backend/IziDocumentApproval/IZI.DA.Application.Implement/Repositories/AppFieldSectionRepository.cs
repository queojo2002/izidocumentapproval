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

public class AppFieldSectionRepository : IAppFieldSectionRepository
{
    private readonly IConfiguration _configuration;

    public AppFieldSectionRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<TemplateApi<AppFieldSectionDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var result = await conn.QueryAsync<AppFieldSection>("SELECT * FROM AppFieldSection ORDER BY Sort");

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, result.Select(e => e.Adapt<AppFieldSectionDTO>()), result.ToList().Count);
    }

    public async Task<TemplateApi<AppFieldSectionDTO>> GetByIdAsync(Guid id)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var result = await conn.QueryFirstOrDefaultAsync<AppFieldSection>("SELECT * FROM AppFieldSection Where Id = @Id ORDER BY Sort", new { Id = id });

        return new Pagination().HandleGetByIdRespond(result.Adapt<AppFieldSectionDTO>());
    }

    public async Task<TemplateApi<AppFieldSectionDTO>> GetAllByAppId(Guid appId)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var result = await conn.QueryAsync<AppFieldSection>("SELECT * FROM AppFieldSection Where AppId = @AppId ORDER BY Sort", new { AppId = appId });

        return new Pagination().HandleGetAllRespond(0, 0, result.Select(e => e.Adapt<AppFieldSectionDTO>()), result.ToList().Count);
    }

    public Task<TemplateApi<AppFieldSectionDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppFieldSectionDTO>> InsertAsync(AppFieldSectionDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (model.Sort == 0)
            {
                var maxSort = await connection.ExecuteScalarAsync<int?>(@"SELECT MAX(Sort) FROM AppFieldSection WHERE AppId = @AppId", new { AppId = model.AppId }, tran);

                model.Sort = (maxSort ?? 0) + 1;
            }

            await connection.ExecuteAsync(@"INSERT INTO AppFieldSection 
                        (Id, AppId, Name, Sort, Description, CreatedAt, UpdatedAt)
                            VALUES 
                        (@Id, @AppId, @Name, @Sort, @Description, @CreatedAt, @UpdatedAt)", model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng Field",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "Field",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AppFieldSectionDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AppFieldSectionDTO>> UpdateAsync(AppFieldSectionDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var appFieldSection = model.Adapt<AppFieldSection>();

            appFieldSection.UpdatedAt = DateTime.Now;

            await connection.ExecuteAsync(@"UPDATE AppFieldSection SET 
                                                    Name = @Name, 
                                                    Sort = @Sort, 
                                                    Description = @Description, 
                                                    UpdatedAt = @UpdatedAt 
                                                WHERE Id=@Id", appFieldSection, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Field",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Field",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<AppFieldSectionDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AppFieldSectionDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            // Xóa các bản ghi liên quan
            await connection.ExecuteAsync(AppFieldSectionSqlQueries.DeleteByAppFieldSectionFieldIds, new { AppFieldSectionIds = ids }, tran);
            await connection.ExecuteAsync(AppFieldSectionSqlQueries.DeleteByList, new { Ids = ids }, tran);

            // Sắp xếp lại Sort cho các section còn lại sau khi xóa
            var appIds = await connection.QueryAsync<Guid>(@"SELECT DISTINCT AppId FROM AppFieldSection", transaction: tran);

            foreach (var appId in appIds)
            {
                var sections = (await connection.QueryAsync<AppFieldSectionDTO>(@"SELECT Id FROM AppFieldSection WHERE AppId = @AppId ORDER BY Sort", new { AppId = appId }, tran)).ToList();

                int newSort = 1;

                foreach (var section in sections)
                {
                    await connection.ExecuteAsync(@"UPDATE AppFieldSection SET Sort = @Sort WHERE Id = @Id", new { Sort = newSort++, Id = section.Id }, tran);
                }
            }

            // Ghi nhật ký
            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng Field",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "Field",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<AppFieldSectionDTO>(null, null, "Xóa dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }



    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<AppFieldSectionDTO>> GetSectionsByAppIdAsync(Guid appId)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        var result = await conn.QueryAsync<AppFieldSectionDTO>(AppFieldSectionSqlQueries.GetByAppId, new { AppId = appId });

        return result.ToList();
    }

    public async Task<List<AppFieldDTO>> GetFieldsBySectionIdAsync(Guid appFieldSectionId)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        var sql = @"SELECT f.* FROM AppFieldSectionField s
                        JOIN AppField f ON s.AppFieldId = f.Id
                        WHERE s.AppFieldSectionId = @AppFieldSectionId
                        ORDER BY s.Sort";
        var result = await conn.QueryAsync<AppFieldDTO>(sql, new { AppFieldSectionId = appFieldSectionId });
        return result.ToList();
    }

    public async Task<List<AppFieldSectionWithFieldsDTO>> GetSectionsWithFieldsByAppIdAsync(Guid appId)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        var sections = (await conn.QueryAsync<AppFieldSectionWithFieldsDTO>(
            "SELECT * FROM AppFieldSection WHERE AppId = @AppId ORDER BY Sort", new { AppId = appId })).ToList();

        if (!sections.Any()) return sections;

        // Lấy tất cả field mapping kèm thông tin field
        var sql = @"
                SELECT 
                    s.SectionId,
                    f.*
                FROM AppFieldSectionField s
                JOIN AppField f ON s.FieldId = f.Id
                WHERE s.SectionId IN @SectionIds
                ORDER BY s.Sort";
        var sectionIds = sections.Select(s => s.Id).ToList();

        var fields = (await conn.QueryAsync<AppFieldDTO>(sql, new { SectionIds = sectionIds })).ToList();

        foreach (var section in sections)
        {
            section.Fields = fields.Where(f => f.AppId == appId && f.AppId == section.AppId && f != null)
                                   .Where(f => sectionIds.Contains(section.Id))
                                   .ToList();
        }
        return sections;
    }


}

