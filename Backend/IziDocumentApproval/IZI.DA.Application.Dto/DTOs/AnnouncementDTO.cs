namespace IZI.DA.Application.Dto.DTOs;

public class AnnouncementDTO
{
    public Guid Id { get; set; }
    public string? Title { get; set; } = null!;
    public string? Content { get; set; }
    public int Sort { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
}

