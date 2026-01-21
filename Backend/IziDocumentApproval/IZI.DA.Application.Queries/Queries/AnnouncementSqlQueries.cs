namespace IZI.DA.Application.Queries.Queries;

public static class AnnouncementSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[Announcement] ORDER BY [Sort] ASC, Created DESC";

    public const string QueryGetById = @"SELECT * FROM [dbo].[Announcement] WHERE Id = @Id";

    public const string QueryInsert = @"
            INSERT INTO [dbo].[Announcement] (
                Id,
                Title,
                Content,
                Sort,
                ImageUrl,
                IsActive,
                Created,
                Modified,
                CreatedById,
                ModifiedById,
                CreatedBy,
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName
            )
            VALUES (
                @Id,
                @Title,
                @Content,
                @Sort,
                @ImageUrl,
                @IsActive,
                @Created,
                @Modified,
                @CreatedById,
                @ModifiedById,
                @CreatedBy,
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName
            )";

    public const string QueryUpdate = @"
            UPDATE [dbo].[Announcement]
            SET
                Title = @Title,
                Content = @Content,
                Sort = @Sort,
                ImageUrl = @ImageUrl,
                IsActive = @IsActive,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDelete = @"DELETE FROM [dbo].[Announcement] WHERE Id = @Id";

    public const string QueryDeleteByIds = @"DELETE FROM [dbo].[Announcement] WHERE Id IN @Ids";

    public const string QueryGetActive = @"SELECT * FROM [dbo].[Announcement] WHERE IsActive = 1 ORDER BY [Sort] ASC, Created DESC";
}

