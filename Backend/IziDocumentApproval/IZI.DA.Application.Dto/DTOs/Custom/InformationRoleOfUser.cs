namespace IZI.DA.Application.Dto.DTOs.Custom;

public class InformationRoleOfUser
{
    public Guid IdRole { get; set; }
    public string NameRole { get; set; } = string.Empty;
    public Guid IdUser { get; set; }
    public int NumberRole { get; set; }
    public bool IsAdmin { get; set; }
}

