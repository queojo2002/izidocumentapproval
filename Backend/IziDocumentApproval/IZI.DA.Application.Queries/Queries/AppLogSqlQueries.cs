namespace IZI.DA.Application.Queries.Queries;

public class AppLogSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[AppLog] ORDER BY ReferenceCode ASC, CreatedAt ASC";

    public const string QueryGetByAppId = @"SELECT * FROM [dbo].[AppLog] WHERE AppId = @AppId ORDER BY ReferenceCode ASC, CreatedAt ASC";

    public const string QueryGetByAppItemId = @"SELECT * FROM [dbo].[AppLog] WHERE ItemId = @ItemId ORDER BY ReferenceCode ASC, CreatedAt ASC";

    public const string QueryInsert = @"
            INSERT INTO [dbo].[AppLog] (
                Id,
                AppId,
                ParentAppId,
                ItemId,
                ParentItemId,
                ReferenceCode,
                ParentReferenceCode,
                UserId,
                UserName,
                Action,
                Description,
                CreatedAt,
                UpdatedAt
            )
            VALUES (
                @Id,
                @AppId,
                @ParentAppId,
                @ItemId,
                @ParentItemId,
                @ReferenceCode,
                @ParentReferenceCode,
                @UserId,
                @UserName,
                @Action,
                @Description,
                @CreatedAt,
                @UpdatedAt
            )";

    public const string QueryDeleteByItemId = @"DELETE FROM [dbo].[AppLog] WHERE ItemId = @ItemId";

}