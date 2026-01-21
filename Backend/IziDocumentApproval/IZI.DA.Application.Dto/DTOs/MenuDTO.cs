namespace IZI.DA.Application.Dto.DTOs;

public class MenuDTO
{
    public Guid Id { get; set; }
    public Guid? AppId { get; set; }
    public Guid? AnalystId { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public Guid? ParentId { get; set; }
    public bool? IsDeleted { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
    public int? Location { get; set; }
    public Guid? GroupId { get; set; }
    public string? Url { get; set; }
    public string? IconUrl { get; set; }
    public string? Vn_Name { get; set; }
    public short? IsActivated { get; set; }
    public int? Sort { get; set; }

    // Navigation
    public MenuDTO? Parent { get; set; }
    public List<MenuDTO> Children { get; set; } = new List<MenuDTO>();
}

