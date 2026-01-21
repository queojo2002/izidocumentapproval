namespace IZI.DA.Presentation.Validation.Models.User;

public class AddListRoleUserModel
{
    public List<Guid>? IdsRole { get; set; }
    public Guid IdUser { get; set; }
}