namespace IZI.DA.Application.Queries.Queries;

public class MenusSqlQueries
{
    public const string GetAll = @"
            SELECT *
            FROM [dbo].[Menus]";
    public const string GetMenusByParent = "select * from [dbo].[Menus] where ParentId = @ParentId";
    public const string InsertMenus = @"INSERT INTO [dbo].[Menus]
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
                         VALUES (@Id
                               ,@Code
                               ,@Name
                               ,@ParentId
                               ,@IsDeleted
                               ,@Created
                               ,@@Modified
                               ,@CreatedById
                               ,@ModifiedById
                               ,@CreatedBy
                               ,@ModifiedBy
                               ,@CreatedByFullName
                               ,@ModifiedByFullName
                               ,@Location
                               ,@GroupId
                               ,@Url
                               ,@IconUrl
                               ,@Vn_Name
                               ,@IsActivated)";

    public const string QueryGetMenuUserMappingByMenuId = @"
            SELECT *
            FROM [dbo].[MenuUserMapping]
            WHERE MenuId = @MenuId";


    public const string QueryGetMenuDepartmentMappingByMenuId = @"
            SELECT *
            FROM [dbo].[MenuDepartmentMapping]
            WHERE MenuId = @MenuId";

    public const string QueryGetMenuRoleMappingByMenuId = @"
            SELECT *
            FROM [dbo].[MenuRoleMapping]
            WHERE MenuId = @MenuId";

    public const string QueryInsertMenuUserMapping = @"
            INSERT INTO [dbo].[MenuUserMapping]
                ([Id]
              ,[MenuId]
              ,[UserId]
              ,[IsDeleted]
              ,[Created]
              ,[Modified]
              ,[CreatedById]
              ,[ModifiedById]
              ,[CreatedBy]
              ,[ModifiedBy]
              ,[CreatedByFullName]
              ,[ModifiedByFullName])
            VALUES
                (@Id, @MenuId, @UserId, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

    public const string QueryInsertMenuRoleMapping = @"
            INSERT INTO [dbo].[MenuRoleMapping]
                ([Id],
                 [MenuId],
                 [RoleId],
                 [IsDeleted],
                 [Created],
                 [Modified],
                 [CreatedById],
                 [ModifiedById],
                 [CreatedBy],
                 [ModifiedBy],
                 [CreatedByFullName],
                 [ModifiedByFullName])
            VALUES
                (@Id, @MenuId, @RoleId, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

    public const string QueryInsertMenuDepartmentMapping = @"
            INSERT INTO [dbo].[MenuDepartmentMapping]
                ([Id],
                 [MenuId],
                 [UnitId],
                 [IsDeleted],
                 [Created],
                 [Modified],
                 [CreatedById],
                 [ModifiedById],
                 [CreatedBy],
                 [ModifiedBy],
                 [CreatedByFullName],
                 [ModifiedByFullName])
            VALUES
                (@Id, @MenuId, @UnitId, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

    public const string QueryDeleteMenus = @"DELETE FROM [dbo].[Menus] WHERE Id = @Id";

    public const string QueryDeleteMenuUserMapping = @"
            DELETE FROM [dbo].[MenuUserMapping]
            WHERE MenuId = @MenuIds";

    public const string QueryDeleteMenuUserMappingByMenuIds = @"
            DELETE FROM [dbo].[MenuUserMapping]
            WHERE MenuId IN @MenuIds";

    public const string QueryDeleteMenuRoleMapping = @"
            DELETE FROM [dbo].[MenuRoleMapping]
            WHERE MenuId = @MenuIds";

    public const string QueryDeleteMenuRoleMappingByMenuIds = @"DELETE FROM [dbo].[MenuRoleMapping] WHERE MenuId IN @MenuIds";

    public const string QueryDeleteMenuRoleMappingByMenuId = @"DELETE FROM [dbo].[MenuRoleMapping] WHERE MenuId = @MenuId";

    public const string QueryDeleteMenuDepartmentMapping = @"DELETE FROM [dbo].[MenuDepartmentMapping] WHERE MenuId = @MenuIds";

    public const string QueryDeleteMenuDepartmentMappingByMenuIds = @"DELETE FROM [dbo].[MenuDepartmentMapping] WHERE MenuId IN @MenuIds";

    public const string QueryDeleteMenuDepartmentMappingByMenuId = @"DELETE FROM [dbo].[MenuDepartmentMapping] WHERE MenuId = @MenuId";

    public const string QueryDeleteMenuUserMappingByMenuId = @"DELETE FROM [dbo].[MenuUserMapping] WHERE MenuId = @MenuId";

    public const string QueryDeleteMenuAnalystByMenuId = @"DELETE FROM [dbo].[MenuAnalyst] WHERE MenuId = @MenuId";

    public const string QueryDeleteMenuAnalystByAnalystId = @"DELETE FROM [dbo].[MenuAnalyst] WHERE AnalystId = @AnalystId";

    public const string QueryGetMenuAnalystByAnalystId = @"SELECT * FROM [dbo].[MenuAnalyst] Where AnalystId = @AnalystId";

}
