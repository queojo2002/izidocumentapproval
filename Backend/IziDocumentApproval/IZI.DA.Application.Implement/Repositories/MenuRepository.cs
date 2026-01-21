using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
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

public class MenuRepository : IMenuRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public MenuRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #endregion
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<MenuDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var menu = (await connection.QueryAsync<Menu>(MenuSqlQueries.QueryGetAllMenus)).ToList();

        foreach (var item in menu)
        {
            var menuApp = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = item.Id });

            var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenuSqlQueries.QueryGetMenuAnalystById, new { MenuId = item.Id });

            if (menuApp != null)
            {
                item.AppId = menuApp.AppId;
            }

            if (menuAnalyst != null)
            {
                item.AnalystId = menuAnalyst.AnalystId;
            }
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, menu.Select(u => u.Adapt<MenuDTO>()), menu.Count);
    }

    public async Task<TemplateApi<MenuDTO>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        if (string.IsNullOrEmpty(searchTerm))
        {
            searchTerm = string.Empty;
        }

        var menu = (await connection.QueryAsync<Menu>(MenuSqlQueries.QueryGetAllAndSearchTermMenus, new { searchTerm = searchTerm })).ToList();

        foreach (var item in menu)
        {
            var menuApp = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = item.Id });

            var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenuSqlQueries.QueryGetMenuAnalystById, new { MenuId = item.Id });

            if (menuApp != null)
            {
                item.AppId = menuApp.AppId;
            }

            if (menuAnalyst != null)
            {
                item.AnalystId = menuAnalyst.AnalystId;
            }
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, menu.Select(u => u.Adapt<MenuDTO>()), menu.Count);
    }

    public async Task<TemplateApi<MenuDTO>> GetAllMenuParentAsync(int pageNumber, int pageSize, string? searchTerm)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        if (string.IsNullOrEmpty(searchTerm))
        {
            searchTerm = string.Empty;
        }

        var menu = (await connection.QueryAsync<Menu>(MenuSqlQueries.QueryGetMenuHaveApp, new { searchTerm = searchTerm })).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, menu.Select(u => u.Adapt<MenuDTO>()), menu.Count);
    }

    public Task<TemplateApi<MenuDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<MenuDTO>> GetMenuByAppIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var menu = await connection.QueryFirstOrDefaultAsync<Menu>(MenuSqlQueries.QueryGetMenuByAppId, new { AppId = id });

        return new Pagination().HandleGetByIdRespond(menu.Adapt<MenuDTO>());
    }

    public async Task<TemplateApi<MenuDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var menu = await connection.QueryFirstOrDefaultAsync<Menu>(MenuSqlQueries.QueryGetByIdMenu, new { Id = id });

        var menuApp = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = menu.Id });

        var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenuSqlQueries.QueryGetMenuAnalystById, new { MenuId = menu.Id });

        if (menuApp != null)
        {
            menu.AppId = menuApp.AppId;
        }

        if (menuAnalyst != null)
        {
            menu.AnalystId = menuAnalyst.AnalystId;
        }

        return new Pagination().HandleGetByIdRespond(menu.Adapt<MenuDTO>());
    }
    public async Task<TemplateApi<MappingMenuDTO>> GetMappingMenuByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var menu = await connection.QueryFirstOrDefaultAsync<MappingMenu>(MappingMenuQueries.QueryGetByIdMenu, new { Id = id });

        var menuApp = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = menu.IdMenu });

        var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenuSqlQueries.QueryGetMenuAnalystById, new { MenuId = menu.IdMenu });

        if (menuApp != null)
        {
            menu.AppId = menuApp.AppId;
        }

        if (menuAnalyst != null)
        {
            menu.AnalystId = menuAnalyst.AnalystId;
        }

        return new Pagination().HandleGetByIdRespond(menu.Adapt<MappingMenuDTO>());
    }
    public async Task<TemplateApi<MenuDTO>> GetMenuNoIsParenAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var unit = await connection.QueryFirstOrDefaultAsync<Menu>(
            MenuSqlQueries.QueryGetMenuNoIsParent, new { Id = id });

        return new Pagination().HandleGetByIdRespond(unit.Adapt<MenuDTO>());
    }
    public async Task<TemplateApi<MenuDTO>> GetListMenuHaveAppAsync(int pageNumber, int pageSize, string? searchTerm)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var menu = (await connection.QueryAsync<Menu>(MenuSqlQueries.QueryGetMenuHaveApp))
            .ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, menu.Select(u => u.Adapt<MenuDTO>()), menu.Count);
    }


    public async Task<TemplateApi<MenuDTO>> InsertAsync(MenuDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            if (model.ParentId != null)
            {
                const string query = "SELECT ParentId FROM Menus WHERE Id = @ParentId";

                var parentOfParent = await connection.ExecuteScalarAsync<Guid?>(query, new { ParentId = model.ParentId }, tran);

                if (parentOfParent != null)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Chỉ được phép tạo menu đến cấp 2.", false, 0, 0, 0, 0);

                }
            }

            await connection.ExecuteAsync(MenuSqlQueries.QueryInsertMenu, model, tran);

            if (model.AppId.HasValue)
            {
                var menuApps = await connection.QueryAsync<MenuApp>(MenuAppSqlQueries.QueryGetAllMenuApp, null, tran);

                if (menuApps.Any(e => e.AppId == model.AppId))
                {
                    return new TemplateApi<MenuDTO>(null, null, "Ứng dụng này đã được gán vào 1 menu khác.", false, 0, 0, 0, 0);
                }

                MenuAppDTO menuAppDTO = new MenuAppDTO()
                {
                    Id = Guid.NewGuid(),
                    MenuId = model.Id,
                    AppId = model.AppId.Value
                };

                await connection.ExecuteAsync(MenuAppSqlQueries.QueryInsertMenuApp, menuAppDTO, tran);
            }


            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng cho Menu",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "Menu",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<MenuDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<MenuDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach(var item in ids)
            {
                var menu = await connection.QueryFirstOrDefaultAsync<MappingMenu>(MappingMenuQueries.QueryGetByIdMenu, new { Id =  item}, tran);
                if (menu.TypeMenu == 1)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Không thể xóa menu hệ thống!", false, 0, 0, 0, 0);
                }
            }

            var mappingMenus = await connection.QueryAsync<MappingMenu>(MappingMenuQueries.QueryMappingMenuHierarchyByIds, new { Ids = ids }, tran);

            if (!mappingMenus.Any())
                return new TemplateApi<MenuDTO>(null, null, "Không tìm thấy dữ liệu cần xóa!", false, 0, 0, 0, 0);


            var menuIds = mappingMenus.Select(x => x.IdMenu).Distinct().ToList();
            var mappingMenuIds = mappingMenus.Select(x => x.Id).Distinct().ToList();

            await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuRoleMappingByMenuIds, new { MenuIds = menuIds }, tran);

            await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuDepartmentMappingByMenuIds, new { MenuIds = menuIds }, tran);

            await connection.ExecuteAsync(MenuAppSqlQueries.QueryDeleteMenuApp, new { Ids = menuIds }, tran);

            await connection.ExecuteAsync(MenuSqlQueries.QueryDeleteMenuAnalyst, new { Ids = menuIds }, tran);

            await connection.ExecuteAsync(MenuSqlQueries.QueryDeleteMenu, new { Ids = menuIds }, tran);

            await connection.ExecuteAsync(MappingMenuQueries.QueryDeleteMappingMenu, new { Ids = mappingMenuIds }, tran);

            var diaries = mappingMenuIds.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa menu và toàn bộ menu con",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "Menu",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<MenuDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<MenuDTO>> UpdateAsync(MenuDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (model.ParentId != null)
            {
                const string checkParentExist = "SELECT COUNT(1) FROM Menus WHERE Id = @ParentId";

                var parentExists = await connection.ExecuteScalarAsync<int>(checkParentExist, new { ParentId = model.ParentId }, tran);

                if (parentExists == 0)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Menu cha không tồn tại.", false, 0, 0, 0, 0);
                }

                const string query = "SELECT ParentId FROM Menus WHERE Id = @ParentId";

                var parentOfParent = await connection.ExecuteScalarAsync<Guid?>(query, new { ParentId = model.ParentId }, tran);

                if (parentOfParent != null)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Chỉ được phép tạo hoặc cập nhật menu đến cấp 2.", false, 0, 0, 0, 0);
                }
            }

            var menu = model.Adapt<Menu>();

            var idsMenu = new List<Guid> { menu.Id };

            if (model.AppId.HasValue)
            {
                var menuApps = await connection.QueryAsync<MenuApp>(MenuAppSqlQueries.QueryGetAllMenuApp, null, tran);

                if (menuApps.Any(e => e.AppId == model.AppId && e.MenuId != model.Id))
                {
                    return new TemplateApi<MenuDTO>(null, null, "Ứng dụng này đã được gán vào 1 menu khác.", false, 0, 0, 0, 0);
                }

                var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = model.AppId }, tran);

                //if (app != null && app.HasWorkflowConfig)
                //{
                //    var workflowTemplate = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryWorkflowTemplateByTemplateId, new { AppId = model.AppId }, tran);

                //    if (workflowTemplate == null)
                //    {
                //        return new TemplateApi<MenuDTO>(null, null, "Ứng dụng này cần có cấu hình quy trình trước khi gán vào menu.", false, 0, 0, 0, 0);
                //    }
                //}

                MenuAppDTO menuAppDTO = new MenuAppDTO()
                {
                    Id = Guid.NewGuid(),
                    MenuId = model.Id,
                    AppId = model.AppId.Value
                };

                await connection.ExecuteAsync(MenuSqlQueries.QueryDeleteMenuAnalyst, new { Ids = idsMenu }, tran);

                await connection.ExecuteAsync(MenuAppSqlQueries.QueryDeleteMenuAppByMenuId, new { MenuId = menu.Id }, tran);

                await connection.ExecuteAsync(MenuAppSqlQueries.QueryInsertMenuApp, menuAppDTO, tran);
            }
            else if (model.AnalystId.HasValue)
            {
                var menuAnalysts = await connection.QueryAsync<MenuAnalyst>(MenuSqlQueries.QueryGetAllMenuAnalyst, null, tran);

                if (menuAnalysts.Any(e => e.AnalystId == model.AnalystId && e.MenuId != model.Id))
                {
                    return new TemplateApi<MenuDTO>(null, null, "Báo cáo này đã được gán vào 1 menu khác.", false, 0, 0, 0, 0);
                }

                MenuAnalystDTO menuAnalystDTO = new MenuAnalystDTO()
                {
                    Id = Guid.NewGuid(),
                    MenuId = model.Id,
                    AnalystId = model.AnalystId.Value
                };

                await connection.ExecuteAsync(MenuSqlQueries.QueryDeleteMenuAnalyst, new { Ids = idsMenu }, tran);

                await connection.ExecuteAsync(MenuAppSqlQueries.QueryDeleteMenuAppByMenuId, new { MenuId = menu.Id }, tran);

                await connection.ExecuteAsync(MenuSqlQueries.QueryInsertMenuAnalyst, menuAnalystDTO, tran);

            }
            else
            {
                await connection.ExecuteAsync(MenuAppSqlQueries.QueryDeleteMenuAppByMenuId, new { MenuId = menu.Id }, tran);
                await connection.ExecuteAsync(MenuAppSqlQueries.QueryDeleteMenuAnalystByMenuId, new { MenuId = menu.Id }, tran);
            }


            await connection.ExecuteAsync(MenuSqlQueries.QueryUpdateMenu, menu, tran);


            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Menu",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Menu",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<MenuDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }
    public async Task<TemplateApi<MappingMenuDTO>> UpdateMappingMenuAsync(MappingMenuDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            await connection.ExecuteAsync(MappingMenuQueries.QueryUpdateMappingMenu, model, tran);
            tran.Commit();

            return new TemplateApi<MappingMenuDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<MenuDTO>> ActiveListMenu(List<Guid> idsMenu, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var menus = await connection.QueryAsync<Menu>(MenuSqlQueries.QueryGetAllChild, new { Ids = idsMenu }, tran);

            if (menus.Count() == 0)
            {
                return new TemplateApi<MenuDTO>(null, null, "Không tìm thấy menu nào để kích hoạt !", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(MenuSqlQueries.QueryActiveListMenu, new { IdsMenu = menus.Select(e => e.Id), Modified = DateTimeOffset.Now, ModifiedById = idUserCurrent, ModifiedBy = fullName, ModifiedByFullName = fullName }, transaction: tran);

            var diaries = idsMenu.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã kích hoạt từ bảng Menu",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = $"Menu",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();

            return new TemplateApi<MenuDTO>(null, null, "Kích hoạt thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<MenuDTO>(null, null, "Kích hoạt không thành công !" + ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<MenuDTO>> GetListMenuByUserAsync(Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        List<Menu> menus = new List<Menu>();

        var menuData = (await connection.QueryAsync<Menu>(MenuSqlQueries.QueryGetAllMenuIsParent)).ToList();

        var user = (await connection.QueryFirstOrDefaultAsync<UserDTO>(UserSqlQueries.UserById, new { Id = idUserCurrent }));

        if (user == null)
        {
            return new TemplateApi<MenuDTO>(null, null, "Không tìm thấy người dùng !", false, 0, 0, 0, 0);
        }


        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent })).ToList();

        var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.QueryUnitParentAndChillNew, new { Id = user.UnitId })).ToList();


        foreach (var item in menuData)
        {
            bool flagAddParent = false;

            var menu = await connection.QueryAsync<Menu>(MenuSqlQueries.QueryGetMenuNoIsParent, new { ParentId = item.Id });

            foreach (var subItem in menu)
            {
                bool flagAddSubItem = false;

                var menuApp = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = subItem.Id });

                var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenuSqlQueries.QueryGetMenuAnalystById, new { MenuId = subItem.Id });

                if (menuApp != null || menuAnalyst != null || !string.IsNullOrWhiteSpace(subItem.Url))
                {
                    var menuRoleMapping = (await connection.QueryAsync<MenuRoleMappingDTO>(MenusSqlQueries.QueryGetMenuRoleMappingByMenuId, new { MenuId = subItem.Id })).ToList();

                    var menuDepartmentMapping = (await connection.QueryAsync<MenuDepartmentMappingDTO>(MenusSqlQueries.QueryGetMenuDepartmentMappingByMenuId, new { MenuId = subItem.Id })).ToList();

                    var menuUserMapping = (await connection.QueryAsync<MenuUserMappingDTO>(MenusSqlQueries.QueryGetMenuUserMappingByMenuId, new { MenuId = subItem.Id })).ToList();


                    // Ưu tiên phân quyền theo người dùng
                    if (menuUserMapping.Any(e => e.UserId == idUserCurrent))
                    {
                        flagAddSubItem = true;
                    }

                    else
                    {
                        if (menuRoleMapping.Count == 0 && menuDepartmentMapping.Count == 0)
                        {
                            flagAddSubItem = true;
                        }
                        else
                        {
                            var roleIds = roles.Select(r => r.Id).ToList();

                            var unitIds = units.Select(u => u.Id).ToList();

                            if (menuRoleMapping.Count > 0 && menuDepartmentMapping.Count > 0)
                            {
                                if ((menuRoleMapping.Any(e => roleIds.Contains(e.RoleId)) && menuDepartmentMapping.Any(e => unitIds.Contains(e.UnitId)))) flagAddSubItem = true;
                            }
                            else if (menuRoleMapping.Count > 0)
                            {
                                if (menuRoleMapping.Any(e => roleIds.Contains(e.RoleId))) flagAddSubItem = true;
                            }
                            else if (menuDepartmentMapping.Count > 0)
                            {
                                if (menuDepartmentMapping.Any(e => unitIds.Contains(e.UnitId))) flagAddSubItem = true;
                            }


                        }
                    }



                    if (flagAddSubItem == true)
                    {
                        flagAddParent = true;


                        if (menuApp != null)
                        {
                            subItem.AppId = menuApp.AppId;
                        }
                        else if (menuAnalyst != null)
                        {
                            subItem.AnalystId = menuAnalyst.AnalystId;
                        }

                        menus.Add(subItem);
                    }
                }

            }

            if (flagAddParent == true) menus.Add(item);
        }

        return new Pagination().HandleGetAllRespond(0, 0, menus.Select(u => u.Adapt<MenuDTO>()), menus.Count);
    }

    public async Task<TemplateApi<MenuDTO>> InsertPermissions(MenuPermissions menuPermissions, Guid idUserCurrent, string nameUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            // Xóa trước
            await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuDepartmentMapping, new { MenuIds = menuPermissions.MenuId }, transaction: tran);
            await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuRoleMapping, new { MenuIds = menuPermissions.MenuId }, transaction: tran);
            await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuUserMapping, new { MenuIds = menuPermissions.MenuId }, transaction: tran);

            // Thêm mới nếu có dữ liệu
            var hasUnits = menuPermissions.UnitIds?.Any() == true;
            var hasRoles = menuPermissions.RoleIds?.Any() == true;
            var hasUsers = menuPermissions.UserIds?.Any() == true;

            if (hasUnits)
            {
                foreach (var unitId in menuPermissions.UnitIds!)
                {
                    var departmentMappings = new MenuDepartmentMappingDTO
                    {
                        Id = Guid.NewGuid(),
                        MenuId = menuPermissions.MenuId,
                        UnitId = unitId,
                        IsDeleted = false,
                        Created = DateTime.Now,
                        Modified = DateTime.Now,
                        CreatedById = idUserCurrent,
                        ModifiedById = idUserCurrent,
                        CreatedBy = nameUserCurrent,
                        ModifiedBy = nameUserCurrent,
                        CreatedByFullName = nameUserCurrent,
                        ModifiedByFullName = nameUserCurrent
                    };
                    await connection.ExecuteAsync(MenusSqlQueries.QueryInsertMenuDepartmentMapping, departmentMappings, transaction: tran);
                }
            }

            if (hasRoles)
            {
                foreach (var roleId in menuPermissions.RoleIds!)
                {
                    var roleMapping = new MenuRoleMappingDTO
                    {
                        Id = Guid.NewGuid(),
                        MenuId = menuPermissions.MenuId,
                        RoleId = roleId,
                        IsDeleted = false,
                        Created = DateTimeOffset.Now,
                        Modified = DateTimeOffset.Now,
                        CreatedById = idUserCurrent,
                        ModifiedById = idUserCurrent,
                        CreatedBy = nameUserCurrent,
                        ModifiedBy = nameUserCurrent,
                        CreatedByFullName = nameUserCurrent,
                        ModifiedByFullName = nameUserCurrent
                    };

                    await connection.ExecuteAsync(MenusSqlQueries.QueryInsertMenuRoleMapping, roleMapping, transaction: tran);
                }
            }
            if (hasUsers)
            {
                foreach (var userId in menuPermissions.UserIds!)
                {
                    var userMapping = new MenuUserMappingDTO
                    {
                        Id = Guid.NewGuid(),
                        MenuId = menuPermissions.MenuId,
                        UserId = userId,
                        IsDeleted = false,
                        Created = DateTimeOffset.Now,
                        Modified = DateTimeOffset.Now,
                        CreatedById = idUserCurrent,
                        ModifiedById = idUserCurrent,
                        CreatedBy = nameUserCurrent,
                        ModifiedBy = nameUserCurrent,
                        CreatedByFullName = nameUserCurrent,
                        ModifiedByFullName = nameUserCurrent
                    };

                    await connection.ExecuteAsync(MenusSqlQueries.QueryInsertMenuUserMapping, userMapping, transaction: tran);
                }
            }

            tran.Commit();

            return new TemplateApi<MenuDTO>(null, null, "Thao tác cấu hình phân quyền thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<MenuDTO>(null, null, "Thao tác cấu hình phân quyền không thành công !" + ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<MenuPermissions>> GetListUserPermissionByMenuId(Guid menuId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = (await connection.QueryAsync<MenuUserMappingDTO>(MenusSqlQueries.QueryGetMenuUserMappingByMenuId, new { MenuId = menuId })).ToList();

        var userIds = data?.Select(u => u.UserId).Distinct().ToList() ?? new List<Guid>();

        MenuPermissions menuPermissions = new MenuPermissions();

        if (userIds != null && userIds.Count > 0)
        {
            menuPermissions.MenuId = menuId;
            menuPermissions.UserIds = userIds;
        }
        ;

        return new Pagination().HandleGetByIdRespond(menuPermissions);
    }
    public async Task<TemplateApi<MenuPermissions>> GetListRolePermissionByMenuId(Guid menuId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = (await connection.QueryAsync<MenuRoleMappingDTO>(MenusSqlQueries.QueryGetMenuRoleMappingByMenuId, new { MenuId = menuId })).ToList();

        var roleIds = data?.Select(u => u.RoleId).Distinct().ToList() ?? new List<Guid>();

        MenuPermissions menuPermissions = new MenuPermissions();

        if (roleIds != null && roleIds.Count > 0)
        {
            menuPermissions.MenuId = menuId;
            menuPermissions.RoleIds = roleIds;
        }
        ;

        return new Pagination().HandleGetByIdRespond(menuPermissions);
    }

    public async Task<TemplateApi<MenuPermissions>> GetListUnitPermissionByMenuId(Guid menuId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = (await connection.QueryAsync<MenuDepartmentMappingDTO>(MenusSqlQueries.QueryGetMenuDepartmentMappingByMenuId, new { MenuId = menuId })).ToList();

        var unitIds = data?.Select(u => u.UnitId).Distinct().ToList() ?? new List<Guid>();

        MenuPermissions menuPermissions = new MenuPermissions();

        if (unitIds != null && unitIds.Count > 0)
        {
            menuPermissions.MenuId = menuId;
            menuPermissions.UnitIds = unitIds;
        }
        ;

        return new Pagination().HandleGetByIdRespond(menuPermissions);
    }

    public async Task<TemplateApi<MenuDTO>> InsertMenuCustom(MenuAddRequestDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {

            if (model.ParentId != null)
            {
                const string query = "SELECT ParentId FROM Menus WHERE Id = @ParentId";

                var parentOfParent = await connection.ExecuteScalarAsync<Guid?>(query, new { ParentId = model.ParentId }, tran);

                if (parentOfParent != null)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Chỉ được phép tạo menu đến cấp 2.", false, 0, 0, 0, 0);

                }
            }
            else if (model.ParentId == null)
            {
                if (model.TypeOption == 1 || model.TypeOption == 2)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Menu cha thì không thể thêm báo cáo hoặc ứng dụng.", false, 0, 0, 0, 0);
                }
                else if (!string.IsNullOrWhiteSpace(model.Url) || model.CustomUrl == true)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Menu cha không thể có URL tùy chỉnh.", false, 0, 0, 0, 0);
                }
                else if (model.AppId.HasValue || model.AnalystId.HasValue)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Menu cha không thể có ứng dụng hoặc báo cáo.", false, 0, 0, 0, 0);
                }
            }
            MappingMenuDTO mappingMenuDTO = new MappingMenuDTO()
            {
                Id = Guid.NewGuid(),
                MenuName = model.Name,
                IdMenu = model.Id,
                IdParent = model.ParentId,
                Icon = model.IconUrl,
                Url = model.Url,
                TypeMenu = 2,
                Created = DateTime.Now,
            };

            await connection.ExecuteAsync(MappingMenuQueries.QueryInsertMappingMenu, mappingMenuDTO, tran);
            await connection.ExecuteAsync(MenuSqlQueries.QueryInsertMenu, model, tran);

            if (model.ParentId != null)
            {
                if (model.TypeOption != 1 && model.TypeOption != 2 && model.TypeOption != 3)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Loại cần áp dụng không hợp lệ.", false, 0, 0, 0, 0);
                }

                if (model.TypeOption == 1 && !model.AppId.HasValue)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Vui lòng chọn ứng dụng cần áp dụng cho menu này!", false, 0, 0, 0, 0);
                }
                else if (model.TypeOption == 2 && !model.AnalystId.HasValue)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Vui lòng chọn báo cáo cần áp dụng cho menu này!", false, 0, 0, 0, 0);
                }

                if (model.CustomUrl == true && string.IsNullOrWhiteSpace(model.Url))
                {
                    return new TemplateApi<MenuDTO>(null, null, "Vui lòng nhập URL tùy chỉnh cho menu này!", false, 0, 0, 0, 0);
                }

                if (model.TypeOption == 1 && model.AppId.HasValue)
                {
                    var menuApps = await connection.QueryAsync<MenuApp>(MenuAppSqlQueries.QueryGetAllMenuApp, null, tran);

                    if (menuApps.Any(e => e.AppId == model.AppId))
                    {
                        return new TemplateApi<MenuDTO>(null, null, "Ứng dụng này đã được gán vào 1 menu khác.", false, 0, 0, 0, 0);
                    }

                    //var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = model.AppId }, tran);

                    //if (app != null && app.HasWorkflowConfig)
                    //{
                    //    var workflowTemplate = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryWorkflowTemplateByTemplateId, new { AppId = model.AppId }, tran);

                    //    if (workflowTemplate == null)
                    //    {
                    //        return new TemplateApi<MenuDTO>(null, null, "Ứng dụng này cần có cấu hình quy trình trước khi gán vào menu.", false, 0, 0, 0, 0);
                    //    }
                    //}

                    var checkAppDetails = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryCheckDeleteByAppIdDetails, new { AppIdDetails = model.AppId }, transaction: tran);

                    if (checkAppDetails != null)
                    {
                        return new TemplateApi<MenuDTO>(null, null, "Ứng dụng này đã được làm chi tiết cho 1 ứng dụng khác nên không thể gán vào menu.", false, 0, 0, 0, 0);
                    }

                    MenuAppDTO menuAppDTO = new MenuAppDTO()
                    {
                        Id = Guid.NewGuid(),
                        MenuId = model.Id,
                        AppId = model.AppId.Value
                    };

                    await connection.ExecuteAsync(MenuAppSqlQueries.QueryInsertMenuApp, menuAppDTO, tran);
                }
                else if (model.TypeOption == 2 && model.AnalystId.HasValue)
                {
                    var menuAnalysts = await connection.QueryAsync<MenuAnalyst>(MenuSqlQueries.QueryGetAllMenuAnalyst, null, tran);

                    if (menuAnalysts.Any(e => e.AnalystId == model.AnalystId))
                    {
                        return new TemplateApi<MenuDTO>(null, null, "Báo cáo này đã được gán vào 1 menu khác.", false, 0, 0, 0, 0);
                    }

                    MenuAnalystDTO menuAnalystDTO = new MenuAnalystDTO()
                    {
                        Id = Guid.NewGuid(),
                        MenuId = model.Id,
                        AnalystId = model.AnalystId.Value
                    };

                    await connection.ExecuteAsync(MenuSqlQueries.QueryInsertMenuAnalyst, menuAnalystDTO, tran);
                }
            }


            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng cho Menu",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "Menu",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<MenuDTO>(null, null, "Thêm mới dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<MenuDTO>> SortMenu(List<MenuDTO> models, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var menus = await connection.QueryAsync<Menu>(MenuSqlQueries.QueryGetByIds, new { Ids = models.Select(e => e.Id).ToList() }, tran);

            if (menus == null || menus.Count() == 0)
            {
                return new TemplateApi<MenuDTO>(null, null, "Dữ liệu không hợp lệ!", false, 0, 0, 0, 0);
            }

            for (int i = 0; i < models.Count; i++)
            {
                var menu = menus.FirstOrDefault(e => e.Id == models[i].Id);

                if (menu == null)
                {
                    return new TemplateApi<MenuDTO>(null, null, "Dữ liệu không hợp lệ!", false, 0, 0, 0, 0);
                }

                await connection.ExecuteAsync("UPDATE Menus SET [Sort] = @Sort WHERE Id = @Id", new { Sort = i + 1, Id = menu.Id }, tran);
            }


            var diaries = new List<Diary>();

            foreach (var menu in models)
            {
                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật thứ tự bảng Menu: {menu.Name} (Order = {menu.Sort})",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật Menu",
                    Operation = "Update",
                    Table = "Menu",
                    IsSuccess = true,
                    WithId = menu.Id
                };
                diaries.Add(diary);
            }

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();

            return new TemplateApi<MenuDTO>(null, null, "Cập nhật thứ tự thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            throw;
        }
    }
    public async Task<TemplateApi<MappingMenuDTO>> SortMappingMenu(List<MappingMenuDTO> models, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {


            var menus = await connection.QueryAsync<MappingMenu>(MappingMenuQueries.QueryMappingMenuByIds, new { Ids = models.Select(e => e.Id).ToList() }, tran);

            if (menus == null || menus.Count() == 0)
            {
                return new TemplateApi<MappingMenuDTO>(null, null, "Dữ liệu không hợp lệ!", false, 0, 0, 0, 0);
            }

            for (int i = 0; i < models.Count; i++)
            {
                var menu = menus.FirstOrDefault(e => e.Id == models[i].Id);

                if (menu == null)
                {
                    return new TemplateApi<MappingMenuDTO>(null, null, "Dữ liệu không hợp lệ!", false, 0, 0, 0, 0);
                }

                await connection.ExecuteAsync("UPDATE MappingMenu SET [Sort] = @Sort WHERE Id = @Id", new { Sort = i + 1, Id = menu.Id }, tran);
            }


            var diaries = new List<Diary>();

            foreach (var menu in models)
            {
                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật thứ tự bảng Menu: {menu.MenuName} (Order = {menu.Sort})",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật Menu",
                    Operation = "Update",
                    Table = "Menu",
                    IsSuccess = true,
                    WithId = menu.Id
                };
                diaries.Add(diary);
            }

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();

            return new TemplateApi<MappingMenuDTO>(null, null, "Cập nhật thứ tự thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            throw;
        }
    }
}


