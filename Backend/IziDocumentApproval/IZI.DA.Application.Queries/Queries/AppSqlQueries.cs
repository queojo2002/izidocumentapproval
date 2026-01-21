namespace IZI.DA.Application.Queries.Queries;

public class AppSqlQueries
{
    public const string QueryInsertApp = @"
        INSERT INTO [dbo].[App]
            ([Id],
             [AppName],
             [AppCode],
             [Prefix],
             [Description],
             [Status],
             [HasAttachment],
             [HasWorkflowConfig],
             [IsAllowSelectDataWhenLinked],
             [IsAllowAddFileWhenInWorkflow],
             [Type],
             [CreatedBy],
             [CreatedDate],
             [UpdatedAt],
             [IsDeleted],
             [IsMapping])
        VALUES
            (@Id, @AppName, @AppCode, @Prefix, @Description, @Status, @HasAttachment, @HasWorkflowConfig, @IsAllowSelectDataWhenLinked, @IsAllowAddFileWhenInWorkflow, @Type, @CreatedBy, @CreatedDate, @UpdatedAt, @IsDeleted,@IsMapping)";

    public const string QueryInsertAppRoleMapping = @"
            INSERT INTO [dbo].[AppRoleMapping]
                ([Id],
                 [AppId],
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
                (@Id, @AppId, @RoleId, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

    public const string QueryInsertAppDepartmentMapping = @"
            INSERT INTO [dbo].[AppDepartmentMapping]
                ([Id],
                 [AppId],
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
                (@Id, @AppId, @UnitId, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

    public const string QueryDeleteAppRoleMapping = @"
            DELETE FROM [dbo].[AppRoleMapping]
            WHERE AppId = @AppId";

    public const string QueryDeleteAppRoleMappingByAppIds = @"
            DELETE FROM [dbo].[AppRoleMapping]
            WHERE AppId IN @AppIds";

    public const string QueryDeleteAppDepartmentMapping = @"
            DELETE FROM [dbo].[AppDepartmentMapping]
            WHERE AppId = @AppId";

    public const string QueryDeleteAppDepartmentMappingByAppIds = @"
            DELETE FROM [dbo].[AppDepartmentMapping]
            WHERE AppId IN @AppIds";

    public const string QueryUpdateApp = @"
            UPDATE [dbo].[App]
            SET 
                AppName = @AppName,
                Prefix = @Prefix,
                Description = @Description,
                Status = @Status,
                HasAttachment = @HasAttachment,
                HasWorkflowConfig = @HasWorkflowConfig,
                IsAllowSelectDataWhenLinked = @IsAllowSelectDataWhenLinked,
                UpdatedAt = @UpdatedAt,
                IsMapping = @IsMapping
            WHERE Id = @Id";

    public const string QueryDeleteApp = @"
            DELETE FROM [dbo].[App]
            WHERE Id IN @Ids";

    public const string QueryGetByIdApp = @"
            SELECT *
            FROM [dbo].[App]
            WHERE Id = @Id AND IsDeleted = 0";
    public const string QueryGetAllByIdApp = @"
            SELECT *
            FROM [dbo].[App]
            WHERE Id = @Id";

    public const string QueryGetAppType = @"
            SELECT a.*, c.Url
            FROM [dbo].[App] a JOIN [dbo].[MenuApp] b on a.Id = b.AppId JOIN [dbo].[Menus] c on b.MenuId = c.Id
            WHERE a.Type = 1";

    public const string QueryCheckDeleteByAppIdDetails = @"
        SELECT *
        FROM [dbo].[AppField]
        WHERE AppIdDetails = @AppIdDetails AND IsDelete = 0";

    public const string QueryCheckDeleteByAppIdLookup = @"
        SELECT *
        FROM [dbo].[AppField]
        WHERE AppIdLookup = @AppIdLookup AND IsDelete = 0";


    public const string QueryGetByCreatedBy = @"
            SELECT *
            FROM [dbo].[App]
            WHERE CreatedBy = @CreatedBy AND IsDeleted = 0";

    public const string QueryGetAppDepartmentMappingByAppId = @"
            SELECT *
            FROM [dbo].[AppDepartmentMapping]
            WHERE AppId = @AppId";

    public const string QueryGetAppRoleMappingByAppId = @"
            SELECT *
            FROM [dbo].[AppRoleMapping]
            WHERE AppId = @AppId";

    public const string QueryGetAllApps = @"
            SELECT *
            FROM [dbo].[App]
            Where IsDeleted = 0
            ORDER BY CreatedDate DESC";

    public const string QueryGetAllAppsByType = @"
            SELECT *
            FROM [dbo].[App]
            WHERE IsDeleted = 0 AND Type = @Type
            ORDER BY CreatedDate DESC";

    public const string QueryGetAllAppNoMenuApp = @"
             SELECT *
                FROM [dbo].[App]
                WHERE IsDeleted = 0 AND Id NOT IN (
                    SELECT DISTINCT AppId
                    FROM [dbo].[MenuApp]
                )";

    public const string QueryGetByAppCode = @"
                                                SELECT *
                                                FROM [dbo].[App]
                                                WHERE AppCode COLLATE SQL_Latin1_General_CP1_CI_AS = @AppCode AND IsDeleted = 0";


    public const string QueryGetAllAndSearchTermApps = @"
                                            SELECT *
                                            FROM [dbo].[App]
                                            WHERE IsDeleted = 0 AND
                                                (AppCode LIKE N'%' + @searchTerm + '%' OR
                                                 AppName LIKE N'%' + @searchTerm + '%' OR
                                                 Description LIKE N'%' + @searchTerm + '%')
                                            ORDER BY CreatedDate DESC";


    public const string CheckTableQuery = @"
                SELECT COUNT(*) 
                FROM INFORMATION_SCHEMA.TABLES 
                WHERE TABLE_NAME = @TableName";


    public const string QueryCreateTableApp = @"
    IF NOT EXISTS (
        SELECT * FROM INFORMATION_SCHEMA.TABLES
        WHERE TABLE_NAME = @TableName
    )
    BEGIN
        DECLARE @sql NVARCHAR(MAX);
        SET @sql = '
            CREATE TABLE [' + @TableName + '] (
                [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                [ReferenceCode] NVARCHAR(50),
                [Title] NVARCHAR(255),
                [CreatedAt] DATETIME NULL,
                [UpdatedAt] DATETIME NULL,
                [CreatedBy] UNIQUEIDENTIFIER NULL,
                [Status] int NULL,
                [IsLinked] bit NULL,
                [Attachment] nvarchar(MAX) NULL,
                [OriginalFileName] nvarchar(MAX) NULL
            )';
        EXEC sp_executesql @sql;
    END";

    public const string QueryActiveListApp = @"
            Update 
                [dbo].[App]
            SET 
                Status = 1, UpdatedAt = @UpdatedAt
            WHERE Id IN @IdsApp";

    public const string QueryUpdateDeleteApp = @"
            UPDATE [dbo].[App]
            SET 
                IsDeleted = 1,
                UpdatedAt = @UpdatedAt
            WHERE Id IN @Ids";

    public const string QueryCheckColumnsNotNull = @"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @AppCode AND IS_NULLABLE = 'NO'";

    public const string InsertMappingSqlGeneralJournalsDraft = @"
            INSERT INTO GeneralJournals (
                Id,
                DepartmentId,
                DateOfPeriod,
                DocumentNo,
                DocumentDate,
                Description,
                TotalAmount,
                VATPercent,
                KhId,
                Created,
                Modified,
                CreatedById,
                ModifiedById,
                CreatedBy,
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName,
                IsDeleted
            )
            VALUES (
                @Id,
                @DepartmentId,
                @DateOfPeriod,
                @DocumentNo,
                @DocumentDate,
                @Description,
                @TotalAmount,
                @VATPercent,
                @KhId,
                @Created,
                @Modified,
                @CreatedById,
                @ModifiedById,
                @CreatedBy,
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName,
                0
            )";
}

