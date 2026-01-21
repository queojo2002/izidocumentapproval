using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Dto.DTOs.Custom;

public class UserAndRole
{
    public UserDTO? User { get; set; }
    public List<Role>? Roles { get; set; }
}