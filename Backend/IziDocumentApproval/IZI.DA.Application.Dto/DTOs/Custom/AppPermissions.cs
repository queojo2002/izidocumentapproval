namespace IZI.DA.Application.Dto.DTOs.Custom;

public class AppPermissions
{
    public Guid Id { get; set; }
    public Guid AppId { get; set; }
    public List<Guid>? RoleIds { get; set; }
    public List<Guid>? UnitIds { get; set; }

}

