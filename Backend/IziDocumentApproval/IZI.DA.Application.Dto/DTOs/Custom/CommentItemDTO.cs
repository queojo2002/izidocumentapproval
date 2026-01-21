namespace IZI.DA.Application.Dto.DTOs.Custom;

public class CommentItemDTO
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public Guid ItemId { get; set; }
    public Guid AuthorId { get; set; }
    public string Author { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string Content { get; set; } = string.Empty;
    public int Likes { get; set; }
    public bool IsLiked { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<CommentItemDTO> Replies { get; set; } = new();
}

