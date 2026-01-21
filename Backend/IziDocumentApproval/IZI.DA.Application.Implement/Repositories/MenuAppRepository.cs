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

namespace IZI.DA.Application.Implement.Repositories
{
    public class MenuAppRepository : IMenuAppRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;

        #endregion

        #region ===[ Constructor ]=================================================================

        public MenuAppRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<MenuAppDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var menu = (await connection.QueryAsync<MenuApp>(MenuAppSqlQueries.QueryGetAllMenuApp))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, menu.Select(u => u.Adapt<MenuAppDTO>()), menu.Count);
        }
        public async Task<TemplateApi<MenuAppDTO>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<MenuAppDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<MenuAppDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var menu = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = id });

            if (menu == null)
            {
                return new TemplateApi<MenuAppDTO>(null, null, "Không tìm thấy Menu !", false, 0, 0, 0, 0);
            }

            return new TemplateApi<MenuAppDTO>(menu.Adapt<MenuAppDTO>(), null, "Lấy dữ liệu thành công !", true, 0, 0, 0, 0);

        }

        public async Task<TemplateApi<MenuAppDTO>> InsertAsync(MenuAppDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(MenuAppSqlQueries.QueryInsertMenuApp, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng MenuApp",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "MenuApp",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<MenuAppDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<MenuAppDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                foreach (var id in ids)
                {
                    var listMenu = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = id }, transaction: tran);

                    if (listMenu == null)
                    {
                        tran.Rollback();
                        return new TemplateApi<MenuAppDTO>(null, null, "Không tìm thấy Menu !", false, 0, 0, 0, 0);
                    }
                    if (listMenu == null) continue;
                }

                await connection.ExecuteAsync(MenuAppSqlQueries.QueryDeleteMenuApp, new { Ids = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng MenuApp",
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
                return new TemplateApi<MenuAppDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<MenuAppDTO>> UpdateAsync(MenuAppDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {

                var menuApp = model.Adapt<MenuAppDTO>();

                await connection.ExecuteAsync(MenuAppSqlQueries.QueryUpdateMenuApp, menuApp, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng MenuApp",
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

                return new TemplateApi<MenuAppDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<MenuAppDTO>> ActiveListMenu(List<Guid> idsMenu, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<AppCustomDTO>> GetAppIdByUrl(string url, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var menus = (await connection.QueryAsync<Menu>(MenuSqlQueries.QueryGetAllMenus)).ToList();

            var menu = menus.FirstOrDefault(m => !string.IsNullOrEmpty(m.Url) && m.Url.ToLower().Trim() == url.ToLower().Trim() && m.IsActivated == true);

            if (menu == null)
            {
                return new TemplateApi<AppCustomDTO>(null, null, "Không tìm thấy Menu !", false, 0, 0, 0, 0);
            }
            else if (menu.ParentId == null)
            {
                return new TemplateApi<AppCustomDTO>(null, null, "Menu này không hợp lệ !", false, 0, 0, 0, 0);
            }

            var menuParent = menus.FirstOrDefault(m => m.Id == menu.ParentId);

            if (menuParent == null)
            {
                return new TemplateApi<AppCustomDTO>(null, null, "Không tìm thấy Menu này !", false, 0, 0, 0, 0);
            }
            else if (menuParent.IsActivated == false || menuParent.IsDeleted == true)
            {
                return new TemplateApi<AppCustomDTO>(null, null, "Menu này đã bị xóa hoặc bị khóa!", false, 0, 0, 0, 0);
            }


            var menuApp = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByIdMenuApp, new { Id = menu.Id });

            var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenuSqlQueries.QueryGetMenuAnalystById, new { MenuId = menu.Id });

            if (menuApp == null && menuAnalyst == null)
            {
                return new TemplateApi<AppCustomDTO>(null, null, "Không tìm thấy Menu", false, 0, 0, 0, 0);
            }

            var user = (await connection.QueryFirstOrDefaultAsync<UserDTO>(UserSqlQueries.UserById, new { Id = idUserCurrent }));

            if (user == null)
            {
                return new TemplateApi<AppCustomDTO>(null, null, "Không tìm thấy người dùng !", false, 0, 0, 0, 0);
            }


            var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent })).ToList();

            var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.QueryUnitParentAndChillNew, new { Id = user.UnitId })).ToList();

            Guid menuId = Guid.Empty;
            Guid appId = Guid.Empty;
            Guid analystId = Guid.Empty;

            bool flag = false;


            if (menuApp != null)
            {
                menuId = menuApp.MenuId;
                appId = menuApp.AppId;
            }
            else if (menuAnalyst != null)
            {
                menuId = menuAnalyst.MenuId;
                analystId = menuAnalyst.AnalystId;
            }


            var menuRoleMapping = (await connection.QueryAsync<MenuRoleMappingDTO>(MenusSqlQueries.QueryGetMenuRoleMappingByMenuId, new { MenuId = menuId })).ToList();

            var menuDepartmentMapping = (await connection.QueryAsync<MenuDepartmentMappingDTO>(MenusSqlQueries.QueryGetMenuDepartmentMappingByMenuId, new { MenuId = menuId })).ToList();

            if (menuRoleMapping.Count == 0 && menuDepartmentMapping.Count == 0)
            {
                flag = true;
            }
            else
            {
                var roleIds = roles.Select(r => r.Id).ToList();

                var unitIds = units.Select(u => u.Id).ToList();

                if (menuRoleMapping.Count > 0 && menuDepartmentMapping.Count > 0)
                {
                    if ((menuRoleMapping.Any(e => roleIds.Contains(e.RoleId)) && menuDepartmentMapping.Any(e => unitIds.Contains(e.UnitId)))) flag = true;
                }
                else if (menuRoleMapping.Count > 0)
                {
                    if (menuRoleMapping.Any(e => roleIds.Contains(e.RoleId))) flag = true;
                }
                else if (menuDepartmentMapping.Count > 0)
                {
                    if (menuDepartmentMapping.Any(e => unitIds.Contains(e.UnitId))) flag = true;
                }
            }


            if (!flag)
            {
                return new TemplateApi<AppCustomDTO>(null, null, "Bạn không có quyền truy cập vào ứng dụng này !", false, 0, 0, 0, 0);
            }


            AppCustomDTO appData = new AppCustomDTO();

            if (menuApp != null)
            {
                var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appId });

                if (app == null)
                {
                    return new TemplateApi<AppCustomDTO>(null, null, "Có lỗi khi lấy dữ liệu ứng dụng!", false, 0, 0, 0, 0);
                }

                appData.App = app.Adapt<AppDTO>();
            }
            else if (menuAnalyst != null)
            {
                var analyst = await connection.QueryFirstOrDefaultAsync<Analyst>(AnalystSqlQueries.GetAnalystById, new { Id = analystId });

                if (analyst == null)
                {
                    return new TemplateApi<AppCustomDTO>(null, null, "Có lỗi khi lấy dữ liệu báo cáo!", false, 0, 0, 0, 0);
                }

                var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = analyst.AppId });

                if (app == null)
                {
                    return new TemplateApi<AppCustomDTO>(null, null, "Có lỗi khi lấy dữ liệu ứng dụng!", false, 0, 0, 0, 0);
                }

                if (app.HasWorkflowConfig)
                {
                    //var workflowTemplate = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetByAppId, new { AppId = analyst.AppId });

                    //if (workflowTemplate == null)
                    //{
                    //    return new TemplateApi<AppCustomDTO>(null, null, "Có lỗi khi lấy dữ liệu quy trình!", false, 0, 0, 0, 0);
                    //}

                    //var workflowStep = await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetWorkflowStepByTemplateIdNew, new { TemplateId = workflowTemplate.Id });

                    //if (workflowTemplate == null)
                    //{
                    //    return new TemplateApi<AppCustomDTO>(null, null, "Có lỗi khi lấy dữ liệu quy trình!", false, 0, 0, 0, 0);
                    //}

                    //appData.WorkflowStep = workflowStep.Select(ws => ws.Adapt<WorkflowStepDTO>()).ToList();
                }

                appData.App = app.Adapt<AppDTO>();
                appData.Analyst = analyst.Adapt<AnalystDTO>();
            }




            return new Pagination().HandleGetByIdRespond(appData);
        }

        #endregion

    }
}
