namespace IZI.DA.Application.Queries.Queries;

public class AppFieldSqlQueries
{
    public const string QueryInsertAppField = @"
            INSERT INTO [dbo].[AppField]
                ([Id],
                 [AppId],
                 [AppIdDetails],
                 [AppIdLookup],
                 [CategoryId],
                 [FieldId],
                 [IsRequired],
                 [IsMultiple],
                 [Sort],
                 [IsLinked],
                 [UpdatedAt],
                 [CreatedAt],
                 [IsDelete],
                 [Max],
                 [Min],
                 [Precision],
                 [Scale],
                 [Picker],
                 [Expression],
                 [MaxLength],
                 [Key],
                 [Name],
                 [IsDuplicate],
                 [DefaultValue])
            VALUES
                (@Id, @AppId, @AppIdDetails, @AppIdLookup, @CategoryId, @FieldId, @IsRequired, @IsMultiple, @Sort, @IsLinked, @UpdatedAt, @CreatedAt, @IsDelete,
                 @Max, @Min, @Precision, @Scale, @Picker, @Expression, @MaxLength, @Key, @Name, @IsDuplicate,@DefaultValue)";

    public const string QueryUpdateAppField = @"
            UPDATE 
                [dbo].[AppField]
            SET 
                IsRequired = @IsRequired,
                Sort = @Sort,
                IsLinked = @IsLinked,
                UpdatedAt = @UpdatedAt,
                IsDelete = @IsDelete,
                Max = @Max,
                Min = @Min,
                MaxLength = @MaxLength,
                Name = @Name,
                Precision = @Precision, 
                Scale = @Scale,
                Picker = @Picker,
                Expression = @Expression,
                AppIdDetails = @AppIdDetails,
                CategoryId = @CategoryId,
                IsDuplicate = @IsDuplicate,
                AppIdLookup = @AppIdLookup,
                IsMultiple = @IsMultiple,
                DefaultValue = @DefaultValue
            WHERE 
                Id = @Id";

    public const string QueryUpdateSortAppField = @"
            UPDATE 
                [dbo].[AppField]
            SET 
                Sort = @Sort
            WHERE 
                Id = @Id";

    public const string QueryDeleteAppField = @"
            DELETE FROM [dbo].[AppField]
            WHERE Id IN @Ids";

    public const string QueryDeleteAppFieldOne = @"
            DELETE FROM [dbo].[AppField]
            WHERE Id = @Id";

    public const string QueryDeleteIdApp = @"
            DELETE FROM [dbo].[AppField]
            WHERE AppId IN @AppId";

    public const string QueryGetByIdAppField = @"
            SELECT *
            FROM [dbo].[AppField]
            WHERE Id = @Id";
    public const string QueryGetByIdCategory = @"
            SELECT *
            FROM [dbo].[AppField]
            WHERE CategoryId = @CategoryId";

    public const string QueryGetAllAppFields = @"
            SELECT *
            FROM [dbo].[AppField]
            ORDER BY Name ASC";


    public const string QueryGetByAppId = @"
            SELECT *
            FROM [dbo].[AppField]
            WHERE AppId = @AppId
            ORDER BY Sort ASC";

    public const string QueryGetFieldByIds = @"
            SELECT *
            FROM [dbo].[Field]
            WHERE Id IN @Ids";

    public const string QueryGetFieldById = @"
            SELECT *
            FROM [dbo].[Field]
            WHERE Id = @Id";

    public const string checkColumnQuery = $@"
                          SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS 
                          WHERE TABLE_NAME = @TableName AND COLUMN_NAME = @ColumnName";

    public const string QueryGetFieldByKey = @"
                            SELECT 
                                f.*
                            FROM 
                                AppField af
                            INNER JOIN 
                                Field f ON f.Id = af.FieldId
                            WHERE 
                                af.[Key] = @Key
                            ";

    public const string DuplicateColumn = $@"
 
                            IF @IsDuplicate = 1
                            BEGIN
                                DECLARE @AppCode NVARCHAR(100);
                                SELECT @AppCode = AppCode FROM App WHERE Id = @AppId;

                                DECLARE @Key NVARCHAR(100);
                                SELECT @Key = [Key] FROM AppField WHERE Id = @FieldId;

                                DECLARE @TableName NVARCHAR(128) = @AppCode;
                                DECLARE @ConstraintName NVARCHAR(128) = 'UQ_' + @TableName + '_' + @Key;

                                IF NOT EXISTS (
                                    SELECT 1
                                    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
                                    WHERE TABLE_NAME = @TableName
                                      AND CONSTRAINT_NAME = @ConstraintName
                                      AND CONSTRAINT_TYPE = 'UNIQUE'
                                )
                                BEGIN
                                    DECLARE @sql NVARCHAR(MAX) = '
                                        ALTER TABLE [' + @TableName + '] 
                                        ADD CONSTRAINT [' + @ConstraintName + '] 
                                        UNIQUE ([' + @Key + '])';

                                    EXEC(@sql);
                                END
                            END";

    public const string DeleteUniqueDulicate = $@"
                            
                            BEGIN
                                
                                DECLARE @AppCode NVARCHAR(100);
                                SELECT @AppCode = AppCode FROM App WHERE Id = @AppId;

                                
                                DECLARE @Key NVARCHAR(100);
                                SELECT @Key = [Key] FROM AppField WHERE Id = @FieldId;
                                
                                IF @AppCode IS NOT NULL AND @Key IS NOT NULL
                                BEGIN
                                    DECLARE @TableName NVARCHAR(128) = @AppCode;
                                    DECLARE @ConstraintName NVARCHAR(128) = 'UQ_' + @TableName + '_' + @Key;

                                    IF EXISTS (
                                        SELECT 1
                                        FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
                                        WHERE TABLE_NAME = @TableName
                                          AND CONSTRAINT_NAME = @ConstraintName
                                          AND CONSTRAINT_TYPE = 'UNIQUE'
                                    )
                                    BEGIN
                                        DECLARE @sql NVARCHAR(MAX) = '
                                            ALTER TABLE [' + @TableName + '] 
                                            DROP CONSTRAINT [' + @ConstraintName + ']';

                                        EXEC(@sql);
                                    END
                                END
                            END
";

}

