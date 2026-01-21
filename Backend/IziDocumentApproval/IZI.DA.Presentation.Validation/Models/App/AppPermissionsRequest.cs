namespace IZI.DA.Presentation.Validation.Models.App;

public class AppPermissionsRequest
{
    public Guid AppId { get; set; }
    public List<Guid>? RoleIds { get; set; }
    public List<Guid>? UnitIds { get; set; }
}