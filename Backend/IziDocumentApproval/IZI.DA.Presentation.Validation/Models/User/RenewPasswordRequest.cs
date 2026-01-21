namespace IZI.DA.Presentation.Validation.Models.User
{
    public class RenewPasswordRequest
    {
        public List<Guid>? UserIds { get; set; }
        public string? NewPassword { get; set; }
    }
}
