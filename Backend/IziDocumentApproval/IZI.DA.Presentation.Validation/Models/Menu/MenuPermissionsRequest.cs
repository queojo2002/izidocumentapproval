namespace IZI.DA.Presentation.Validation.Models.Menu;

public class MenuPermissionsRequest
{
    public Guid MenuId { get; set; }
    public List<Guid>? RoleIds { get; set; }
    public List<Guid>? UnitIds { get; set; }
    public List<Guid>? UserIds { get; set; }
}

