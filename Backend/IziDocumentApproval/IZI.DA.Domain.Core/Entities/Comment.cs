namespace IZI.DA.Domain.Core.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public Guid ItemId { get; set; }
    public Guid UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public virtual ICollection<CommentLike> Likes { get; set; } = new List<CommentLike>();
}

