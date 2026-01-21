using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Domain.Kernel.Utils;

namespace IZI.DA.Application.Utilities.Utils;

public class BCryptPasswordHasherService : IBCryptPasswordHasherService
{
    public string HashPassword(string password, string salt)
    {
        return BCrypt.Net.BCrypt.HashPassword(password + "/" + AppSettings.SecretKey + "/" + salt);
    }

    public bool Verify(string password, string hashedPassword, string salt)
    {
        return BCrypt.Net.BCrypt.Verify(password + "/" + AppSettings.SecretKey + "/" + salt, hashedPassword);
    }
}

