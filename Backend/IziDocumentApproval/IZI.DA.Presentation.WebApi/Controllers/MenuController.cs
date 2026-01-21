using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Menu;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;

[Route("api/v1/menu")]
[ApiController]
public class MenuController : ControllerBase
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<MenuController> _logger;

    #endregion
    #region ===[ Constructor ]=================================================================

    public MenuController(IUnitOfWork unitOfWork, ILogger<MenuController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    #endregion
    #region ===[ MenuController ]=================================================================

    // GET: /menu/getListMenu
    [HttpGet("getListMenu")]
    public async Task<IActionResult> GetListMenu(int pageNumber, int pageSize, string? searchText)
    {
        var result = await _unitOfWork.Menu.GetAllAsync(pageNumber, pageSize, searchText);

        if (result.ListPayload != null)
        {
            // Tạo từ điển để tra nhanh theo Id
            var lookup = result.ListPayload.OrderBy(e => e.Sort).ToDictionary(x => x.Id);

            // Danh sách gốc
            var tree = new List<MenuDTO>();

            // Khởi tạo Children = null trước
            foreach (var menu in result.ListPayload)
            {
                menu.Children = null;
            }

            // Xây cây
            foreach (var menu in result.ListPayload)
            {
                if (menu.ParentId != null && lookup.ContainsKey(menu.ParentId.Value))
                {
                    var parent = lookup[menu.ParentId.Value];
                    if (parent.Children == null)
                    {
                        parent.Children = new List<MenuDTO>();
                    }
                    parent.Children.Add(menu);
                }
                else
                {
                    tree.Add(menu);
                }
            }

            SortChildren(tree);


            result.ListPayload = tree.OrderBy(e => e.Sort).ToArray();
        }

        result.TotalElement = result.ListPayload?.Length ?? 0;

        return Ok(result);
    }
    [HttpGet("getListMenuParent")]
    public async Task<IActionResult> GetListMenuParent(int pageNumber, int pageSize, string? searchText)
    {
        var result = await _unitOfWork.Menu.GetAllMenuParentAsync(pageNumber, pageSize, searchText);

        if (result.ListPayload != null)
        {
            // Tạo từ điển để tra nhanh theo Id
            var lookup = result.ListPayload.OrderBy(e => e.Sort).ToDictionary(x => x.Id);

            // Danh sách gốc
            var tree = new List<MenuDTO>();

            // Khởi tạo Children = null trước
            foreach (var menu in result.ListPayload)
            {
                menu.Children = null;
            }

            // Xây cây
            foreach (var menu in result.ListPayload)
            {
                if (menu.ParentId != null && lookup.ContainsKey(menu.ParentId.Value))
                {
                    var parent = lookup[menu.ParentId.Value];
                    if (parent.Children == null)
                    {
                        parent.Children = new List<MenuDTO>();
                    }
                    parent.Children.Add(menu);
                }
                else
                {
                    tree.Add(menu);
                }
            }

            result.ListPayload = tree.OrderBy(e => e.Sort).ToArray();
        }

        return Ok(result);
    }


    [HttpGet("getMenuById")]
    public async Task<IActionResult> GetMenuById(Guid idMenu)
    {

        var templateApi = await _unitOfWork.Menu.GetByIdAsync(idMenu);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }
    [HttpGet("getMappingMenuById")]
    public async Task<IActionResult> GetMappingMenuById(Guid idMenu)
    {

        var templateApi = await _unitOfWork.Menu.GetMappingMenuByIdAsync(idMenu);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpGet("getAppIdByMenusUrl")]
    public async Task<IActionResult> GetAppIdByMenusUrl(string menusUrl)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var templateApi = await _unitOfWork.MenuApp.GetAppIdByUrl(menusUrl, idUserCurrent, nameUserCurrent);

        /*if (templateApi.Payload == null)
        {
            return Ok(new TemplateApi<MenuDTO>(null, null, "Không tìm thấy Menu !", false, 0, 0, 0, 0));
        }*/

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpGet("getMenuByAppTd")]
    public async Task<IActionResult> GetMenuByAppTd(Guid appId)
    {
        var templateApi = await _unitOfWork.Menu.GetMenuByAppIdAsync(appId);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpGet("getMenuAppById")]
    public async Task<IActionResult> GetMenuAppById(Guid idMenu)
    {
        var templateApi = await _unitOfWork.MenuApp.GetByIdAsync(idMenu);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }


    [HttpGet("getMenuNoIsParent")]
    public async Task<IActionResult> GetMenuNoIsParent(Guid idMenu)
    {
        var templateApi = await _unitOfWork.Menu.GetMenuNoIsParenAsync(idMenu);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }
    [HttpGet("getListMenuHaveApp")]
    public async Task<IActionResult> GetListMenuHaveApp(int pageNumber, int pageSize, string? searchText)
    {
        var templateApi = await _unitOfWork.Menu.GetListMenuHaveAppAsync(pageNumber, pageSize, searchText);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    // POST: /menu/insertMenu
    [HttpPost("insertMenu")]
    public async Task<IActionResult> InsertMenu([FromBody] MenuAddRequest menuModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var listNavigtion = await _unitOfWork.Navigation.GetAllAsync(0, 0);

        if (listNavigtion.ListPayload != null && listNavigtion.ListPayload.Where(x => x.Id == menuModel.IdParent).Count() > 0)
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Không thể thêm mới ứng dụng vào menu hệ thống!.", false, 0, 0, 0, 0));
        }
        else if (string.IsNullOrWhiteSpace(menuModel.MenuName))
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Tên Menu không hợp lệ.", false, 0, 0, 0, 0));
        }

        // Chuyển model -> DTO
        var menuDTO = menuModel.Adapt<MenuAddRequestDTO>();
        menuDTO.Id = Guid.NewGuid();
        menuDTO.Created = DateTimeOffset.Now;
        menuDTO.Modified = DateTimeOffset.Now;
        menuDTO.CreatedBy = nameUserCurrent;
        menuDTO.CreatedById = idUserCurrent;
        menuDTO.CreatedByFullName = nameUserCurrent;
        menuDTO.IconUrl = menuModel.Icon;
        menuDTO.Name = menuModel.MenuName.Trim();
        menuDTO.ParentId = menuModel.IdParent;

        // Kiểm tra nếu là menu cha thì không được gán AppId
        if (menuDTO.ParentId == null && menuDTO.AppId.HasValue)
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Menu cha thì không thể thêm Ứng dụng vào.", false, 0, 0, 0, 0));
        }

        menuDTO.Code = HelperUtilities.GenerateSqlTableName(menuDTO.Name.Trim().ToLower(), "MENU_");

        string codeMenu = menuDTO.Code.Trim().ToLower();

        // Nếu là menu con: xử lý URL
        if (menuDTO.ParentId != null)
        {
            if (menuDTO.TypeOption == 1 || menuDTO.TypeOption == 2)
            {
                if (!string.IsNullOrWhiteSpace(menuDTO.Url))
                {
                    var error = HelperUtilities.ValidateUrl(menuDTO.Url);

                    if (error != null)
                    {
                        return Ok(new TemplateApi<MenuModel>(null, null, error, false, 0, 0, 0, 0));
                    }

                    menuDTO.Url = HelperUtilities.NormalizeUrl(menuDTO.Url);
                }
                else
                {
                    menuDTO.Url = HelperUtilities.GenerateUrlFromName(menuDTO.Name);
                }
            }
        }

        // Lấy danh sách menu hiện có để kiểm tra trùng lặp
        var existingMenus = await _unitOfWork.Menu.GetAllAsync(0, 0);

        var listMenus = existingMenus.ListPayload?.ToList() ?? new List<MenuDTO>();

        // Kiểm tra trùng mã code
        if (listMenus.Any(x => x.Code?.Trim().ToLower() == codeMenu))
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Vui lòng nhập Tên Menu khác!", false, 0, 0, 0, 0));
        }

        // Kiểm tra trùng tên
        if (listMenus.Any(x => x.Name?.Trim().ToLower() == menuDTO.Name.Trim().ToLower()))
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Tên Menu đã tồn tại. Vui lòng nhập tên khác!", false, 0, 0, 0, 0));
        }

        // Kiểm tra trùng URL (nếu có)
        if (!string.IsNullOrWhiteSpace(menuDTO.Url) &&
            listMenus.Any(x => x.Url?.Trim().ToLower() == menuDTO.Url.Trim().ToLower()))
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "URL tùy chỉnh này đã tồn tại trong hệ thống.", false, 0, 0, 0, 0));
        }

        // Insert
        var result = await _unitOfWork.Menu.InsertMenuCustom(menuDTO, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }


    [HttpPut("updateMenu")]
    public async Task<IActionResult> UpdateMenu([FromBody] MenuAddRequest menuModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var menuDTO = menuModel.Adapt<MenuAddRequest>();
        menuDTO.Modified = DateTimeOffset.Now;
        menuDTO.ModifiedById = idUserCurrent;
        menuDTO.ModifiedByFullName = nameUserCurrent;

        if (string.IsNullOrWhiteSpace(menuDTO.Name))
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Tên Menu không hợp lệ.", false, 0, 0, 0, 0));
        }

        // Lấy thông tin menu cũ
        var menu = await _unitOfWork.Menu.GetByIdAsync(menuDTO.Id);

        if (menu.Payload == null)
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Menu không tồn tại.", false, 0, 0, 0, 0));
        }

        var existingMenus = await _unitOfWork.Menu.GetAllAsync(0, 0);

        menuDTO.Code = HelperUtilities.GenerateSqlTableName(menuDTO.Name.Trim().ToLower(), "MENU_");

        var codeMenu = menuDTO.Code.Trim().ToLower();
        var nameMenu = menuDTO.Name.Trim().ToLower();

        if (existingMenus.ListPayload != null &&
            existingMenus.ListPayload.Any(x => x.Id != menuDTO.Id &&
                                               !string.IsNullOrEmpty(x.Code) &&
                                               x.Code.Trim().ToLower() == codeMenu))
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Vui lòng nhập Tên Menu khác!", false, 0, 0, 0, 0));
        }

        if (existingMenus.ListPayload != null &&
            existingMenus.ListPayload.Any(x => x.Id != menuDTO.Id &&
                                               !string.IsNullOrEmpty(x.Name) &&
                                               x.Name.Trim().ToLower() == nameMenu))
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Vui lòng nhập Tên Menu khác!", false, 0, 0, 0, 0));
        }

        MenuDTO menuAddDataDTO = new MenuDTO();
        menuAddDataDTO.Id = menu.Payload.Id;
        menuAddDataDTO.Modified = DateTimeOffset.Now;
        menuAddDataDTO.ModifiedById = idUserCurrent;
        menuAddDataDTO.ModifiedByFullName = nameUserCurrent;
        menuAddDataDTO.IsActivated = menu.Payload.IsActivated;

        var isParent = menu.Payload.ParentId == null;

        if (isParent)
        {
            if (!string.IsNullOrEmpty(menuDTO.Url))
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "Menu cha thì không thể tùy chỉnh URL vào.", false, 0, 0, 0, 0));
            }

            if (menuDTO.AppId.HasValue)
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "Menu cha thì không thể thêm Ứng dụng vào.", false, 0, 0, 0, 0));
            }
            else if (menuDTO.AnalystId.HasValue)
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "Menu cha thì không thể thêm Báo cáo vào.", false, 0, 0, 0, 0));
            }

            menuAddDataDTO.Name = menuDTO.Name.Trim();
            menuAddDataDTO.Code = codeMenu;

        }
        else
        {
            // Nếu là menu con thì phải có URL hợp lệ
            if (menuDTO.CustomUrl && !string.IsNullOrWhiteSpace(menuDTO.Url))
            {
                if (menuDTO.TypeOption == 1 || menuDTO.TypeOption == 2)
                {
                    var error = HelperUtilities.ValidateUrl(menuDTO.Url);

                    if (error != null)
                    {
                        return Ok(new TemplateApi<MenuModel>(null, null, error, false, 0, 0, 0, 0));
                    }

                    menuDTO.Url = HelperUtilities.NormalizeUrl(menuDTO.Url);
                }
            }

            else
            {
                menuDTO.Url = HelperUtilities.GenerateUrlFromName(menuDTO.Name);
            }

            if (existingMenus.ListPayload != null &&
                existingMenus.ListPayload.Any(x => x.Id != menuDTO.Id &&
                                                   !string.IsNullOrEmpty(x.Url) &&
                                                   x.Url.Trim().ToLower() == menuDTO.Url.Trim().ToLower()))
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "URL tùy chỉnh này đã tồn tại trong hệ thống.", false, 0, 0, 0, 0));
            }

            menuAddDataDTO.Name = menuDTO.Name.Trim();
            menuAddDataDTO.Code = HelperUtilities.GenerateSqlTableName(menuDTO.Name.Trim().ToLower(), "MENU_");
            menuAddDataDTO.Url = menuDTO.Url;
            menuAddDataDTO.IconUrl = menuDTO.IconUrl;

            if (menuDTO.AppId.HasValue)
            {
                menuAddDataDTO.AppId = menuDTO.AppId.Value;
            }
            else if (menuDTO.AnalystId.HasValue)
            {
                menuAddDataDTO.AnalystId = menuDTO.AnalystId.Value;
            }
        }

        var result = await _unitOfWork.Menu.UpdateAsync(menuAddDataDTO, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }


    [HttpPut("updateMappingMenu")]
    public async Task<IActionResult> UpdateMappingMenu([FromBody] MappingMenuModel menuModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var listMenu = await _unitOfWork.Menu.GetAllAsync(0, 0);

        var mappingMenuDTO = menuModel.Adapt<MappingMenuDTO>();
        mappingMenuDTO.Created = DateTime.Now;

        MenuDTO menuDTO = new MenuDTO();
        NavigationDTO navigationDTO = new NavigationDTO();


        if (string.IsNullOrWhiteSpace(mappingMenuDTO.MenuName))
        {
            return Ok(new TemplateApi<MenuModel>(null, null, "Tên Menu không hợp lệ.", false, 0, 0, 0, 0));
        }

        // Lấy thông tin menu cũ
        var mappingMenu = await _unitOfWork.Menu.GetMappingMenuByIdAsync(mappingMenuDTO.Id);

        if (menuModel.TypeMenu == 2)
        {
            if (mappingMenu.Payload == null)
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "Menu không tồn tại.", false, 0, 0, 0, 0));
            }

            var existingMenus = await _unitOfWork.Menu.GetAllAsync(0, 0);
            var menu = await _unitOfWork.Menu.GetByIdAsync(mappingMenuDTO.IdMenu ?? Guid.Empty);

            if (menu.Payload == null)
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "Menu không tồn tại.", false, 0, 0, 0, 0));
            }

            var code = HelperUtilities.GenerateSqlTableName(mappingMenuDTO.MenuName.Trim().ToLower(), "MENU_");

            var codeMenu = code.Trim().ToLower();
            var nameMenu = mappingMenuDTO.MenuName.Trim().ToLower();

            if (existingMenus.ListPayload != null &&
                existingMenus.ListPayload.Any(x => x.Id != mappingMenuDTO.IdMenu &&
                                                   !string.IsNullOrEmpty(x.Code) &&
                                                   x.Code.Trim().ToLower() == codeMenu))
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "Vui lòng nhập Tên Menu khác!", false, 0, 0, 0, 0));
            }

            if (existingMenus.ListPayload != null &&
                existingMenus.ListPayload.Any(x => x.Id != mappingMenuDTO.IdMenu &&
                                                   !string.IsNullOrEmpty(x.Name) &&
                                                   x.Name.Trim().ToLower() == nameMenu))
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "Vui lòng nhập Tên Menu khác!", false, 0, 0, 0, 0));
            }

            menuDTO.Id = menu.Payload.Id;
            menuDTO.Modified = DateTimeOffset.Now;
            menuDTO.ModifiedById = idUserCurrent;
            menuDTO.ModifiedByFullName = nameUserCurrent;
            menuDTO.IsActivated = menu.Payload.IsActivated;

            var isParent = menu.Payload.ParentId == null;

            if (isParent)
            {
                if (!string.IsNullOrEmpty(menuDTO.Url))
                {
                    return Ok(new TemplateApi<MenuModel>(null, null, "Menu cha thì không thể tùy chỉnh URL vào.", false, 0, 0, 0, 0));
                }

                if (menuDTO.AppId.HasValue)
                {
                    return Ok(new TemplateApi<MenuModel>(null, null, "Menu cha thì không thể thêm Ứng dụng vào.", false, 0, 0, 0, 0));
                }
                else if (menuDTO.AnalystId.HasValue)
                {
                    return Ok(new TemplateApi<MenuModel>(null, null, "Menu cha thì không thể thêm Báo cáo vào.", false, 0, 0, 0, 0));
                }

                menuDTO.Name = mappingMenuDTO.MenuName.Trim();
                menuDTO.Code = codeMenu;

            }
            else
            {
                // Nếu là menu con thì phải có URL hợp lệ
                if (menuModel.CustomUrl && !string.IsNullOrWhiteSpace(menuModel.Url))
                {
                    if (menuModel.TypeOption == 1 || menuModel.TypeOption == 2)
                    {
                        var error = HelperUtilities.ValidateUrl(menuModel.Url);

                        if (error != null)
                        {
                            return Ok(new TemplateApi<MenuModel>(null, null, error, false, 0, 0, 0, 0));
                        }

                        mappingMenuDTO.Url = HelperUtilities.NormalizeUrl(mappingMenuDTO.Url);

                    }
                }
                else
                {
                    mappingMenuDTO.Url = HelperUtilities.GenerateUrlFromName(mappingMenuDTO.MenuName);
                }

                if (existingMenus.ListPayload != null &&
                    existingMenus.ListPayload.Any(x => x.Id != mappingMenuDTO.IdMenu &&
                                                       !string.IsNullOrEmpty(x.Url) &&
                                                       x.Url.Trim().ToLower() == mappingMenuDTO.Url.Trim().ToLower()))
                {
                    return Ok(new TemplateApi<MenuModel>(null, null, "URL tùy chỉnh này đã tồn tại trong hệ thống.", false, 0, 0, 0, 0));
                }

                menuDTO.Name = mappingMenuDTO.MenuName.Trim();
                menuDTO.Code = HelperUtilities.GenerateSqlTableName(mappingMenuDTO.MenuName.Trim().ToLower(), "MENU_");
                menuDTO.Url = mappingMenuDTO.Url;
                menuDTO.IconUrl = mappingMenuDTO.Icon;

                if (mappingMenuDTO.AppId.HasValue)
                {
                    menuDTO.AppId = mappingMenuDTO.AppId.Value;

                }
                else if (mappingMenuDTO.AnalystId.HasValue)
                {
                    menuDTO.AnalystId = mappingMenuDTO.AnalystId.Value;
                }
                else
                {
                    menuDTO.AppId = null;
                    menuDTO.AnalystId = null;
                }
            }
            await _unitOfWork.Menu.UpdateAsync(menuDTO, idUserCurrent, nameUserCurrent);
        }
        else
        {
            var listNavigation = await _unitOfWork.Navigation.GetByIdAsync(menuModel.IdMenu ?? Guid.Empty);

            if (listNavigation.Payload != null && listNavigation.Payload.Path != mappingMenuDTO.Url)
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "Không thể chỉnh sửa đường dẫn menu hệ thống!", false, 0, 0, 0, 0));
            }

            if (menuModel.AppId != null || menuModel.AnalystId != null)
            {
                return Ok(new TemplateApi<MenuModel>(null, null, "Không thể thêm ứng dụng và báo cáo vào menu hệ thống!", false, 0, 0, 0, 0));
            }

            navigationDTO.Id = mappingMenuDTO.IdMenu ?? Guid.Empty;
            navigationDTO.MenuName = mappingMenuDTO.MenuName.Trim();
            navigationDTO.Path = mappingMenuDTO.Url;
            navigationDTO.IdParent = mappingMenuDTO.IdParent;

            await _unitOfWork.Navigation.UpdateAsync(navigationDTO, idUserCurrent, nameUserCurrent);
        }

        var result = await _unitOfWork.Menu.UpdateMappingMenuAsync(mappingMenuDTO, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }


    [HttpPost("sortMenu")]
    public async Task<IActionResult> SortMenu(List<MenuAddRequest> models)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var menuDTOs = models.Adapt<List<MenuDTO>>();

        var result = await _unitOfWork.Menu.SortMenu(menuDTOs, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }
    [HttpPost("sortMappingMenu")]
    public async Task<IActionResult> SortMappingMenu(List<MappingMenuModel> models)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var menuDTOs = models.Adapt<List<MappingMenuDTO>>();

        var result = await _unitOfWork.Menu.SortMappingMenu(menuDTOs, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    [HttpGet("getListMenuByUser")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListMenuByUser()
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.Menu.GetListMenuByUserAsync(idUserCurrent, nameUserCurrent);

        if (result.ListPayload != null)
        {
            // Tạo từ điển để tra nhanh theo Id
            var lookup = result.ListPayload.OrderBy(e => e.Sort).ToDictionary(x => x.Id);

            // Danh sách gốc
            var tree = new List<MenuDTO>();

            // Khởi tạo Children = null trước
            foreach (var menu in result.ListPayload)
            {
                menu.Children = null;
            }

            // Xây cây
            foreach (var menu in result.ListPayload)
            {
                if (menu.ParentId != null && lookup.ContainsKey(menu.ParentId.Value))
                {
                    var parent = lookup[menu.ParentId.Value];

                    if (parent.Children == null)
                    {
                        parent.Children = new List<MenuDTO>();
                    }
                    parent.Children.Add(menu);
                }
                else
                {
                    tree.Add(menu);
                }
            }

            SortChildren(tree);

            result.ListPayload = tree.OrderBy(e => e.Sort).ToArray();
        }

        return Ok(result);
    }

    // DELETE: /menu/deleteMenu
    [HttpDelete("deleteMenu")]
    public async Task<IActionResult> DeleteMenu([FromBody] List<Guid> listId)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;


        var result = await _unitOfWork.Menu.RemoveListAsync(listId, idUserCurrent, nameUserCurrent);

        return Ok(result);
    }

    // POST: /menu/activeListMenu
    [HttpPost("activeListMenu")]
    public async Task<IActionResult> ActiveListMenu([FromBody] List<Guid> idsMenu)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var result = await _unitOfWork.Menu.ActiveListMenu(idsMenu, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }


    [HttpPost("permissions")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertPermissions(MenuPermissionsRequest menuPermissionsRequest)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        MenuPermissions appPermissions = new MenuPermissions
        {
            MenuId = menuPermissionsRequest.MenuId,
            UserIds = menuPermissionsRequest.UserIds,
            RoleIds = menuPermissionsRequest.RoleIds,
            UnitIds = menuPermissionsRequest.UnitIds,
        };

        var result = await _unitOfWork.Menu.InsertPermissions(appPermissions, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);

        return Ok(result);
    }
    [HttpGet("permissions/user/{menuId}")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListUserPermissionByAppId(Guid menuId)
    {
        var templateApi = await _unitOfWork.Menu.GetListUserPermissionByMenuId(menuId);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("permissions/role/{menuId}")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListRolePermissionByAppId(Guid menuId)
    {
        var templateApi = await _unitOfWork.Menu.GetListRolePermissionByMenuId(menuId);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }

    [HttpGet("permissions/unit/{menuId}")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListUnitPermissionByAppId(Guid menuId)
    {
        var templateApi = await _unitOfWork.Menu.GetListUnitPermissionByMenuId(menuId);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    #endregion





    void SortChildren(List<MenuDTO> menus)
    {
        menus.Sort((a, b) => (a.Sort ?? int.MaxValue).CompareTo(b.Sort ?? int.MaxValue));
        foreach (var m in menus)
        {
            if (m.Children != null && m.Children.Count > 0)
                SortChildren(m.Children);
        }
    }

}
