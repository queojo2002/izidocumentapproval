namespace IZI.DA.Application.Dto.DTOs.Custom;

public class MenuPermissions
{
    public Guid Id { get; set; }
    public Guid MenuId { get; set; }
    public List<Guid>? RoleIds { get; set; }
    public List<Guid>? UnitIds { get; set; }
    public List<Guid>? UserIds { get; set; }
}

