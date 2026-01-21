using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Interface.Interface.Services;

namespace IZI.DA.Application.Implement.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IBCryptPasswordHasherService _bCryptPasswordHasherService;
    private readonly IJwtProviderService _jwtProviderService;

    public AuthService(IUserRepository userRepository, IRoleRepository roleRepository, IBCryptPasswordHasherService bCryptPasswordHasherService, IJwtProviderService jwtProviderService)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _bCryptPasswordHasherService = bCryptPasswordHasherService;
        _jwtProviderService = jwtProviderService;
    }


    public async Task<DataLoginUser> Authenticate(string emailOrUserName, string password)
    {
        var userByEmail = await _userRepository.UserByEmail(emailOrUserName);
        var userByUserName = await _userRepository.UserByUserName(emailOrUserName);

        var target = userByEmail.Payload ?? userByUserName.Payload;

        if (target == null)
            throw new UnauthorizedAccessException("Email, Tên đăng nhập hoặc mật khẩu không đúng.");
        if (!_bCryptPasswordHasherService.Verify(password, target.Password, target.Salt ?? string.Empty))
            throw new UnauthorizedAccessException("Email, Tên đăng nhập hoặc mật khẩu không đúng.");
        if (target.IsLocked)
            throw new UnauthorizedAccessException("Tài khoản này đã bị khóa!");

        if (!target.IsActive)
            throw new UnauthorizedAccessException("Tài khoản này chưa được kích hoạt!");

        var roleList = await _roleRepository.GetRoleByIdUser(target.Id);
        var token = _jwtProviderService.GenerateToken(target);


        return new DataLoginUser()
        {
            Id = target.Id,
            Data = token,
            RoleList = roleList.ToList(),
            IsAdmin = roleList.Any(r => r.IsAdmin)
        };
    }

    public async Task<DataLoginUser> AuthenticateWithToken(string _token)
    {
        var userEmail = _jwtProviderService.ValidateToken(_token ?? "");

        if (userEmail == null)
        {
            throw new UnauthorizedAccessException("Email, Tên đăng nhập hoặc mật khẩu không đúng.");
        }

        var userByEmail = await _userRepository.UserByEmail(userEmail);

        if (userByEmail == null)
        {
            throw new UnauthorizedAccessException("Người dùng này chưa tồn tại trong hệ thống.");
        }

        var target = userByEmail.Payload;

        if (target == null)
            throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng.");

        if (target.IsLocked)
            throw new UnauthorizedAccessException("Tài khoản này đã bị khóa!");

        if (!target.IsActive)
            throw new UnauthorizedAccessException("Tài khoản này chưa được kích hoạt!");

        var roleList = await _roleRepository.GetRoleByIdUser(target.Id);

        var token = _jwtProviderService.GenerateToken(target);

        return new DataLoginUser()
        {
            Id = target.Id,
            Data = token,
            RoleList = roleList.ToList(),
            IsAdmin = roleList.Any(r => r.IsAdmin)
        };
    }

}

