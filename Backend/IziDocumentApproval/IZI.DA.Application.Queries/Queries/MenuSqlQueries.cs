namespace IZI.DA.Menulication.Queries.Queries;

public class MenuSqlQueries
{
    public const string QueryInsertMenu = @"
            INSERT INTO [dbo].[Menus]
                ([Id]
                  ,[Code]
                  ,[Name]
                  ,[ParentId]
                  ,[IsDeleted]
                  ,[Created]
                  ,[Modified]
                  ,[CreatedById]
                  ,[ModifiedById]
                  ,[CreatedBy]
                  ,[ModifiedBy]
                  ,[CreatedByFullName]
                  ,[ModifiedByFullName]
                  ,[Location]
                  ,[GroupId]
                  ,[Url]
                  ,[IconUrl]
                  ,[Vn_Name]
                  ,[IsActivated])
            VALUES
      (@Id, @Code ,@Name ,@ParentId ,@IsDeleted ,@Created ,@Modified ,@CreatedById ,@ModifiedById ,@CreatedBy ,@ModifiedBy ,@CreatedByFullName ,@ModifiedByFullName ,@Location ,@GroupId ,@Url ,@IconUrl ,@Vn_Name ,@IsActivated)";

    public const string QueryUpdateMenu = @"
            UPDATE [dbo].[Menus]
            SET 
                Url = @Url,
                Name = @Name,
                Code = @Code, 
                IconUrl = @IconUrl,
                IsActivated = @IsActivated,
                Modified = @Modified,
                ModifiedBy = @ModifiedBy,
                ModifiedById = @ModifiedById,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDeleteMenu = @"DELETE FROM [dbo].[Menus] WHERE Id IN @Ids";

    public const string QueryDeleteMenuCascade = @"
    WITH RecursiveMenus AS (
        SELECT Id
        FROM [dbo].[Menus]
        WHERE Id IN @Ids

        UNION ALL

        SELECT m.Id
        FROM [dbo].[Menus] m
        INNER JOIN RecursiveMenus rm ON m.ParentId = rm.Id
    )
    DELETE FROM [dbo].[MenuApp] WHERE MenuId IN (SELECT Id FROM RecursiveMenus);
    DELETE FROM [dbo].[Menus] WHERE Id IN (SELECT Id FROM RecursiveMenus);";

    public const string QueryGetAllChild = @"
            WITH RecursiveMenus AS (
                SELECT Id
                FROM [dbo].[Menus]
                WHERE Id IN @Ids

                UNION ALL

                SELECT m.Id
                FROM [dbo].[Menus] m
                INNER JOIN RecursiveMenus rm ON m.ParentId = rm.Id
            )
            SELECT Id FROM RecursiveMenus;";

    public const string QueryGetMenuByAppId = @"
            SELECT m.*
            FROM [dbo].[MenuApp] ma
            JOIN [dbo].[Menus] m ON ma.MenuId = m.Id
            WHERE ma.AppId = @AppId";

    public const string QueryGetByIdMenu = @"
            SELECT *
            FROM [dbo].[Menus]
            WHERE Id = @Id";

    public const string QueryGetByIds = @"SELECT * FROM [dbo].[Menus] WHERE Id IN @Ids";
  

    public const string QueryGetAllMenus = @"
            SELECT *
            FROM [dbo].[Menus]
            ORDER BY [Sort] DESC";

    public const string QueryGetAllMenuIsParent = @"
            SELECT *
            FROM [dbo].[Menus]
            WHERE ParentId IS NULL AND IsActivated = 1
            ORDER BY [Sort] DESC";

    public const string QueryGetMenuNoIsParent = @"
            SELECT *
            FROM [dbo].[Menus]
            WHERE ParentId = @ParentId AND IsActivated = 1";

    public const string QueryGetMenuHaveApp = @"
            SELECT *
                FROM [dbo].[Menus]
                WHERE Id NOT IN (
                    SELECT DISTINCT MenuId
                    FROM [dbo].[MenuApp]
                )";

    public const string QueryGetByMenuCode = @"
            SELECT *
            FROM [dbo].[Menus]
            WHERE Code COLLATE SQL_Latin1_General_CP1_CI_AS = @Code";


    public const string QueryGetAllAndSearchTermMenus = @"
            SELECT *
            FROM [dbo].[Menus]
            WHERE 
                (Code LIKE N'%' + @searchTerm + '%' OR
                    Name LIKE N'%' + @searchTerm + '%' )
            ORDER BY [Sort] DESC";


    public const string checkTableQuery = @"
                SELECT COUNT(*) 
                FROM INFORMATION_SCHEMA.TABLES 
                WHERE TABLE_NAME = @TableName";

    public const string QueryActiveListMenu = @"
            Update 
                [dbo].[Menus]
            SET 
                IsActivated = 1, 
                Modified = @Modified,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName,
                ModifiedById = @ModifiedById
            WHERE Id IN @IdsMenu";

    public const string QueryGetListMenuByUser = @"
    SELECT 
        m.*
    FROM 
        Menus m
    WHERE 
        m.ParentId IS NULL

    UNION ALL

    SELECT 
        m.*
    FROM 
        Menus m
    JOIN Menus p ON m.ParentId = p.Id
    LEFT JOIN MenuApp ma ON m.Id = ma.MenuId
    WHERE p.ParentId IS NULL;
    ";

    public const string QueryGetAllMenuAnalyst = @"Select * From MenuAnalyst";

    public const string QueryInsertMenuAnalyst = @"INSERT INTO [dbo].[MenuAnalyst] (Id, MenuId, AnalystId) VALUES (@Id, @MenuId, @AnalystId)";

    public const string QueryGetMenuAnalystById = @"SELECT * FROM [dbo].[MenuAnalyst] WHERE MenuId = @MenuId";

    public const string QueryDeleteMenuAnalyst = @"
            DELETE FROM [dbo].[MenuAnalyst]
            WHERE MenuId IN @Ids";
}

