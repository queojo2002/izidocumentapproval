namespace IZI.DA.Application.Dto.DTOs;

public class CommentLikeDTO
{
    public Guid Id { get; set; }
    public Guid CommentId { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
}

