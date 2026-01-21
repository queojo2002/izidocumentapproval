using IZI.DA.Application.Dto.DTOs;

namespace IZI.DA.Application.Interface.Interface.IServices;

public interface IJwtProviderService
{
    public string GenerateToken(UserDTO user);
    public string ValidateToken(string token);
}

