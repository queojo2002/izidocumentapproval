using IZI.DA.Application.Dto.Args;
using IZI.DA.Application.Dto.DTOs;

namespace IZI.DA.Presentation.Validation.Models.User;

public class UserRequest
{
    public Guid? Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? UserName { get; set; }
    public DateTime BirthDay { get; set; }
    public string? Description { get; set; }
    public string? Phone { get; set; }
    public Guid? UserTypeId { get; set; }
    public string? Address { get; set; }
    public int? Status { get; set; }
    public Guid UnitId { get; set; }
    public bool IsActive { get; set; }
    public string? Positions { get; set; }
    public string? WorkflowMessage { get; set; }

    public List<UnitRequestArgs>? UserUnitList { get; set; }

    public List<UserTypeDTO> UserTypeList { get; set; }

}