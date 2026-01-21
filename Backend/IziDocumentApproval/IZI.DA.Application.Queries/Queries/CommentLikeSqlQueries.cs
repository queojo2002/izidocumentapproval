namespace IZI.DA.Application.Queries.Queries;

public class CommentLikeSqlQueries
{
    public const string QueryGetByCommentId = @"
            SELECT *
            FROM CommentLike
            WHERE CommentId = @CommentId
            ORDER BY CreatedAt ASC";

    public const string QueryGetByUserId = @"
            SELECT *
            FROM CommentLike
            WHERE UserId = @UserId
            ORDER BY CreatedAt DESC";

    public const string QueryCheckUserLiked = @"
            SELECT COUNT(1)
            FROM CommentLike
            WHERE CommentId = @CommentId AND UserId = @UserId";

    public const string QueryInsert = @"
            INSERT INTO CommentLike
            (
                Id,
                CommentId,
                UserId,
                CreatedAt
            )
            VALUES
            (
                @Id,
                @CommentId,
                @UserId,
                @CreatedAt
            )";

    public const string QueryDelete = @"
            DELETE FROM CommentLike
            WHERE CommentId = @CommentId AND UserId = @UserId";

    public const string QueryDeleteByCommentId = @"
            DELETE FROM CommentLike
            WHERE CommentId = @CommentId";

    public const string QueryCountByCommentId = @"
            SELECT COUNT(1)
            FROM CommentLike
            WHERE CommentId = @CommentId";

    public const string QueryDeleteLike = @"
        DELETE FROM CommentLike
        WHERE CommentId = @CommentId AND UserId = @UserId
    ";

    public const string QueryCountLikes = @"SELECT COUNT(*) FROM CommentLike WHERE CommentId = @CommentId";
}

