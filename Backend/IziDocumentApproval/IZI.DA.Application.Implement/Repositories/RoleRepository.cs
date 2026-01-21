using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

public class RoleRepository : IRoleRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public RoleRepository(IConfiguration configuration)
    {
        this._configuration = configuration;
    }

    #endregion

    #region ===[ IRoleRepository Methods ]=====================================================

    public async Task<RoleDTO> GetUserRole(string roleType)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var result = await connection.QueryAsync<Role>(RoleSqlQueries.GetByRoleCode);
        return result.Adapt<RoleDTO>();
    }

    public async Task<RoleDTO> GetUserRoleById(Guid idRole)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var result = await connection.QuerySingleOrDefaultAsync<Role>(RoleSqlQueries.GetByIdRole, new { Id = idRole });
        return result.Adapt<RoleDTO>();
    }

    public async Task<List<RoleDTO>> GetAllRole()
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var roles = await connection.QueryAsync<Role>(RoleSqlQueries.GetAllRole);

        return roles.Adapt<List<RoleDTO>>();
    }

    public async Task<TemplateApi<RoleDTO>> InsertRoleAndNavigationRole(RoleDTO RoleDTO, List<Guid> idNavigationRole,
        Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            #region Role

            await connection.ExecuteAsync(RoleSqlQueries.QueryInsertRole, RoleDTO, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng Role",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "Role",
                IsSuccess = true,
                WithId = RoleDTO.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            #endregion

            #region NavigationRole

            //init list data before insert into table navigationRole
            if (idNavigationRole != null)
            {
                var navigationRoles = idNavigationRole.Select(item => new NavigationRole()
                { Id = Guid.NewGuid(), IdNavigation = item, IdRole = RoleDTO.Id }).ToList();

                await connection.ExecuteAsync(NavigationRoleSqlQueries.QueryInsertNavigationRole, navigationRoles, tran);

                var diaries = navigationRoles.Select(item => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng NavigationRole",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "NavigationRole",
                    IsSuccess = true,
                    WithId = item.Id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            }

            #endregion

            tran.Commit();
            return new TemplateApi<RoleDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<RoleDTO>> UpdateRoleAndNavigationRole(RoleDTO RoleDTO, List<Guid> idNavigationRole,
        Guid idUserCurrent,
        string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            #region Role

            var role = RoleDTO.Adapt<Role>();
            await connection.ExecuteAsync(RoleSqlQueries.QueryUpdateRole, role, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Role",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Role",
                IsSuccess = true,
                WithId = role.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            #endregion

            #region NavigationRole


            var idsRole = new List<Guid>() { role.Id };

            //get all navigation role by id role 
            if (idNavigationRole != null)
            {
                var navigationRoleByIdRole = (
                    await connection.QueryAsync<NavigationRole>(NavigationRoleSqlQueries.QueryGetNavigationRoleByIdRole,
                        new { IdRole = idsRole }, tran))
                .ToList();

                //delete above data 
                await connection.ExecuteAsync(NavigationRoleSqlQueries.QueryDeleteNavigationRole,
                    new { Ids = navigationRoleByIdRole.Select(e => e.Id).ToList() }, tran);

                //init list data before insert into table navigationRole
                var navigationRoles = idNavigationRole.Select(item => new NavigationRole()
                { Id = Guid.NewGuid(), IdNavigation = item, IdRole = RoleDTO.Id }).ToList();

                await connection.ExecuteAsync(NavigationRoleSqlQueries.QueryInsertNavigationRole, navigationRoles, tran);

                var diaries = navigationRoles.Select(item => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng NavigationRole",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "NavigationRole",
                    IsSuccess = true,
                    WithId = item.Id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);
            }

            #endregion

            tran.Commit();
            return new TemplateApi<RoleDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<RoleDTO>> DeleteRoleAndNavigationRole(List<Guid> roleIds, Guid idUserCurrent,
        string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(UserRoleSqlQueries.QueryDeleteUserRoleByIdRoles, new { IdRoles = roleIds }, tran);


            #region NavigationRole

            //get all navigation role by id role 
            var navigationRoleByIdRole = (await connection.QueryAsync<NavigationRole>(NavigationRoleSqlQueries.QueryGetNavigationRoleByIdRole, new { IdRole = roleIds }, tran)).ToList();

            //delete above data 
            await connection.ExecuteAsync(NavigationRoleSqlQueries.QueryDeleteNavigationRole, new { Ids = navigationRoleByIdRole.Select(e => e.Id).ToList() }, tran);

            var diaries = navigationRoleByIdRole.Select(item => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng NavigationRole",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "NavigationRole",
                IsSuccess = true,
                WithId = item.Id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            #endregion

            #region Role

            await connection.ExecuteAsync(RoleSqlQueries.QueryDeleteRole, new { Ids = roleIds }, tran);

            diaries = roleIds.Select(item => new Diary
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

            #endregion

            tran.Commit();
            return new TemplateApi<RoleDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            return new TemplateApi<RoleDTO>(null, null, "Dữ liệu đã được sử dụng không thể xóa !", false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<RoleAndNavigation>> GetRoleAndNavigation(Guid roleId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var role = await connection.QueryFirstOrDefaultAsync<Role>(RoleSqlQueries.GetByIdRole, new { Id = roleId });
        var navigationByRole = (await connection.QueryAsync<Navigation>(NavigationSqlQueries.QueryGetAllNavigationByIdRole,
            new { IdRole = roleId })).ToList();

        var result = new RoleAndNavigation
        {
            Role = role,
            Navigation = navigationByRole
        };

        return new Pagination().HandleGetByIdRespond(result);
    }

    public async Task<IEnumerable<InformationRoleOfUser>> GetRoleByIdUser(Guid idUser)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var results = (await connection.QueryAsync<InformationRoleOfUser>(RoleSqlQueries.GetAllInformRoleOfUser,
            new { Id = idUser })).ToList();

        return results;
    }

    public async Task<TemplateApi<RoleDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var result = (await connection.QueryAsync<Role>(RoleSqlQueries.GetAllRole)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, result.Select(u => u.Adapt<RoleDTO>()),
            result.Count);
    }

    public Task<TemplateApi<RoleDTO>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<RoleDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<RoleDTO>> InsertAsync(RoleDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<RoleDTO>> UpdateAsync(RoleDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<RoleDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }


    #endregion
}