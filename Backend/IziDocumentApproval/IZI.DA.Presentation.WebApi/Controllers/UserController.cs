using IZI.DA.Application.Dto.Args;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Interface.Interface.Services;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation;
using IZI.DA.Presentation.Validation.Models.User;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OfficeOpenXml;
using System.IdentityModel.Tokens.Jwt;
using BCryptNet = BCrypt.Net.BCrypt;

namespace IZI.DA.Presentation.WebApi.Controllers;


[ApiController]
[Route("api/v1/user")]
public class UserController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ValidatorProvider _validatorProvider;
    private readonly ILogger<UserController> _logger;
    private readonly IAuthService _authService;
    private readonly IJwtProviderService _jwtProviderService;
    private readonly IBCryptPasswordHasherService _bCryptPasswordHasherService;


    #endregion

    #region ===[ Constructor ]=================================================================

    public UserController(IUnitOfWork unitOfWork, ValidatorProvider validatorProvider, ILogger<UserController> logger, IAuthService authService, IBCryptPasswordHasherService bCryptPasswordHasherService, IJwtProviderService jwtProviderService)
    {
        _unitOfWork = unitOfWork;
        _validatorProvider = validatorProvider;
        _logger = logger;
        _authService = authService;
        _bCryptPasswordHasherService = bCryptPasswordHasherService;
        _jwtProviderService = jwtProviderService;
    }

    #endregion

    #region ===[ UserController ]======================================================

    // HttpPost: /api/User/getUserAndRole
    [HttpGet("getUserAndRole")]
    public async Task<IActionResult>? GetUserAndRole(Guid idUser)
    {
        var result = await _unitOfWork.User.GetUserAndRole(idUser);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpPost: /api/User/AddListRoleUser
    [HttpPost("addListRoleUser")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> AddListRoleUser(AddListRoleUserModel addListRoleUserModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        //if (addListRoleUserModel.IdsRole is null || addListRoleUserModel.IdsRole.Count == 0)
        //{
        //    return Ok(new TemplateApi<UserDTO>(null, null, "Danh sách role không được để trống !", false, 0, 0, 0, 0));
        //}
        if (addListRoleUserModel.IdUser == Guid.Empty)
        {
            return Ok(new TemplateApi<UserDTO>(null, null, "Người dùng không được để trống !", false, 0, 0, 0, 0));
        }

        var result = await _unitOfWork.UserRole.InsertListUserRole(addListRoleUserModel.IdsRole!,
            addListRoleUserModel.IdUser, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // GET: api/User/GetListUserAvailable
    [HttpGet("getListUserAvailable")]
    public async Task<IActionResult> GetListUserAvailable(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.User.GetAllAvailable(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // HttpDelete: /api/User/RemoveUserByList
    [HttpDelete("removeUserByList")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> RemoveUserByList(List<Guid> idUser)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var result = await _unitOfWork.User.RemoveListAsync(idUser, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpPut: /api/User/LockUserAccountByList
    [HttpPut]
    [Route("lockUserAccountByList")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> LockUserAccountByList(List<Guid> idUser, bool isLock)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        foreach (var item in idUser)
        {
            var user = await _unitOfWork.User.GetByIdAsync(item);
            if (user.Payload == null || user.Payload == null)
            {
                return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản có này không tồn tại !", false, 0, 0, 0, 0));
            }

            if (user.Payload.IsLocked == true && isLock == true)
            {
                return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản có Email: " + user.Payload.Email + " đã được khóa !", false, 0, 0, 0, 0));
            }
            else if (user.Payload.IsLocked == false && isLock == false)
            {
                return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản có Email: " + user.Payload.Email + " đã được kích hoạt !", false, 0, 0, 0, 0));
            }
            else if (idUserCurrent == item)
            {
                return Ok(new TemplateApi<UserDTO>(null, null, "Không thể thao tác trên tài khoản của bạn !", false, 0, 0, 0, 0));
            }
        }



        var result = await _unitOfWork.User.HideByList(idUser, isLock, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // GET: api/User/GetListUser
    [HttpGet("getListUser")]
    public async Task<IActionResult> GetListUser(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.User.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    // GET: api/User/GetUserById
    [HttpGet("getUserById")]
    public async Task<IActionResult> GetUserById(Guid idUser)
    {
        var templateApi = await _unitOfWork.User.GetByIdAsync(idUser);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // HttpPut: /api/User/UpdateUser
    [HttpPut]
    [Route("updateUser")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateUser([FromForm] UserRequest userModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var userByEmail = await _unitOfWork.User.UserByEmail(userModel.Email);
        if (userByEmail.Payload != null && userByEmail.Payload.Id != userModel.Id)
            return Ok(new TemplateApi<UserDTO>(null, null, "Email này đã tồn tại !", false, 0, 0, 0, 0));

        var UserDTO = userModel.Adapt<UserDTO>();

        if (Request.Form.ContainsKey("UserTypeList"))
        {
            var json = Request.Form["UserTypeList"];
            UserDTO.UserTypeList = JsonConvert.DeserializeObject<List<UserTypeDTO>>(json);
        }
        if (Request.Form.ContainsKey("UserUnitList"))
        {
            var json = Request.Form["UserUnitList"];
            UserDTO.UserUnitList = JsonConvert.DeserializeObject<List<UnitRequestArgs>>(json);
        }
        UserDTO.UserTypeId = UserDTO.UserTypeList.First().Id;

        if (userModel.FullName == "null")
        {
            UserDTO.FullName = null;
        }
        else if (userModel.Description == "null")
        {
            UserDTO.Description = null;
        }
        else if (userModel.Phone == "null")
        {
            UserDTO.Phone = null;
        }
        else if (userModel.Address == "null")
        {
            UserDTO.Address = null;
        }

        var result = await _unitOfWork.User.UpdateAsync(UserDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }
    [HttpPut]
    [Route("updateUserSetting")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateUserSetting([FromForm] UserRequest userModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var userByEmail = await _unitOfWork.User.UserByEmail(userModel.Email);
        if (userByEmail.Payload != null && userByEmail.Payload.Id != userModel.Id)
            return Ok(new TemplateApi<UserDTO>(null, null, "Email này đã tồn tại !", false, 0, 0, 0, 0));

        var UserDTO = userModel.Adapt<UserDTO>();



        if (userModel.FullName == "null")
        {
            UserDTO.FullName = null;
        }
        else if (userModel.Description == "null")
        {
            UserDTO.Description = null;
        }
        else if (userModel.Phone == "null")
        {
            UserDTO.Phone = null;
        }
        else if (userModel.Address == "null")
        {
            UserDTO.Address = null;
        }

        var result = await _unitOfWork.User.UpdateAsync(UserDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpPost: /api/User/InsertUser
    [HttpPost]
    [Route("insertUser")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertUser([FromForm] UserRequest userModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var listUser = await _unitOfWork.User.GetAllAsync(0, 0);
        var userByEmail = await _unitOfWork.User.UserByEmail(userModel.Email);
        if (listUser.ListPayload.Where(x => x.UserName == userModel.UserName).Count() > 0)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tên đăng nhập này đã tồn tại !", false, 0, 0, 0, 0));
        if (userByEmail.Payload != null && userByEmail.Payload.Id != Guid.Empty)
            return Ok(new TemplateApi<UserDTO>(null, null, "Email này đã tồn tại !", false, 0, 0, 0, 0));

        if (string.IsNullOrEmpty(userModel.Password))
            return Ok(new TemplateApi<UserDTO>(null, null, "Mật khẩu không được để trống !", false, 0, 0, 0, 0));

        string salt = BCryptNet.GenerateSalt();


        var UserDTO = userModel.Adapt<UserDTO>();

        UserDTO.Id = Guid.NewGuid();
        UserDTO.Status = userModel.Status.HasValue ? userModel.Status : 0;
        UserDTO.IsLocked = false;
        UserDTO.IsDeleted = false;
        UserDTO.IsActive = userModel.IsActive;
        UserDTO.ActiveCode = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString();
        UserDTO.UserCode = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString();
        UserDTO.CreatedBy = idUserCurrent;

        var password = _bCryptPasswordHasherService.HashPassword(userModel.Password, salt);

        if (userModel.FullName == "null")
        {
            UserDTO.FullName = null;
        }
        else if (userModel.Description == "null")
        {
            UserDTO.Description = null;
        }
        else if (userModel.Phone == "null")
        {
            UserDTO.Phone = null;
        }
        else if (userModel.Address == "null")
        {
            UserDTO.Address = null;
        }

        if (Request.Form.ContainsKey("UserTypeList"))
        {
            var json = Request.Form["UserTypeList"];
            UserDTO.UserTypeList = JsonConvert.DeserializeObject<List<UserTypeDTO>>(json);
        }
        if (Request.Form.ContainsKey("UserUnitList"))
        {
            var json = Request.Form["UserUnitList"];
            UserDTO.UserUnitList = JsonConvert.DeserializeObject<List<UnitRequestArgs>>(json);
        }
        UserDTO.UserTypeId = UserDTO.UserTypeList.First().Id;


        var result = await _unitOfWork.User.InsertUser(UserDTO, idUserCurrent, nameUserCurrent, password, salt);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    #endregion

    #region ===[ METHOD USER ]=================================================================

    // GET: api/User/generatePassWord
    [HttpGet("generatePassWord")]
    public IActionResult GeneratePassWord(string password)
    {
        string salt = BCryptNet.GenerateSalt();

        var hashed = _bCryptPasswordHasherService.HashPassword(password, salt);

        string[] items = { password, salt, hashed };

        return Ok(items);
    }

    // HttpPost: /api/User/Register
    /*[HttpPost("register")]
    public async Task<IActionResult> Register(UserRegisterRequest userRegisterRequest)
    {
        var validationResult = _validatorProvider.Validate(userRegisterRequest);

        if (!validationResult.IsValid)
        {
            var errorMessages = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Ok(new TemplateApi<UserDTO>(null, null, errorMessages, false, 0, 0, 0, 0));
        }

        var userByEmail = await _unitOfWork.User.UserByEmail(userRegisterRequest.Email);

        var unit = await _unitOfWork.Unit.GetUnitByUnitCode(AppSettings.Unit);
        var userType = await _unitOfWork.UserType.GetTypeUser(AppSettings.UserTypeDefault);

        if (userByEmail is null)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này không tồn tại !", false, 0, 0, 0, 0));

        if (userByEmail.IsActive == false)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này chưa được kích hoạt !", false, 0, 0, 0, 0));

        var activeCode = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();

        string salt = BCryptNet.GenerateSalt();
        var passwordUser =
            BCryptNet.HashPassword(userRegisterRequest.Password + AppSettings.SecretKey + salt);

        var user = new UserDTO()
        {
            Id = Guid.NewGuid(),
            Fullname = userRegisterRequest?.Fullname,
            Email = userRegisterRequest is not null ? userRegisterRequest.Email : "",
            CreatedDate = DateTime.Now,
            IsDeleted = false,
            IsLocked = false,
            IsActive = false,
            ActiveCode = activeCode,
            UserCode = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString(),
            UserTypeId = userType.Id,
            UnitId = unit.Id,
            Address = userRegisterRequest?.Address,
            Phone = userRegisterRequest?.Phone,
        };
        await _unitOfWork.User.InsertUser(user, user.Id, user.Fullname ?? "", passwordUser, salt);

        // prepare content for mail
        var fromMail = AppSettings.FromMail;
        var passwordEmail = AppSettings.PasswordMail;
        const string subject = "Vui lòng xác thực tài khoản !";
        var body =
            $"<div style='max-width: 700px; margin: auto; border: 10px solid #ddd; padding: 50px 20px; font-size: 110%;'>" +
            $"<h2 style='text-align: center; text-transform: uppercase;color: teal;'> Chào mừng bạn đến với ứng dụng quản lí bán hàng </h2>" +
            $"<p>Chúc mừng bạn đã đăng kí thành công tài khoản. Hãy lấy mã và kích hoạt tài khoản của bạn !</p>" +
            $"<a style='background: crimson; text-decoration: none; color: white; padding: 10px 20px; margin-left: 300px; display: inline-block;text-align:center'>{activeCode}</a>";

        SendMail.SendMailAuto(fromMail, userRegisterRequest is not null ? userRegisterRequest.Password : "",
            passwordEmail,
            body,
            subject);

        return Ok(new TemplateApi<UserDTO>(null, null, "Kiểm tra mail của bạn và kích hoạt tài khoản !", true, 0, 0, 0,
            0));
    }*/

    // HttpPost: /api/User/Login
    [HttpPost("Login")]
    public async Task<IActionResult> Login(UserLoginRequest userLoginRequest)
    {
        try
        {
            DataLoginUser dataLogin = await _authService.Authenticate(userLoginRequest.Email, userLoginRequest.Password);

            Response.Cookies.Append("jwt", dataLogin.Data!, new CookieOptions
            {
                HttpOnly = true
            });

            return Ok(new TemplateApi<DataLoginUser>(dataLogin, null, "Đăng nhập thành công !", true, 0, 0, 0, 0));

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            return Ok(new TemplateApi<UserDTO>(null, null, ex.Message, false, 0, 0, 0, 0));
        }
    }

    [HttpPost("loginWithToken")]
    public async Task<IActionResult> LoginWithToken(LoginWithTokenModel model)
    {
        try
        {
            DataLoginUser dataLogin = await _authService.AuthenticateWithToken(model.Token);

            Response.Cookies.Append("jwt", dataLogin.Data!, new CookieOptions
            {
                HttpOnly = true
            });

            return Ok(new TemplateApi<DataLoginUser>(dataLogin, null, "Đăng nhập thành công !", true, 0, 0, 0, 0));

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            return Ok(new TemplateApi<UserDTO>(null, null, ex.Message, false, 0, 0, 0, 0));
        }
    }

    // GET: api/User/GetUser
    [HttpGet("getUser")]
    public async Task<IActionResult> GetUser()
    {
        var jwt = Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

        if (jwt is null)
            return Ok(new TemplateApi<UserDTO>(null, null, "Không tìm thấy token !", false, 0, 0, 0, 0));

        var handler = new JwtSecurityTokenHandler();
        var tokenS = handler.ReadToken(jwt) as JwtSecurityToken;
        var profile = tokenS!.Claims.First(claim => claim.Type == "email").Value;
        var expire = tokenS.Claims.First(claim => claim.Type == "exp").Value;

        var doubleVal = Convert.ToDouble(expire);
        var dateAfterConvert = HelperUtilities.UnixTimeStampToDateTime(doubleVal);

        if (dateAfterConvert < DateTime.Now)
            return Ok(new TemplateApi<UserDTO>(null, null, "Token đã hết hạn !", false, 0, 0, 0, 0));

        var userByEmail = await _unitOfWork.User.UserByEmail(profile);

        if (userByEmail.Payload == null)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này không tồn tại !", false, 0, 0, 0, 0));

        if (userByEmail.Payload != null && userByEmail.Payload.IsLocked)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản đã bị khóa !", false, 0, 0, 0, 0));

        var listRoleOfUser = (await _unitOfWork.Role.GetRoleByIdUser(userByEmail.Payload.Id)).ToList();

        var data = new DataGetUser()
        {
            Data = userByEmail.Payload.Adapt<UserDTO>(),
            RoleList = listRoleOfUser,
            IsAdmin = listRoleOfUser.Any(e => e.IsAdmin)
        };

        return Ok(new TemplateApi<DataGetUser>(data, null, "Xác thực thành công !", true, 0, 0, 0, 0));
    }

    // HttpPut: /api/User/ActiveUserByCode
    [HttpPut("activeUserByCode")]
    public async Task<IActionResult> ActiveUserByCode(string email, string code)
    {
        var userByEmail = await _unitOfWork.User.UserByEmail(email);

        if (userByEmail.Payload != null && userByEmail.Payload.Id == Guid.Empty)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này không tồn tại !", false, 0, 0, 0, 0));

        if (userByEmail.Payload != null && userByEmail.Payload.Id != Guid.Empty && userByEmail.Payload.IsActive)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này đã được kích hoạt !", false, 0, 0, 0, 0));

        if (userByEmail.Payload != null && userByEmail.Payload.ActiveCode != code)
            return Ok(new TemplateApi<UserDTO>(null, null, "Vui lòng nhập đúng mã code !", false, 0, 0, 0, 0));

        var result = await _unitOfWork.User.ActiveUserByCode(email, code);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    /*// HttpPut: /api/User/SendAgainCode
    [HttpPut("sendAgainCode")]
    public async Task<IActionResult> SendAgainCode(string email)
    {
        var userByEmail = await _unitOfWork.User.UserByEmail(email);

        if (userByEmail.Payload != null)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này không tồn tại !", false, 0, 0, 0, 0));

        if (userByEmail.Payload != null && userByEmail.Payload.IsActive)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này đã được kích hoạt !", false, 0, 0, 0, 0));

        var codeActive = userByEmail.Payload.ActiveCode;
        var fromMail = AppSettings.FromMail;
        var password = AppSettings.PasswordMail;
        const string subject = "Vui lòng xác thực tài khoản !";
        var body =
            $"<div style='max-width: 700px; margin: auto; border: 10px solid #ddd; padding: 50px 20px; font-size: 110%;'>" +
            $"<h2 style='text-align: center; text-transform: uppercase;color: teal;'> Chào mừng bạn đến với kỉ yếu tỉnh ủy </h2>" +
            $"<p>Chúc mừng bạn đã đăng kí thành công tài khoản. Hãy lấy mã và kích hoạt tài khoản của bạn !</p>" +
            $"<a style='background: crimson; text-decoration: none; color: white; padding: 10px 20px; margin-left: 300px; display: inline-block;text-align:center'>{codeActive}</a>";

        //send mail confirm
        SendMail.SendMailAuto(fromMail, email, password, body, subject);

        return Ok(new TemplateApi<UserDTO>(null, null, "Vui lòng kiểm tra mail của bạn !", true, 0, 0, 0, 0));
    }*/

    // HttpPut: /api/User/SendCodeWithAccountActivated
    /* [HttpPut("sendCodeWithAccountActivated")]
     public async Task<IActionResult> SendCodeWithAccountActivated(string email)
     {
         var userByEmail = await _unitOfWork.User.UserByEmail(email);

         if (userByEmail?.Id is not null)
             return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này không tồn tại !", false, 0, 0, 0, 0));

         if (userByEmail?.Id is not null && userByEmail.IsActive)
         {
             var codeActive = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();
             var result = await _unitOfWork.User.UpdateActiveCode(codeActive, userByEmail.Email);

             if (!result.Success)
             {
                 return Ok(new TemplateApi<UserDTO>(null, null, "Không thể tạo mã code !", false, 0, 0, 0, 0));
             }

             var fromMail = AppSettings.FromMail;
             var password = AppSettings.PasswordMail;
             const string subject = "Vui lòng xác thực tài khoản !";
             var body =
                 $"<div style='max-width: 700px; margin: auto; border: 10px solid #ddd; padding: 50px 20px; font-size: 110%;'>" +
                 $"<h2 style='text-align: center; text-transform: uppercase;color: teal;'> Chào mừng bạn đến với kỉ yếu tỉnh ủy </h2>" +
                 $"<p>Chúc mừng bạn đã lấy thành công mã kich hoạt tài khoản. Hãy lấy mã và kích hoạt tài khoản của bạn !</p>" +
                 $"<a style='background: crimson; text-decoration: none; color: white; padding: 10px 20px; margin-left: 300px; display: inline-block;text-align:center'>{codeActive}</a>";

             //send mail confirm
             SendMail.SendMailAuto(fromMail, email, password, body, subject);

             return Ok(new TemplateApi<UserDTO>(null, null, "Vui lòng kiểm tra mail của bạn !", true, 0, 0, 0, 0));
         }

         return Ok(new TemplateApi<UserDTO>(null, null,
             "Tài khoản của bạn chưa được kích hoạt hoặc gmail không chính xác !", false, 0, 0, 0, 0));
     }*/

    // HttpPost: /api/User/VerifyCode
    /*[HttpPost("verifyCode")]
    public async Task<IActionResult> VerifyCode(string code, string email)
    {
        var userByEmail = await _unitOfWork.User.UserByEmail(email);
        if (userByEmail?.Id is not null)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này không tồn tại !", false, 0, 0, 0, 0));

        if (userByEmail != null && userByEmail.IsActive && userByEmail.ActiveCode == code)
            return Ok(new TemplateApi<UserDTO>(null, null, "Xác thực thành công !", true, 0, 0, 0, 0));

        return Ok(new TemplateApi<UserDTO>(null, null, "Vui lòng nhập chính xác thông tin !", false, 0, 0, 0, 0));
    }*/

    [HttpPut("forgotPassWord")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ForgotPassWord(string email, string newPassword)
    {
        var userByEmail = await _unitOfWork.User.UserByEmail(email);

        if (userByEmail.Payload is null)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này không tồn tại !", false, 0, 0, 0, 0));
        if (userByEmail.Payload.IsActive == false)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này chưa được kích hoạt !", false, 0, 0, 0, 0));

        string salt = BCryptNet.GenerateSalt();

        var passwordUser = _bCryptPasswordHasherService.HashPassword(newPassword, salt);

        var result = await _unitOfWork.User.UpdatePassword(email, passwordUser, salt);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPost("renewPasswordUserByList")]
    public async Task<IActionResult> RenewPasswordUserByList(RenewPasswordRequest args)
    {
        if (args.UserIds == null || !args.UserIds.Any())
            return Ok(new TemplateApi<UserDTO>(null, null, "Danh sách tài khoản này không tồn tại !", false, 0, 0, 0, 0));
        else if (args.NewPassword == null || string.IsNullOrEmpty(args.NewPassword))
            return Ok(new TemplateApi<UserDTO>(null, null, "Mật khẩu mới không được để trống !", false, 0, 0, 0, 0));


        string salt = BCryptNet.GenerateSalt();

        var passwordUser = _bCryptPasswordHasherService.HashPassword(args.NewPassword, salt);

        foreach (var idUserItem in args.UserIds)
        {
            var userByEmail = await _unitOfWork.User.UserByIdInternal(idUserItem);

            if (userByEmail.Payload == null)
            {
                continue;
            }
            else if (userByEmail.Payload.IsActive == false)
            {
                continue;
            }

            var result = await _unitOfWork.User.UpdatePassword(userByEmail.Payload.Email, passwordUser, salt);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        return Ok(true);
    }

    // HttpPut: /api/User/ChangePassWord
    [HttpPut("changePassWord")]
    public async Task<IActionResult> ChangePassWord(string email, string oldPassword, string newPassword)
    {
        var userByEmail = await _unitOfWork.User.UserByEmail(email);

        if (userByEmail.Payload == null)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này không tồn tại !", false, 0, 0, 0, 0));

        if (userByEmail.Payload.IsActive == false)
            return Ok(new TemplateApi<UserDTO>(null, null, "Tài khoản này chưa được kích hoạt !", false, 0, 0, 0, 0));

        /*if (!BCryptNet.Verify(oldPassword + AppSettings.SecretKey + userByEmail.Payload.Salt, userByEmail.Payload.Password))
        {
            return Ok(new TemplateApi<UserDTO>(null, null, "Mật khẩu cũ không chính xác !" + oldPassword, false, 0, 0, 0, 0));
        }*/

        if (!_bCryptPasswordHasherService.Verify(oldPassword, userByEmail.Payload.Password, userByEmail.Payload.Salt ?? ""))
        {
            _logger.LogInformation("Salt từ DB: {salt}", userByEmail.Payload.Salt);
            _logger.LogInformation("Password từ DB: {pwd}", userByEmail.Payload.Password);
            _logger.LogInformation("OldPassword người dùng nhập: {pwd}", oldPassword);
            return Ok(new TemplateApi<UserDTO>(null, null, "Mật khẩu cũ không chính xác !", false, 0, 0, 0, 0));
        }

        string salt = BCryptNet.GenerateSalt();

        var passwordUser = _bCryptPasswordHasherService.HashPassword(newPassword, salt);

        var result = await _unitOfWork.User.UpdatePassword(email, passwordUser, salt);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    #endregion


    #region ===[ METHOD GET INFOMATION USER ]=================================================================

    // GET: /api/User/getListUserByIdUnit
    [HttpGet("getListUserByIdUnit")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListUserByIdUnit(Guid idUnit, int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.User.GetListUserByIdUnit(idUnit, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // GET: /api/User/getListUserParentAndChildren
    [HttpGet("getListUserParentAndChildren")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListUserParentAndChildren(int pageNumber, int pageSize)
    {
        var unitId = (Guid)Request.HttpContext.Items["UnitId"]!;

        var templateApi = await _unitOfWork.User.GetListUserByIdUnitParentAndChildren(unitId, pageNumber, pageSize);

        _logger.LogInformation("Thành công : {message}", templateApi.Message);

        return Ok(templateApi);
    }



    #endregion

    #region ===[ UserController - EXCEL, WORD, PDF ]=================================================================


    // GET: /api/User/getExampleExcelImport
    /*[HttpGet("getExampleExcelImport")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetExampleExcelImport()
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var idUnitCurrent = (Guid)Request.HttpContext.Items["UnitId"]!;

        var listUnit = await _unitOfWork.Unit.GetListChildrenUnitByIdUnitOfUser(idUnitCurrent, 0, 0);

        var listUserType = await _unitOfWork.UserType.GetAllAsync(0, 0);

        try
        {

            using (var stream = new MemoryStream())
            {
                using (var package = new ExcelPackage(stream))
                {

                    ExcelWorksheet workSheet1, workSheet2, workSheet3;
                    // Thêm ba worksheet mới
                    workSheet1 = package.Workbook.Worksheets.Add("Danh sách tài khoản");
                    workSheet2 = package.Workbook.Worksheets.Add("Đơn vị");
                    workSheet3 = package.Workbook.Worksheets.Add("Loại người dùng");

                    #region ===[ WORKSHEET 1 ]=============================================================

                    workSheet1.Cells["A1:H1"].Clear();
                    workSheet1.Cells["A1:H1"].Style.Font.Name = "Times New Roman";
                    workSheet1.Cells["A1:H1"].Style.Font.Size = 13;
                    workSheet1.Cells["A1:H1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet1.Cells["A1:H1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    workSheet1.Cells["A1:H1"].Style.WrapText = true;

                    workSheet1.Cells["A1"].Value = "Họ và tên";
                    workSheet1.Cells["B1"].Value = "Email";
                    workSheet1.Cells["C1"].Value = "Mật khẩu";
                    workSheet1.Cells["D1"].Value = "Số điện thoại";
                    workSheet1.Cells["E1"].Value = "Địa chỉ";
                    workSheet1.Cells["F1"].Value = "Ghi chú";
                    workSheet1.Cells["G1"].Value = "ID đơn vị";
                    workSheet1.Cells["H1"].Value = "ID loại người dùng";

                    for (int col = 1; col <= 8; col++)
                    {
                        workSheet1.Column(col).Width = 25;
                        workSheet1.Column(col).Style.WrapText = true;

                        workSheet1.Cells[1, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        workSheet1.Cells[1, col].Style.Font.Bold = true;
                    }

                    workSheet1.Cells[1, 1, 1, 8].AutoFilter = true;
                    workSheet1.Cells[1, 1, 1, 8].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    workSheet1.Cells[1, 1, 1, 8].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#A6A6A6"));

                    #endregion


                    #region ===[ WORKSHEET 2 ]=============================================================

                    workSheet2.Cells["A1:C1000"].Clear();
                    workSheet2.Cells["A1:C1000"].Style.Font.Name = "Times New Roman";
                    workSheet2.Cells["A1:C1000"].Style.Font.Size = 13;
                    workSheet2.Cells["A1:C1000"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet2.Cells["A1:C1000"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    workSheet2.Cells["A1:C1000"].Style.WrapText = true;

                    workSheet2.Cells["A1"].Value = "ID";
                    workSheet2.Cells["B1"].Value = "Tên đơn vị";
                    workSheet2.Cells["C1"].Value = "ID đơn vị cha";

                    workSheet2.Cells["A1"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    workSheet2.Cells["B1"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    workSheet2.Cells["C1"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    workSheet2.Cells["A1"].Style.Font.Bold = true;
                    workSheet2.Cells["B1"].Style.Font.Bold = true;
                    workSheet2.Cells["C1"].Style.Font.Bold = true;

                    workSheet2.Cells[1, 1, 1, 3].AutoFilter = true;

                    workSheet2.Cells[1, 1, 1, 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    workSheet2.Cells[1, 1, 1, 3].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#A6A6A6"));

                    for (int col = 1; col <= 3; col++)
                    {
                        workSheet2.Column(col).Width = 50;
                        workSheet2.Column(col).Style.WrapText = true;
                    }

                    for (int i = 0; i < listUnit?.ListPayload?.Length; i++)
                    {
                        workSheet2.Cells[i + 2, 1].Value = listUnit.ListPayload[i].Id;
                        workSheet2.Cells[i + 2, 2].Value = listUnit.ListPayload[i].UnitName;
                        workSheet2.Cells[i + 2, 3].Value = listUnit.ListPayload[i].ParentId;

                        workSheet2.Cells[i + 2, 1].Style.Font.Bold = false;
                        workSheet2.Cells[i + 2, 2].Style.Font.Bold = false;
                        workSheet2.Cells[i + 2, 3].Style.Font.Bold = false;

                        workSheet2.Cells[i + 2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        workSheet2.Cells[i + 2, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        workSheet2.Cells[i + 2, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        workSheet2.Cells[i + 2, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        workSheet2.Cells[i + 2, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        workSheet2.Cells[i + 2, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    }

                    #endregion


                    #region ===[ WORKSHEET 3 ]=============================================================

                    workSheet3.Cells["A1:C1000"].Clear();
                    workSheet3.Cells["A1:C1000"].Style.Font.Name = "Times New Roman";
                    workSheet3.Cells["A1:C1000"].Style.Font.Size = 13;
                    workSheet3.Cells["A1:C1000"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet3.Cells["A1:C1000"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    workSheet3.Cells["A1:C1000"].Style.WrapText = true;

                    workSheet3.Cells["A1"].Value = "ID";
                    workSheet3.Cells["B1"].Value = "Tên loại người dùng";

                    workSheet3.Cells["A1"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    workSheet3.Cells["B1"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    workSheet3.Cells["A1"].Style.Font.Bold = true;
                    workSheet3.Cells["B1"].Style.Font.Bold = true;

                    workSheet3.Cells[1, 1, 1, 2].AutoFilter = true;

                    workSheet3.Cells[1, 1, 1, 2].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    workSheet3.Cells[1, 1, 1, 2].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#A6A6A6"));

                    for (int col = 1; col <= 2; col++)
                    {
                        workSheet3.Column(col).Width = 50;
                        workSheet3.Column(col).Style.WrapText = true;
                    }

                    for (int i = 0; i < listUserType?.ListPayload?.Length; i++)
                    {
                        workSheet3.Cells[i + 2, 1].Value = listUserType.ListPayload[i].Id;
                        workSheet3.Cells[i + 2, 2].Value = listUserType.ListPayload[i].TypeName;

                        workSheet3.Cells[i + 2, 1].Style.Font.Bold = false;
                        workSheet3.Cells[i + 2, 2].Style.Font.Bold = false;

                        workSheet3.Cells[i + 2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        workSheet3.Cells[i + 2, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        workSheet3.Cells[i + 2, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        workSheet3.Cells[i + 2, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    }

                    #endregion

                    workSheet1.Cells.Style.Font.Name = "Times New Roman";
                    workSheet2.Cells.Style.Font.Name = "Times New Roman";
                    workSheet3.Cells.Style.Font.Name = "Times New Roman";
                    package.SaveAs(stream);
                }

                stream.Position = 0;
                byte[] excelBytes = stream.ToArray();
                return File(excelBytes, MediaTypeNames.Application.Octet, "Example.xlsx");
                // Set font to Times New Roman for the entire file
            }


        }
        catch (Exception ex)
        {
            _logger.LogError($"Đã xảy ra lỗi: {ex}");
            return StatusCode(500, ex.Message);
        }

    }*/


    // HttpPost: /api/User/importUserWithExcel
    [HttpPost("importUserWithExcel")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ImportUserWithExcel(IFormFile file)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        if (file is null || file.Length <= 0)
            return Ok(new TemplateApi<UserDTO>(null, null, "File không tồn tại !", false, 0, 0, 0, 0));

        if (file.ContentType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            return Ok(new TemplateApi<UserDTO>(null, null, "File không đúng định dạng !", false, 0, 0, 0, 0));

        var getUnit = await _unitOfWork.Unit.GetAllAsync(0, 0);
        var getUserType = await _unitOfWork.UserType.GetAllAsync(0, 0);

        try
        {
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);

                using (var package = new ExcelPackage(stream))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    var rowCount = worksheet.Dimension.Rows;

                    if (rowCount <= 2)
                        return Ok(new TemplateApi<UserDTO>(null, null, "File không có dữ liệu !", false, 0, 0, 0, 0));


                    var listUser = new List<UserDTO>();

                    for (int row = 2; row <= rowCount; row++)
                    {

                        if (string.IsNullOrEmpty(worksheet.Cells[row, 1].Value?.ToString()))
                        {
                            return Ok(new TemplateApi<UserDTO>(null, null, "Dòng số: " + row + " - Họ và tên không được để trống !", false, 0, 0, 0, 0));
                        }
                        else if (string.IsNullOrEmpty(worksheet.Cells[row, 2].Value?.ToString()))
                        {
                            return Ok(new TemplateApi<UserDTO>(null, null, "Dòng số: " + row + " - Email không được để trống !", false, 0, 0, 0, 0));
                        }
                        else if (string.IsNullOrEmpty(worksheet.Cells[row, 3].Value?.ToString()))
                        {
                            return Ok(new TemplateApi<UserDTO>(null, null, "Dòng số: " + row + " - Mật khẩu không được để trống !", false, 0, 0, 0, 0));
                        }
                        else if (string.IsNullOrEmpty(worksheet.Cells[row, 7].Value?.ToString()))
                        {
                            return Ok(new TemplateApi<UserDTO>(null, null, "Dòng số: " + row + " - ID đơn vị không được để trống !", false, 0, 0, 0, 0));
                        }
                        else if (string.IsNullOrEmpty(worksheet.Cells[row, 8].Value?.ToString()))
                        {
                            return Ok(new TemplateApi<UserDTO>(null, null, "Dòng số: " + row + " - ID loại người dùng không được để trống !", false, 0, 0, 0, 0));
                        }
                        else if (getUnit.ListPayload!.All(e => e.Id != Guid.Parse(worksheet.Cells[row, 7].Value?.ToString())))
                        {
                            return Ok(new TemplateApi<UserDTO>(null, null, "Dòng số: " + row + " - ID đơn vị không tồn tại !", false, 0, 0, 0, 0));
                        }
                        else if (getUserType.ListPayload!.All(e => e.Id != Guid.Parse(worksheet.Cells[row, 8].Value?.ToString())))
                        {
                            return Ok(new TemplateApi<UserDTO>(null, null, "Dòng số: " + row + " - ID loại người dùng không tồn tại !", false, 0, 0, 0, 0));
                        }

                        if (!string.IsNullOrEmpty(worksheet.Cells[row, 2].Value?.ToString()))
                        {
                            var email = worksheet.Cells[row, 2].Value?.ToString();
                            if (!HelperUtilities.ValidateEmail(email))
                            {
                                return Ok(new TemplateApi<UserDTO>(null, null, "Dòng số: " + row + " - Email không đúng định dạng !", false, 0, 0, 0, 0));
                            }
                        }
                    }

                    for (int row = 2; row <= rowCount; row++)
                    {
                        var user = new UserDTO()
                        {
                            Id = Guid.NewGuid(),
                            FullName = worksheet.Cells[row, 1].Value?.ToString(),
                            Email = worksheet.Cells[row, 2].Value?.ToString(),
                            Phone = worksheet.Cells[row, 4].Value?.ToString(),
                            Address = worksheet.Cells[row, 5].Value?.ToString(),
                            Description = worksheet.Cells[row, 6].Value?.ToString(),
                            UnitId = Guid.Parse(worksheet.Cells[row, 7].Value?.ToString()),
                            UserTypeId = Guid.Parse(worksheet.Cells[row, 8].Value?.ToString()),
                            CreatedDate = DateTime.Now,
                            IsDeleted = false,
                            IsLocked = false,
                            IsActive = true,
                            ActiveCode = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString(),
                            UserCode = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString(),
                            CreatedBy = idUserCurrent
                        };

                        string salt = BCryptNet.GenerateSalt();

                        var password = _bCryptPasswordHasherService.HashPassword(worksheet.Cells[row, 3].Value?.ToString(), salt);

                        var result = await _unitOfWork.User.InsertUser(user, idUserCurrent, nameUserCurrent, password, salt);

                        if (!result.Success)
                        {
                            return Ok(new TemplateApi<UserDTO>(null, null, "Dòng số: " + row + " - " + result.Message, false, 0, 0, 0, 0));
                        }
                    }
                }
            }
            return Ok(new TemplateApi<UserDTO>(null, null, "Import thành công !", true, 0, 0, 0, 0));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Đã xảy ra lỗi: {ex}");
            return StatusCode(500, ex.Message);
        }
    }

    #endregion
}

