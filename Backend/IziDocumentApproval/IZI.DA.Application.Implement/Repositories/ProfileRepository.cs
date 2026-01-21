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

public class ProfileRepository : IProfileRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly List<(string Sql, string Message)> _usageChecks;
    private readonly IAuditService _auditService;


    #endregion

    #region ===[ Constructor ]=================================================================

    public ProfileRepository(IConfiguration configuration, IAuditService auditService)
    {
        this._configuration = configuration;
        _usageChecks = new List<(string Sql, string Message)>
            {
                (
                    "SELECT COUNT(1) FROM DocumentsIncomingText WHERE ProfileId = @Id",
                    "Hồ sơ này đang được sử dụng trong Văn bản đến."
                ),
                (
                    "SELECT COUNT(1) FROM DocumentsInternalText WHERE ProfileId = @Id",
                    "Hồ sơ này đang được sử dụng trong Văn bản nội bộ."
                ),
                (
                    "SELECT COUNT(1) FROM DocumentsOutgoingText WHERE ProfileId = @Id",
                    "Hồ sơ này đang được sử dụng trong Văn bản đi."
                )
            };
        _auditService = auditService;
    }

    #endregion
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<ProfileDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var App = (await connection.QueryAsync<Profile>(ProfileSqlQueries.GetAllProfile)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, App.Select(u => u.Adapt<ProfileDTO>()), App.Count);
    }

    public Task<TemplateApi<ProfileDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<ProfileDTO>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<ProfileDTO>> InsertAsync(ProfileDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        connection.Open();

        using var tran = connection.BeginTransaction();

        try
        {
            var existCode = await connection.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Profiles WHERE Code = @Code AND IsDeleted = 0", new { model.Code }, tran);

            if (existCode > 0)
            {
                return new TemplateApi<ProfileDTO>(null, null, $"Mã code [{model.Code}] đã tồn tại, vui lòng nhập mã khác!", false, 0, 0, 0, 0);
            }

            model.Id = Guid.NewGuid();
            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(ProfileSqlQueries.QueryInsertProfile, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng Profiles",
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
            return new TemplateApi<ProfileDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<ProfileDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (var item in ids)
            {
                foreach (var (sql, message) in _usageChecks)
                {
                    var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = item }, tran);

                    if (count > 0)
                    {
                        throw new Exception(message);
                    }
                }
            }

            await connection.ExecuteAsync(ProfileSqlQueries.QuerySoftDeleteProfile, new { Ids = ids }, tran);

            var diaries = ids.Select(item => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng Role",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "Role",
                IsSuccess = true,
                WithId = item
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);




            tran.Commit();
            return new TemplateApi<ProfileDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            // roll the transaction back
            tran.Rollback();
            return new TemplateApi<ProfileDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<ProfileDTO>> UpdateAsync(ProfileDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var existCode = await connection.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Profiles WHERE Code = @Code AND Id <> @Id AND IsDeleted = 0", new { model.Code, model.Id }, tran);

            if (existCode > 0)
            {
                return new TemplateApi<ProfileDTO>(null, null, $"Mã code [{model.Code}] đã tồn tại, vui lòng nhập mã khác!", false, 0, 0, 0, 0);
            }

            foreach (var (sql, message) in _usageChecks)
            {
                var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = model.Id }, tran);
                if (count > 0)
                {
                    throw new Exception(message);
                }
            }

            await _auditService.SetAuditFields(model, idUserCurrent, false);
            await connection.ExecuteAsync(ProfileSqlQueries.QueryUpdateProfile, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Profile",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Profile",
                IsSuccess = true,
                WithId = model.Id
            };
            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<ProfileDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<ProfileDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }
}

