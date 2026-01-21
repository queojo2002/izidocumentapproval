namespace IZI.DA.Menulication.Queries.Queries;

public class MenuAppSqlQueries
{
    public const string QueryGetAllMenuApp = @"
            SELECT *
            FROM [dbo].[MenuApp]";

    public const string QueryInsertMenuApp = @"
            INSERT INTO [dbo].[MenuApp] (Id, MenuId, AppId)
            VALUES (@Id, @MenuId, @AppId)";

    public const string QueryUpdateMenuApp = @"
            UPDATE[dbo].[MenuApp]
            SET
                AppId = @AppId
            WHERE MenuId = @MenuId";

    public const string QueryGetByIdMenuApp = @"
            SELECT *
            FROM [dbo].[MenuApp]
            WHERE MenuId = @Id";

    public const string QueryGetByMenuId = @"
            SELECT *
            FROM [dbo].[MenuApp]
            WHERE MenuId = @MenuId";

    public const string QueryGetByAppId = @"
            SELECT *
            FROM [dbo].[MenuApp]
            WHERE AppId = @AppId";

    public const string QueryDeleteMenuApp = @"
            DELETE FROM [dbo].[MenuApp]
            WHERE MenuId IN @Ids";

    public const string QueryDeleteMenuAppByMenuId = @"
            DELETE FROM [dbo].[MenuApp]
            WHERE MenuId = @MenuId";

    public const string QueryDeleteMenuAnalystByMenuId = @"
            DELETE FROM [dbo].[MenuApp]
            WHERE MenuId = @MenuId";

    public const string QueryDeleteMenuAppByAppIds = @"
            DELETE FROM [dbo].[MenuApp]
            WHERE AppId IN @AppIds";

}

