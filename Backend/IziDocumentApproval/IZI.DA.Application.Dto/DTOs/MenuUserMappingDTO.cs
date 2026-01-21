namespace IZI.DA.Application.Dto.DTOs;

public class MenuUserMappingDTO
{
    public Guid Id { get; set; }
    public Guid MenuId { get; set; }
    public Guid UserId { get; set; }
    public bool? IsDeleted { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
    public bool? IsActivated { get; set; }

    // Navigation
    public MenuDTO? Menu { get; set; }
    public UserDTO? User { get; set; } // Nếu có entity User
}

