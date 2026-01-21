namespace IZI.DA.Application.Queries.Queries;

public static class CommentSqlQueries
{
    public const string QueryGetByWorkId = @"
        SELECT 
            c.Id,
            c.ItemId,
            u.FullName AS Author,
            u.Id AS AuthorId,
            c.Content,
            (
                SELECT COUNT(*) 
                FROM CommentLike cl 
                WHERE cl.CommentId = c.Id
            ) AS Likes,
            CASE 
                WHEN EXISTS (
                    SELECT 1 
                    FROM CommentLike cl2
                    WHERE cl2.CommentId = c.Id 
                      AND cl2.UserId = @UserId
                ) 
                THEN 1 ELSE 0 
            END AS IsLiked,
            c.ParentId,
            c.CreatedAt
        FROM Comment c
        INNER JOIN [User] u ON c.UserId = u.Id
        WHERE c.ItemId = @ItemId
          AND c.IsDeleted = 0
        ORDER BY c.CreatedAt DESC;
    ";

    public const string QueryGetByCommentId = @"
        SELECT 
            c.Id,
            c.ItemId,
            u.FullName AS Author,
            u.Id AS AuthorId,
            c.Content,
            (
                SELECT COUNT(*) 
                FROM CommentLike cl 
                WHERE cl.CommentId = c.Id
            ) AS Likes,
            CASE 
                WHEN EXISTS (
                    SELECT 1 
                    FROM CommentLike cl2
                    WHERE cl2.CommentId = c.Id 
                      AND cl2.UserId = @UserId
                ) 
                THEN 1 ELSE 0 
            END AS IsLiked,
            c.ParentId,
            c.CreatedAt
        FROM Comment c
        INNER JOIN [User] u ON c.UserId = u.Id
        WHERE c.Id = @CommentId
          AND c.IsDeleted = 0;
    ";



    public const string QueryGetByParentId = @"
            SELECT * 
            FROM Comment
            WHERE ParentId = @ParentId AND IsDeleted = 0
            ORDER BY CreatedAt ASC";

    public const string QueryGetById = @"
            SELECT *
            FROM Comment
            WHERE Id = @Id AND IsDeleted = 0";

    public const string QueryInsert = @"
            INSERT INTO Comment
            (
                Id,
                ItemId,
                ParentId,
                UserId,
                Content,
                IsDeleted,
                CreatedAt,
                UpdatedAt
            )
            VALUES
            (
                @Id,
                @ItemId,
                @ParentId,
                @UserId,
                @Content,
                0,
                @CreatedAt,
                NULL
            )";

    public const string QueryUpdate = @"
            UPDATE Comment
            SET
                Content = @Content,
                UpdatedAt = @UpdatedAt
            WHERE 
                Id = @Id AND IsDeleted = 0";

    public const string QuerySoftDelete = @"
            UPDATE Comment
            SET
                IsDeleted = 1,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id";

    public const string QueryCheckExists = @"
            SELECT COUNT(1)
            FROM Comment
            WHERE Id = @Id AND IsDeleted = 0";

    public const string QueryGetAllRootOfWork = @"
            SELECT *
            FROM Comment
            WHERE ItemId = @ItemId AND ParentId IS NULL AND IsDeleted = 0
            ORDER BY CreatedAt ASC";

    public const string QueryGetReplies = @"
            SELECT *
            FROM Comment
            WHERE ParentId = @ParentId AND IsDeleted = 0
            ORDER BY CreatedAt ASC";
}

