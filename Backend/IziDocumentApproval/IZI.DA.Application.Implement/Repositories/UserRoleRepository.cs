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


public class UserRoleRepository : IUserRoleRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public UserRoleRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }



    #endregion

    #region ===[ UserRoleRepository ]=================================================================

    public async Task<TemplateApi<UserRoleDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var users = (await connection.QueryAsync<UserRole>(UserRoleSqlQueries.AllUser)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, users.Select(u => u.Adapt<UserRoleDTO>()), users.Count);
    }

    public async Task<TemplateApi<UserRoleDTO>> InsertListUserRole(List<Guid> idRole, Guid idUser, Guid idUserCurrent,
        string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var getListRoleByUser =
                await connection.QueryAsync<UserRole>(UserRoleSqlQueries.QueryGetAllUserRoleByIdUser,
                    new { IdUser = idUser }, tran);

            if (getListRoleByUser.Any())
            {
                await connection.ExecuteAsync(UserRoleSqlQueries.QueryDeleteUserRoleByIdUser, new { IdUser = idUser },
                    tran);
            }

            var userRoles = idRole.Select(roleId => new UserRole
            {
                Id = Guid.NewGuid(),
                IdUser = idUser,
                IdRole = roleId
            }).ToList();

            await connection.ExecuteAsync(UserRoleSqlQueries.InsertUserRole, userRoles, tran);

            var diaries = idRole.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng UserRole",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "UserRole",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<UserRoleDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<UserRoleDTO>> GetByIdRole(Guid idRole)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var result = await connection.QueryFirstOrDefaultAsync<UserRoleDTO>(UserRoleSqlQueries.QueryGetUserRoleByIdRole, new { IdRole = idRole });

        return new TemplateApi<UserRoleDTO>(result, null, "Thành công !", true, 0, 0, 0, 0);
    }

    #endregion
}
