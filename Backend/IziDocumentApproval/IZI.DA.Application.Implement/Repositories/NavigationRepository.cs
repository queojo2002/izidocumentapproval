using Dapper;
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

public class NavigationRepository : INavigationRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;

    #endregion

    #region ===[ Constructor ]=================================================================

    public NavigationRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #endregion

    #region ===[ NavigationRepository ]=================================================================

    public async Task<TemplateApi<NavigationDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var navigations = (await connection.QueryAsync<Navigation>(NavigationSqlQueries.QueryGetAllNavigation)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, navigations.Select(u => u.Adapt<NavigationDTO>()), navigations.Count);
    }
    public async Task<TemplateApi<MappingMenuDTO>> GetListMappingMenuByUserAsync(Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var menuData = (await connection.QueryAsync<MappingMenu>(MappingMenuQueries.QueryGetAllMenuMapping)).ToList();

        var navigations = (await connection.QueryAsync<MappingMenu>(MappingMenuQueries.QueryGetAllMenuMappingByIdUser, new { IdUser = idUserCurrent })).ToList();

        var user = await connection.QueryFirstOrDefaultAsync<UserDTO>(UserSqlQueries.UserById, new { Id = idUserCurrent });

        if (user == null)
            return new TemplateApi<MappingMenuDTO>(null, null, "Không tìm thấy người dùng !", false, 0, 0, 0, 0);

        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent })).ToList();

        var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.QueryUnitParentAndChillNew, new { Id = user.UnitId })).ToList();

        List<MappingMenu> menus = new List<MappingMenu>();

        foreach (var item in menuData.OrderBy(x => x.Sort))
        {
            var subMenus = (await connection.QueryAsync<MappingMenu>(MappingMenuQueries.QueryGetMappingMenuNoIsParent, new { ParentId = item.IdMenu })).OrderBy(x => x.Sort).ToList();

            if (item.TypeMenu == 1)
            {
                bool hasPermission = navigations.Any(n => n.IdMenu == item.IdMenu) || subMenus.Any(sm => navigations.Any(n => n.IdMenu == sm.IdMenu));

                if (hasPermission)
                {
                    item.Children = subMenus.Where(sm => navigations.Any(n => n.IdMenu == sm.IdMenu)).ToList();

                    menus.Add(item);
                }
                else
                {
                    continue;
                }
            }
            else
            {
                var validSubMenus = new List<MappingMenu>();

                foreach (var subItem in subMenus)
                {
                    var menuApp = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = subItem.IdMenu });
                    var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenuSqlQueries.QueryGetMenuAnalystById, new { MenuId = subItem.IdMenu });

                    // Không có App, Analyst và Url => bỏ qua
                    if (menuApp == null && menuAnalyst == null && string.IsNullOrWhiteSpace(subItem.Url))
                        continue;

                    var menuRoleMapping = (await connection.QueryAsync<MenuRoleMappingDTO>(MenusSqlQueries.QueryGetMenuRoleMappingByMenuId, new { MenuId = subItem.IdMenu })).ToList();
                    var menuDepartmentMapping = (await connection.QueryAsync<MenuDepartmentMappingDTO>(MenusSqlQueries.QueryGetMenuDepartmentMappingByMenuId, new { MenuId = subItem.IdMenu })).ToList();
                    var menuUserMapping = (await connection.QueryAsync<MenuUserMappingDTO>(MenusSqlQueries.QueryGetMenuUserMappingByMenuId, new { MenuId = subItem.IdMenu })).ToList();

                    var roleIds = roles.Select(r => r.Id).ToList();
                    var unitIds = units.Select(u => u.Id).ToList();

                    bool needUser = menuUserMapping.Any();
                    bool needRole = menuRoleMapping.Any();
                    bool needUnit = menuDepartmentMapping.Any();

                    bool isUserMatch = menuUserMapping.Any(e => e.UserId == idUserCurrent);
                    bool hasRole = menuRoleMapping.Any(e => roleIds.Contains(e.RoleId));
                    bool hasUnit = menuDepartmentMapping.Any(e => unitIds.Contains(e.UnitId));

                    bool canAccess;

                    if (needUser)
                    {
                        canAccess = isUserMatch;
                    }
                    else
                    {
                        if (!needRole && !needUnit)
                        {
                            canAccess = true;
                        }
                        else
                        {
                            canAccess = (!needRole || hasRole) && (!needUnit || hasUnit);
                        }
                    }

                    if (canAccess)
                    {
                        if (menuApp != null) subItem.AppId = menuApp.AppId;
                        if (menuAnalyst != null) subItem.AnalystId = menuAnalyst.AnalystId;

                        validSubMenus.Add(subItem);
                    }
                }



                if (validSubMenus.Any())
                {
                    item.Children = validSubMenus;
                    menus.Add(item);
                }

            }

        }
        SortChildrenRecursively(menus);

        return new Pagination().HandleGetAllRespond(0, 0, menus.Select(u => u.Adapt<MappingMenuDTO>()), menus.Count);
    }
    public async Task<TemplateApi<MappingMenuDTO>> GetListAllMappingMenuByUserAsync()
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var menuData = (await connection.QueryAsync<MappingMenu>(MappingMenuQueries.QueryGetAllMenuMapping)).ToList();


        List<MappingMenu> menus = new List<MappingMenu>();

        foreach (var item in menuData.OrderBy(x => x.Sort))
        {
            var subMenus = (await connection.QueryAsync<MappingMenu>(
                                               MappingMenuQueries.QueryGetMappingMenuNoIsParent,
                                               new { ParentId = item.IdMenu }
                                           )).OrderBy(x => x.Sort).ToList();
            if (item.TypeMenu == 1)
            {
                item.Children = subMenus;
                menus.Add(item);
            }
            else
            {
                var validSubMenus = new List<MappingMenu>();
                foreach (var subItem in subMenus)
                {
                    var menuApp = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = subItem.IdMenu });

                    var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenuSqlQueries.QueryGetMenuAnalystById, new { MenuId = subItem.IdMenu });
                    if (menuApp != null)
                    {
                        subItem.AppId = menuApp.AppId;
                    }
                    else if (menuAnalyst != null)
                    {
                        subItem.AnalystId = menuAnalyst.AnalystId;
                    }
                    validSubMenus.Add(subItem);
                }
                if (validSubMenus.Any())
                {
                    item.Children = validSubMenus;
                }
                menus.Add(item);

            }

        }
        SortChildrenRecursively(menus);

        return new Pagination().HandleGetAllRespond(0, 0, menus.Select(u => u.Adapt<MappingMenuDTO>()), menus.Count);
    }
    public async Task<TemplateApi<NavigationDTO>> GetAllByIdParent(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var navigations = (await connection.QueryAsync<Navigation>(NavigationSqlQueries.QueryNavigationByParentId,
                new { IdParent = id }))
            .ToList();

        return new Pagination().HandleGetAllRespond(0, 0, navigations.Select(u => u.Adapt<NavigationDTO>()), navigations.Count);
    }

    public async Task<TemplateApi<NavigationDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var unit = await connection.QueryFirstOrDefaultAsync<Navigation>(
            NavigationSqlQueries.QueryGetByIdNavigation, new { Id = id });

        return new Pagination().HandleGetByIdRespond(unit.Adapt<NavigationDTO>());
    }

    public Task<TemplateApi<NavigationDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<NavigationDTO>> UpdateAsync(NavigationDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var navigation = model.Adapt<Navigation>();
            await connection.ExecuteAsync(NavigationSqlQueries.QueryUpdateNavigation, navigation, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Navigation",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Navigation",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<NavigationDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<NavigationDTO>> InsertAsync(NavigationDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(NavigationSqlQueries.QueryInsertNavigation, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng Navigation",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "Navigation",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<NavigationDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<NavigationDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var navigations =
                (await connection.QueryAsync<Navigation>(NavigationSqlQueries.QueryNavigationByIds, new { Ids = ids },
                    tran))
                .ToList();

            await connection.ExecuteAsync(NavigationSqlQueries.QueryInsertNavigationDeleted, navigations, tran);

            await connection.ExecuteAsync(NavigationSqlQueries.QueryDeleteNavigation, new { Ids = ids }, tran);

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng Navigation",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "Navigation",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<NavigationDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<NavigationAndChild>> GetNavigationByIdUser(Guid idUser, int pageNumber,
        int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        // Original code before modification
        var navigations = (await connection.QueryAsync<Navigation>(NavigationSqlQueries.QueryGetAllNavigationByIdUser,
                new { IdUser = idUser }))
            .ToList();

        var result = new List<NavigationAndChild>();

        var navigationsParent = navigations.Where(e => e.IdParent == null).OrderBy(e => e.Sort).ToList();

        foreach (var item in navigationsParent)
        {
            var navigationChildren = GetNavigationChildren(item, navigations);
            result.Add(new NavigationAndChild()
            {
                Navigation = item,
                NavigationsChild = navigationChildren
            });
        }

        // Recursive function to get the children with their children
        List<NavigationChildOfChildren> GetNavigationChildren(Navigation parent, List<Navigation> allNavigations)
        {
            var navigationChildren = new List<NavigationChildOfChildren>();
            var itemChild = allNavigations.Where(e => e.IdParent == parent.Id && !e.IsHide)
                .OrderBy(e => e.Sort).ToList();

            if (itemChild.Any())
            {
                foreach (var data in itemChild)
                {
                    var navChildOfChildren = data.Adapt<NavigationChildOfChildren>();
                    var itemChildOfChild = allNavigations.Where(e => e.IdParent == data.Id).ToList();

                    if (itemChildOfChild.Any())
                    {
                        navChildOfChildren.NavigationsChildOfChild = GetNavigationChildren(data, allNavigations);
                    }

                    navigationChildren.Add(navChildOfChildren);
                }
            }

            return navigationChildren;
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            result.Select(u => u.Adapt<NavigationAndChild>()),
            result.Count);
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }
    private void SortChildrenRecursively(List<MappingMenu> menus)
    {
        if (menus == null || !menus.Any())
            return;

        menus.Sort((a, b) => (a.Sort ?? 0).CompareTo(b.Sort ?? 0));

        foreach (var menu in menus)
        {
            if (menu.Children != null && menu.Children.Any())
            {
                SortChildrenRecursively(menu.Children);
            }
        }
    }

    #endregion
}