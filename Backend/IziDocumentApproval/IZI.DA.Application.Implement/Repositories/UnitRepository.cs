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

public class UnitRepository : IUnitRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public UnitRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #endregion

    #region ===[ UnitRepository Methods ]==================================================

    public async Task<TemplateApi<UnitDTO>> GetAllUnitByIdParent(Guid idUnitParent, int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.GetUnitByParent,
            new { ParentId = idUnitParent })).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, units.Select(u => u.Adapt<UnitDTO>()),
            units.Count);
    }

    public async Task<UnitDTO> GetUnitByUnitCode(string unitCode)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var unit = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetUnitByUnitCode,
            new { UnitCode = unitCode });

        return unit.Adapt<UnitDTO>();
    }

    public async Task<TemplateApi<UnitDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.GetAllUnitIds)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, units.Select(u => u.Adapt<UnitDTO>()),
            units.Count);
    }

    public async Task<TemplateApi<UnitDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var unit = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetByIdUnit, new { Id = id });

        return new Pagination().HandleGetByIdRespond(unit.Adapt<UnitDTO>());
    }

    public async Task<TemplateApi<UnitDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.GetAllUnitAvailable)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, units.Select(u => u.Adapt<UnitDTO>()),
            units.Count);
    }

    public async Task<TemplateApi<UnitDTO>> UpdateAsync(UnitDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (!model.ParentId.HasValue || model.ParentId == Guid.Empty)
            {
                model.ParentId = null;
            }

            if (model.ParentId.HasValue)
            {
                var unitName = await connection.QueryFirstOrDefaultAsync<UnitDTO>(UnitSqlQueries.GetByIdUnit, new { Id = model.ParentId }, tran);
                if (unitName != null && model.UnitName.Trim().ToLower() == unitName.UnitName.Trim().ToLower())
                {
                    return new TemplateApi<UnitDTO>(null, null, "Tên phòng ban không được trùng với tên phòng ban cha", false, 0, 0, 0, 0);
                }
            }

            if (model.Id == model.ParentId)
            {
                return new TemplateApi<UnitDTO>(null, null, "Phòng ban cha không được trùng phòng ban con", false, 0, 0, 0, 0);
            }

            // Check for global duplicate unit name (excluding itself)
            var allUnits = (await connection.QueryAsync<Unit>(UnitSqlQueries.GetAllUnitIds, null, tran)).ToList();
            foreach (var itemChildren in allUnits)
            {
                if (itemChildren.Id != model.Id && itemChildren.UnitName.Trim().ToLower() == model.UnitName.Trim().ToLower())
                {
                    return new TemplateApi<UnitDTO>(
                        null,
                        null,
                        "Tên đơn vị: " + model.UnitName + " đã tồn tại trong hệ thống!",
                        false,
                        0, 0, 0, 0
                    );
                }
            }

            if (IsCircular(model.Id, model.ParentId, allUnits))
            {
                return new TemplateApi<UnitDTO>(
                    null,
                    null,
                    "Không thể chọn phòng ban con làm cha của chính nó!",
                    false,
                    0, 0, 0, 0
                );
            }

            await connection.ExecuteAsync(UnitSqlQueries.UpdateUnit, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Unit",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Unit",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<UnitDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    private bool IsCircular(Guid currentId, Guid? newParentId, List<Unit> allUnits)
    {
        var parent = newParentId;
        while (parent != null)
        {
            if (parent == currentId)
                return true;

            parent = allUnits.FirstOrDefault(u => u.Id == parent)?.ParentId;
        }
        return false;
    }

    public async Task<TemplateApi<UnitDTO>> InsertAsync(UnitDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            // If parentId is null, set to Guid.Empty (root)
            if (!model.ParentId.HasValue || model.ParentId == Guid.Empty)
            {
                model.ParentId = Guid.Empty;
            }

            // Prevent unit name duplicate with parent
            if (model.ParentId != Guid.Empty)
            {
                var unitName = await connection.QueryFirstOrDefaultAsync<UnitDTO>(UnitSqlQueries.GetByIdUnit, new { Id = model.ParentId }, tran);
                if (unitName != null && model.UnitName.Trim().ToLower() == unitName.UnitName.Trim().ToLower())
                {
                    return new TemplateApi<UnitDTO>(null, null, "Tên phòng ban không được trùng với tên phòng ban cha", false, 0, 0, 0, 0);
                }
            }

            // Check for global duplicate unit name
            var allUnits = (await connection.QueryAsync<Unit>(UnitSqlQueries.GetAllUnitIds, null, tran)).ToList();
            foreach (var itemChildren in allUnits)
            {
                if (itemChildren.UnitName.Trim().ToLower() == model.UnitName.Trim().ToLower())
                {
                    return new TemplateApi<UnitDTO>(
                        null,
                        null,
                        "Tên đơn vị: " + model.UnitName + " đã tồn tại trong hệ thống!",
                        false,
                        0, 0, 0, 0
                    );
                }
            }

            await connection.ExecuteAsync(UnitSqlQueries.InsertUnit, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng Unit",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "Unit",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<UnitDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<UnitDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var unitsParentAndChild = (await connection.QueryAsync<Guid>(UnitSqlQueries.QueryUnitParentAndChill,
                new { ID = ids }, tran)).ToList();

            var usedCount = await connection.ExecuteScalarAsync<int>(
            @"SELECT COUNT(1)
              FROM [dbo].[User]
              WHERE UnitId IN @Ids",
            new { Ids = unitsParentAndChild }, tran);

            //if (usedCount > 0)
            //{
            //    tran.Rollback();
            //    // 🔴 DỪNG LẠI VÀ TRẢ VỀ THÔNG BÁO
            //    return new TemplateApi<UnitDTO>(
            //        null, null,
            //        "Không thể xóa. Một số phòng ban đang được sử dụng.", // 👈 thông báo lỗi rõ ràng
            //        false, 0, 0, 0, 0
            //    );
            //}

            var units =
                (await connection.QueryAsync<Unit>(UnitSqlQueries.DeleteUnitByIds,
                    new { Ids = unitsParentAndChild },
                    tran))
                .ToList();

            await connection.ExecuteAsync(UnitSqlQueries.InsertUnitDeleted, units, tran);

            await connection.ExecuteAsync(UnitSqlQueries.DeleteUnitByIds, new { Ids = unitsParentAndChild }, tran);

            var diaries = unitsParentAndChild.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng Unit",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "Unit",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<UnitDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }
    public async Task<TemplateApi<UnitDTO>> GetByIdUnit(Guid unitId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        var result = await connection.QueryFirstOrDefaultAsync<UnitDTO>(UnitSqlQueries.QueryGetUserRoleByIdUnit, new { UnitId = unitId });
        return new TemplateApi<UnitDTO>(result, null, "Thành công !", true, 0, 0, 0, 0);
    }
    public async Task<TemplateApi<UnitDTO>> HideByList(List<Guid> ids, bool isHide, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(UnitSqlQueries.HideUnit, new { Ids = ids, IsHide = isHide }, tran);

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = isHide ? "Khóa tài khoản" : "Mở khóa tài khoản",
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

            return new TemplateApi<UnitDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }


    public async Task<TemplateApi<UnitDTO>> InsertUserByIdUnit(List<Guid> ids, Guid idUnit, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var existingUsers = (await connection.QueryAsync<Guid>(UserSqlQueries.GetUserUnitByUnitId,
               new { DepartmentId = idUnit },
               tran
           )).ToList();
            var oldUser = (await connection.QueryAsync<Guid>(
                @"SELECT UserId
                  FROM [dbo].[UserDepartmentMapping]
                  WHERE DepartmentId = @DepartmentId
                    AND IsHeadCount = 1",
                new { DepartmentId = idUnit },
                tran
            )).ToList();


            var headCountUsers = oldUser.Where(u => !ids.Contains(u)).ToList();



            if (headCountUsers.Any())
            {
                tran.Rollback();
                var userInfos = (await connection.QueryAsync<User>(UserSqlQueries.UserByIds,
                    new { Ids = headCountUsers },
                    tran
                )).ToList();
                var names = string.Join(", ", userInfos.Select(u => u.FullName));
                return new TemplateApi<UnitDTO>(null, null, $"Không thể cập nhật vì đây là phòng ban chính của các nhân sự: {names}", false, 0, 0, 0, 0);
            }
            await connection.ExecuteAsync(UserSqlQueries.DeleteUserByUnitId, new { DepartmentId = idUnit, Ids = ids },
                tran
            );

            //Thêm mới những user có trong danh sách mới mà chưa có trong DB
            var newUsers = ids.Where(id => !existingUsers.Contains(id)).ToList();
            foreach (var id in newUsers)
            {
                await connection.ExecuteAsync(UserSqlQueries.InsertUserUnitMapping, new
                {
                    Id = Guid.NewGuid(),
                    DepartmentId = idUnit,
                    UserId = id,
                    IsHeadCount = false,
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




            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng UserDepartmentMapping",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "User",
                IsSuccess = true,
                WithId = idUserCurrent
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            tran.Commit();
            return new TemplateApi<UnitDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<UnitDTO>> DeleteUserByIdUnit(List<Guid> ids, Guid idUnit, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {


            //var usedCount = await connection.ExecuteScalarAsync<int>(
            //@"SELECT COUNT(1)
            //  FROM [dbo].[UserDepartmentMapping]
            //  WHERE  UserId IN @Ids and IsHeadCount = 1",
            //new { Ids = ids }, tran);
            var headCountUsers = (await connection.QueryAsync<(Guid Id, string FullName, string UserCode)>(
                @"SELECT u.Id, u.FullName, u.UserCode
                  FROM [dbo].[UserDepartmentMapping] udm
                  INNER JOIN [dbo].[User] u ON udm.UserId = u.Id
                  WHERE udm.UserId IN @Ids",
                new { Ids = ids },
                tran
            )).ToList();


            if (headCountUsers.Any())
            {
                tran.Rollback();
                var names = string.Join(", ", headCountUsers.Select(u => u.FullName));
                return new TemplateApi<UnitDTO>(null, null,
         $"Không thể cập nhật vì các nhân sự sau đang là HeadCount: {names}", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(
            @"DELETE FROM [dbo].[UserDepartmentMapping]
              WHERE DepartmentId = @DepartmentId
                AND UserId NOT IN @Ids",
            new { DepartmentId = idUnit, Ids = ids },
            tran
        );

            // 🔹 Thêm mới những user có trong danh sách mới mà chưa có trong DB





            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng UserDepartmentMapping",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "User",
                IsSuccess = true,
                WithId = idUserCurrent
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            tran.Commit();
            return new TemplateApi<UnitDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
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



    #endregion
}
