using Dapper;
using IZI.DA.Application.Dto.Args;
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

public class UserRepository : IUserRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public UserRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #endregion

    #region ===[ CRUD TABLE USER ]=================================================================

    public async Task<TemplateApi<UserDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var users = (await connection.QueryAsync<UserDTO>(UserSqlQueries.AllUser)).ToList();


        foreach (var user in users)
        {
            var roles = (await connection.QueryAsync<RoleDTO>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = user.Id })).ToList();
            user.RoleList = roles;

            var userUnits = await connection.QueryAsync<UnitRequestArgs>(UserSqlQueries.GetUserUnitByUserId, new { UserId = user.Id });
            user.UserUnitList = userUnits.ToList();

            var userTypes = await connection.QueryAsync<UserTypeDTO>(UserSqlQueries.GetUserTypeByUserId, new { UserId = user.Id });
            user.UserTypeList = userTypes.ToList();
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, users.Select(u => u.Adapt<UserDTO>()), users.Count);
    }

    public async Task<TemplateApi<UserDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<UserDTO>(UserSqlQueries.UserById, new { Id = id });
        var userUnits = await connection.QueryAsync<UnitRequestArgs>(UserSqlQueries.GetUserUnitByUserId, new { UserId = id });
        user.UserUnitList = userUnits.ToList();
        var userTypes = await connection.QueryAsync<UserTypeDTO>(UserSqlQueries.GetUserTypeByUserId, new { UserId = id });
        user.UserTypeList = userTypes.ToList();

        return new Pagination().HandleGetByIdRespond(user.Adapt<UserDTO>());
    }

    public async Task<TemplateApi<UserDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var users = (await connection.QueryAsync<User>(UserSqlQueries.AllUserAvailable)).ToList();
        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, users.Select(u => u.Adapt<UserDTO>()),
        users.Count);
    }

    public async Task<TemplateApi<UserDTO>> UpdateAsync(UserDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var user = model.Adapt<User>();

            await connection.ExecuteAsync(UserSqlQueries.UpdateUser, user, tran);
            await connection.ExecuteAsync(UserSqlQueries.DeleteUserUnitMappingByUserId, new { UserId = model.Id }, tran);

            if (model.UserUnitList != null && model.UserTypeList.Any())
            {
                foreach (var type in model.UserUnitList)
                {
                    await connection.ExecuteAsync(UserSqlQueries.InsertUserUnitMapping, new
                    {
                        Id = Guid.NewGuid(),
                        DepartmentId = type.Id,
                        UserId = model.Id,
                        IsHeadCount = type.IsHeadCount,
                        IsDeleted = false,
                        Created = DateTime.Now,
                        CreatedById = idUserCurrent,
                        CreatedBy = fullName,
                        CreatedByFullName = fullName,
                        Modified = DateTime.UtcNow,
                        ModifiedById = idUserCurrent,
                        ModifiedBy = fullName,
                        ModifiedByFullName = fullName
                    }, tran);
                }
            }

            await connection.ExecuteAsync(UserSqlQueries.DeleteUserTypeMappingByUserId, new { UserId = model.Id }, tran);

            if (model.UserTypeList != null && model.UserTypeList.Any())
            {
                foreach (var type in model.UserTypeList)
                {
                    await connection.ExecuteAsync(UserSqlQueries.InsertUserTypeMapping, new
                    {
                        Id = Guid.NewGuid(),
                        UserId = model.Id,
                        UserTypeId = type.Id
                    }, tran);
                }
            }

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng User",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "User",
                IsSuccess = true,
                WithId = user.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            tran.Commit();
            return new TemplateApi<UserDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public Task<TemplateApi<UserDTO>> InsertAsync(UserDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<UserDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var apps = (await connection.QueryAsync<App>(AppSqlQueries.QueryGetAllApps, transaction: tran)).ToList();

            foreach (var id in ids)
            {
                await connection.ExecuteAsync(UserRoleSqlQueries.QueryDeleteUserRoleByIdUser, new { IdUser = id }, tran);

                var blockingTables = (await connection.QueryAsync<string>(UserSqlQueries.IsUserDeletableQuery, new { Id = id }, tran)).ToList();

                if (blockingTables.Any())
                {
                    var tableNames = string.Join(", ", blockingTables);

                    return new TemplateApi<UserDTO>(null, null, $"Không thể xóa tài khoản vì đang tồn tại dữ liệu.", false, 0, 0, 0, 0);
                }

                foreach (var app in apps)
                {
                    var result = await connection.QueryFirstOrDefaultAsync<int?>($@"SELECT TOP 1 1 FROM [{app.AppCode}] WHERE CreatedBy = @CreatedBy", new { CreatedBy = id }, transaction: tran);

                    if (result.HasValue)
                    {
                        return new TemplateApi<UserDTO>(null, null, $"Người dùng này đã tồn tại dữ liệu trong ứng dụng {app.AppCode} nên không thể xóa. Bạn có thể khóa người dùng này hoặc liên hệ quản trị viên để thực hiện thao tác khác.", false, 0, 0, 0, 0);
                    }
                }


                await connection.ExecuteAsync(UserSqlQueries.DeleteUser, new { Id = id }, tran);
                await connection.ExecuteAsync(UserSqlQueries.DeleteUserUnitMappingByUserId, new { UserId = id }, tran);
                await connection.ExecuteAsync(UserSqlQueries.DeleteUserTypeMappingByUserId, new { UserId = id }, tran);
            }

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng User",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "User",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<UserDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<UserDTO>> HideByList(List<Guid> ids, bool isLock, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(UserSqlQueries.HideUser, new { Ids = ids, IsLocked = isLock }, tran);

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = isLock ? "Khóa tài khoản" : "Mở khóa tài khoản",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "User",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);
            tran.Commit();

            return new TemplateApi<UserDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<UserAndRole>> GetUserAndRole(Guid idUser)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUser });

        var roleOfUser = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUser }))
            .ToList();

        var userAndRole = new UserAndRole()
        {
            User = user.Adapt<UserDTO>(),
            Roles = roleOfUser
        };

        return new Pagination().HandleGetByIdRespond(userAndRole.Adapt<UserAndRole>());
    }

    public async Task<TemplateApi<UserDTO>> UserByIdInternal(Guid idUser)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUser });
        return new Pagination().HandleGetByIdRespond(user.Adapt<UserDTO>());
    }

    public async Task<TemplateApi<UserDTO>> InsertUser(UserDTO newUser, Guid idUserCurrent, string fullName, string password, string salt)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        using var tran = connection.BeginTransaction();

        try
        {

            var user = newUser.Adapt<User>();
            user.Password = password;
            user.Salt = salt;

            if (newUser.UserUnitList != null && newUser.UserUnitList.Any())
            {
                foreach (var type in newUser.UserUnitList)
                {
                    await connection.ExecuteAsync(UserSqlQueries.InsertUserUnitMapping, new
                    {
                        Id = Guid.NewGuid(),
                        DepartmentId = type.Id,
                        UserId = newUser.Id,
                        IsHeadCount = type.IsHeadCount,
                        IsDeleted = false,
                        Created = DateTime.Now,
                        CreatedById = idUserCurrent,
                        CreatedBy = fullName,
                        CreatedByFullName = fullName,
                        Modified = DateTime.UtcNow,
                        ModifiedById = idUserCurrent,
                        ModifiedBy = fullName,
                        ModifiedByFullName = fullName
                    }, tran);
                }
            }

            await connection.ExecuteAsync(UserSqlQueries.InsertUser, user, tran);

            if (newUser.UserTypeList != null && newUser.UserTypeList.Any())
            {
                foreach (var type in newUser.UserTypeList)
                {
                    await connection.ExecuteAsync(UserSqlQueries.InsertUserTypeMapping, new
                    {
                        Id = Guid.NewGuid(),
                        UserId = newUser.Id,
                        UserTypeId = type.Id
                    }, tran);
                }
            }

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng User",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "User",
                IsSuccess = true,
                WithId = user.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<UserDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }


    #endregion

    #region ===[ LOGIN AND REGISTER ACCOUNT ]=================================================================

    public async Task<TemplateApi<UserDTO>> UserByEmail(string email)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserByEmail, new { Email = email });

        return new Pagination().HandleGetByIdRespond(user.Adapt<UserDTO>());
    }
    public async Task<TemplateApi<UserDTO>> UserByUserName(string userName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserByUserName, new { UserName = userName });

        return new Pagination().HandleGetByIdRespond(user.Adapt<UserDTO>());
    }

    public async Task<TemplateApi<UserDTO>> ActiveUserByCode(string email, string code)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var user = connection.QueryFirstOrDefault<User>(UserSqlQueries.UserByEmail, new { Email = email }, tran);

            if (user is null)
            {
                return new TemplateApi<UserDTO>(null, null, "Email không tồn tại !", true, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(UserSqlQueries.ActiveUser, new { user.Id }, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{user.FullName} đã cập nhật bảng User",
                UserId = user.Id,
                UserName = user.FullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "User",
                IsSuccess = true,
                WithId = user.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<UserDTO>(null, null, "Kích hoạt thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<UserDTO>> UpdateActiveCode(string code, string email)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var user = connection.QueryFirstOrDefault<User>(UserSqlQueries.UserByEmail, new { Email = email }, tran);

            if (user is null)
            {
                return new TemplateApi<UserDTO>(null, null, "Email không tồn tại !", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(UserSqlQueries.UpdateCodeUser, new { ActiveCode = code, user.Id }, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{user.FullName} đã cập nhật bảng User",
                UserId = user.Id,
                UserName = user.FullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "User",
                IsSuccess = true,
                WithId = user.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<UserDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<UserDTO>> UpdatePassword(string email, string newPassword, string salt)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var user = connection.QueryFirstOrDefault<User>(UserSqlQueries.UserByEmail, new { Email = email }, tran);

            if (user is null)
                return new TemplateApi<UserDTO>(null, null, "Email không tồn tại !", false, 0, 0, 0, 0);


            await connection.ExecuteAsync(UserSqlQueries.UpdatePasswordUser, new { Password = newPassword, user.Id },
                tran);
            await connection.ExecuteAsync(UserSqlQueries.UpdateSaltUser, new { Salt = salt, user.Id }, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{user.FullName} đã cập nhật bảng User",
                UserId = user.Id,
                UserName = user.FullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "User",
                IsSuccess = true,
                WithId = user.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<UserDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<UserDTO>> GetListUserByIdUnit(Guid idUnit, int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var users = (await connection.QueryAsync<UserDTO>(UserSqlQueries.GetListUserByIdUnit, new { DepartmentId = idUnit })).ToList();

        foreach (var user in users)
        {
            var roles = (await connection.QueryAsync<RoleDTO>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = user.Id })).ToList();

            user.RoleList = roles;
            var userUnits = await connection.QueryAsync<UnitRequestArgs>(UserSqlQueries.GetUserUnitByUserId, new { UserId = user.Id });
            user.UserUnitList = userUnits.ToList();
            var userTypes = await connection.QueryAsync<UserTypeDTO>(UserSqlQueries.GetUserTypeByUserId, new { UserId = user.Id });
            user.UserTypeList = userTypes.ToList();
        }

        users = users.OrderByDescending(u => u.UserUnitList.Any(x => x.Id == idUnit && (x.IsHeadCount ?? false))).ThenBy(u => u.FullName).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, users.Select(u => u.Adapt<UserDTO>()), users.Count);

    }
    public async Task<TemplateApi<UserDTO>> GetListUserByIdUnitParentAndChildren(Guid idUnit, int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var users = (await connection.QueryAsync<UserDTO>(UserSqlQueries.GetListUserByIdUnitParentAndChilldren, new { IdUnit = idUnit })).ToList();

        foreach (var user in users)
        {
            var roles = (await connection.QueryAsync<RoleDTO>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = user.Id })).ToList();

            user.RoleList = roles;
            var userUnits = await connection.QueryAsync<UnitRequestArgs>(UserSqlQueries.GetUserUnitByUserId, new { UserId = user.Id });
            user.UserUnitList = userUnits.ToList();
            var userTypes = await connection.QueryAsync<UserTypeDTO>(UserSqlQueries.GetUserTypeByUserId, new { UserId = user.Id });
            user.UserTypeList = userTypes.ToList();
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, users.Select(u => u.Adapt<UserDTO>()), users.Count);
    }
    #endregion
}

