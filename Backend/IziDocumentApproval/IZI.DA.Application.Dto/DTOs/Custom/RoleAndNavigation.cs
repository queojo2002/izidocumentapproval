using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Dto.DTOs.Custom;
public class RoleAndNavigation
{
    public Role? Role { get; set; }
    public List<Navigation>? Navigation { get; set; }
}