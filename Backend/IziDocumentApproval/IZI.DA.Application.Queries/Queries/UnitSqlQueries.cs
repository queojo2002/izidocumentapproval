namespace IZI.DA.Application.Queries.Queries;

public static class UnitSqlQueries
{
    public const string GetAllUnit = "select * from [dbo].[Unit]  order by CreatedDate desc";
    public const string GetAllUnitIds = "select * from [dbo].[Unit] where IsDelete = 0 order by CreatedDate desc";
    public const string GetAllUnitAvailable = "select * from Unit where IsHide = 0 and IsDelete = 0  order by CreatedDate desc";
    public const string GetByIdUnit = "select * from [dbo].[Unit] where Id = @Id";
    public const string GetUnitByIds = "select *from [dbo].[Unit] where Id IN @Ids";
    public const string GetUnitByUnitCode = "select * from [dbo].[Unit] where UnitCode = @UnitCode";
    public const string GetUnitByParent = "select * from [dbo].[Unit] where ParentId = @ParentId";
    public const string DeleteUnitByIds = @"
        DELETE FROM UserDepartmentMapping
        WHERE DepartmentId IN @Ids;

        DELETE FROM MenuDepartmentMapping 
        WHERE UnitId IN @Ids;

        DELETE FROM AppDepartmentMapping 
        WHERE UnitId IN @Ids;

        UPDATE Unit SET IsDelete = 1 WHERE Id IN @Ids";
    public const string GetUnitByIdUser = @"
        SELECT u.*
        FROM Unit u
        INNER JOIN UserUnitMapping uum ON u.Id = uum.UnitId
        WHERE uum.UserId = @UserId AND u.IsHide = 0
        ORDER BY u.CreatedDate DESC";
    public const string QueryGetUserRoleByIdUnit = @"Select * from [dbo].[User] where UnitId = @UnitId";

    public const string UpdateUnit = "UPDATE Unit SET UnitName = @UnitName, ParentId = @ParentId WHERE Id = @Id";

    public const string HideUnit = "UPDATE Unit SET IsHide = @IsHide WHERE Id In @Ids";


    public const string QueryUnitParentAndChill = @"WITH ret AS(
                                            SELECT  *
                                            FROM    Unit
                                            WHERE   ID IN @ID
                                            UNION ALL
                                            SELECT  t.*
                                            FROM    Unit t INNER JOIN
                                                    ret r ON t.ParentId = r.ID
                                    )
                                    SELECT  Id
                                    FROM ret";
    public const string QueryUnitParentAndChillNew = @"WITH ret AS(
                                            SELECT  *
                                            FROM    Unit
                                            WHERE   ID = @Id
                                            UNION ALL
                                            SELECT  t.*
                                            FROM    Unit t INNER JOIN
                                                    ret r ON t.ParentId = r.ID
                                    )
                                    SELECT  Id
                                    FROM ret";

    public const string InsertUnit = @"INSERT INTO [dbo].[Unit]
                               ([Id]
                               ,[UnitName]
                               ,[ParentId]
                               ,[Status]
                               ,[CreatedBy]
                               ,[CreatedDate]
                               ,[UnitCode]
                               ,[IsHide]
                               ,[IsDelete])
                         VALUES (@Id, @UnitName, @ParentId, @Status, @CreatedBy, @CreatedDate, @UnitCode, @IsHide, @IsDelete)";

    public const string InsertUnitDeleted = @"INSERT INTO [dbo].[Deleted_Unit]
                               ([Id]
                               ,[UnitName]
                               ,[ParentId]
                               ,[Status]
                               ,[CreatedBy]
                               ,[CreatedDate]
                               ,[UnitCode]
                               ,[IsHide])
                         VALUES (@Id, @UnitName, @ParentId, @Status, @CreatedBy, @CreatedDate, @UnitCode, @IsHide)";

    public const string GetTopParentUnit = @"
        WITH ParentUnits AS (
            SELECT Id, UnitName, ParentId
            FROM Unit
            WHERE Id = @UnitId

            UNION ALL

            SELECT u.Id, u.UnitName, u.ParentId
            FROM Unit u
            INNER JOIN ParentUnits pu ON u.Id = pu.ParentId
        )
        SELECT TOP 1 Id, UnitName, ParentId
        FROM ParentUnits
        ORDER BY CASE WHEN ParentId IS NULL THEN 0 ELSE 1 END";
}