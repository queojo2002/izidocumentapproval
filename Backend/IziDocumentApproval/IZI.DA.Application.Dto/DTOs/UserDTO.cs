using IZI.DA.Application.Dto.Args;

namespace IZI.DA.Application.Dto.DTOs;
public class UserDTO
{
    public UserDTO()
    {
        CreatedDate = DateTime.UtcNow;
    }

    public Guid Id { get; set; }
    public Guid UserTypeId { get; set; }
    public Guid UnitId { get; set; }
    public string? FullName { get; set; } = string.Empty;
    public DateTime BirthDay { get; set; }
    public string? UserCode { get; set; }
    public string? UserName { get; set; }
    public string? Description { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string ActiveCode { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string? Salt { get; set; }
    public string? RefreshToken { get; set; }
    public string? Positions { get; set; }
    public int? Status { get; set; }
    public bool IsLocked { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }
    public string? WorkflowMessage { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }

    public List<UnitRequestArgs> UserUnitList { get; set; }
    public List<RoleDTO>? RoleList { get; set; }
    public List<UserTypeDTO> UserTypeList { get; set; }
}

