namespace IZI.DA.Application.Queries.Queries;

public static class MappingMenuQueries
{
    public const string QueryMappingMenuByIds = @"SELECT * FROM [dbo].[MappingMenu] WHERE Id IN @Ids";

    public const string QueryGetAllMenuMapping = @"
            SELECT *
            FROM [dbo].[MappingMenu]
            WHERE IdParent IS NULL 
            ORDER BY [Sort] DESC";

    public const string QueryGetMappingMenuNoIsParent = @"
            SELECT *
            FROM [dbo].[MappingMenu]
            WHERE IdParent = @ParentId";

    public const string QueryMappingMenuHierarchyByIds = @"
            WITH MenuTree AS (
                SELECT *
                FROM [dbo].[MappingMenu]
                WHERE Id IN @Ids

                UNION ALL

                SELECT m.*
                FROM [dbo].[MappingMenu] m
                INNER JOIN MenuTree mt ON m.IdParent = mt.IdMenu
            )
            SELECT * FROM MenuTree;";


    public const string QueryGetAllMenuMappingByIdUser = @"select distinct n.*
        from [dbo].[NavigationRole] nr
                 join [dbo].[MappingMenu] n on nr.IdNavigation = n.IdMenu
        where nr.IdRole IN (select r.Id
                            from [dbo].[User] u
                                     join [dbo].[UserRole] ur on ur.IdUser = u.Id
                                     join [dbo].[Role] r on r.Id = ur.IdRole
                            where u.Id = @IdUser)";

    public const string QueryGetByIdMenu = @"
            SELECT *
            FROM [dbo].[MappingMenu]
            WHERE Id = @Id";

    public const string QueryUpdateMappingMenu = @"
            UPDATE MappingMenu
            SET MenuName = @MenuName,
                IdParent = @IdParent,
                Icon = @Icon,
                Url = @Url,
                Created = @Created
            WHERE Id = @Id
            ";

    public const string QueryInsertMappingMenu = @"
            INSERT INTO [dbo].[MappingMenu]
            (
                [Id],
                [IdMenu],
                [Sort],
                [TypeMenu],
                [Created],
                [MenuName],
                [IdParent],
                [Icon],
                [Url]        
            )
            VALUES
            (
                @Id,
                @IdMenu,
                @Sort,
                @TypeMenu,
                @Created,
                @MenuName,
                @IdParent,
                @Icon,
                @Url
            );
        ";
    public const string QueryDeleteMappingMenu = @"DELETE FROM [dbo].[MappingMenu] WHERE Id IN @Ids";

    public const string QueryDeleteMappingMenuByIdMenu = @"DELETE FROM [dbo].[MappingMenu] WHERE IdMenu = @IdMenu";
}

