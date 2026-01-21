namespace IZI.DA.Application.Dto.DTOs;

public class AppLogDTO
{
    public Guid Id { get; set; }
    public Guid AppId { get; set; }
    public Guid? ParentAppId { get; set; }
    public Guid ItemId { get; set; }
    public Guid? ParentItemId { get; set; }
    public string? ReferenceCode { get; set; }
    public string? ParentReferenceCode { get; set; }
    public Guid? UserId { get; set; }
    public string? UserName { get; set; }
    public string? Action { get; set; }
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

