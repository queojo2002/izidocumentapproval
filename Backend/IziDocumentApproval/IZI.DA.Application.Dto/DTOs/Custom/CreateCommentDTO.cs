namespace IZI.DA.Application.Dto.DTOs.Custom;

public class CreateCommentDTO
{
    public Guid ItemId { get; set; }
    public Guid? ParentId { get; set; }
    public string Content { get; set; } = string.Empty;
}

