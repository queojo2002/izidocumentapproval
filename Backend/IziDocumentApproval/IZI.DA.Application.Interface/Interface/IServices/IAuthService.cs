using IZI.DA.Application.Dto.DTOs.Custom;

namespace IZI.DA.Application.Interface.Interface.Services;

public interface IAuthService
{
    public Task<DataLoginUser> Authenticate(string emailAndUserName, string password);
    public Task<DataLoginUser> AuthenticateWithToken(string _token);
}

