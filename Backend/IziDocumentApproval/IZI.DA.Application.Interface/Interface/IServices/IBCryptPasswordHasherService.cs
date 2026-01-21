namespace IZI.DA.Application.Interface.Interface.IServices;

public interface IBCryptPasswordHasherService
{
    public string HashPassword(string password, string salt);
    public bool Verify(string password, string hashedPassword, string salt);
}

