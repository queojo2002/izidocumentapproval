namespace IZI.DA.Presentation.Validation.Models.User;

public class UserRegisterRequest
{
    public string Email { get; } = string.Empty;
    public string? Fullname { get; } = string.Empty;
    public string Password { get; } = string.Empty;
    public string? Phone { get; } = string.Empty;
    public string? Address { get; } = string.Empty;
    public string? UserName { get; set; } = string.Empty;
}