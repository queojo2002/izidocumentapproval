namespace IZI.DA.Application.Queries.Queries;

public class AppFileDynamicSqlQueries
{

    public const string QueryInsert = @"
        INSERT INTO [dbo].[AppFileDynamic]
            ([Id],
             [AppId],
             [ItemId],
             [FileAttachments],
             [Note],
             [CreatedBy],
             [CreatedDate],
             [UpdatedAt])
        VALUES
            (@Id, @AppId, @ItemId, @FileAttachments, @Note, @CreatedBy, @CreatedDate, @UpdatedAt)";

    public const string QueryDeleteList = @"DELETE FROM [dbo].[AppFileDynamic] WHERE Id IN @Ids";
    public const string QueryDelete = @"DELETE FROM [dbo].[AppFileDynamic] WHERE Id IN @Ids";
    public const string QuerySelectAll = @"Select * FROM [dbo].[AppFileDynamic] Order by CreatedDate";
    public const string QueryGetById = @"Select * FROM [dbo].[AppFileDynamic] Where Id = @Id";
    public const string QuerySelectItemId = @"Select * FROM [dbo].[AppFileDynamic] Where ItemId = @ItemId Order by CreatedDate";
    public const string QuerySelectByAppIdAndItemId = @"Select * FROM [dbo].[AppFileDynamic] Where AppId = @AppId And ItemId = @ItemId Order by CreatedDate DESC";

}