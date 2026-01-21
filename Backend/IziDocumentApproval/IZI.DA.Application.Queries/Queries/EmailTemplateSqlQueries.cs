namespace IZI.DA.Application.Queries.Queries;

public static class EmailTemplateSqlQueries
{
    public const string QueryGetAll = @"
            SELECT * 
            FROM [dbo].[EmailTemplates] 
            ORDER BY Created DESC";

    public const string QueryGetAllAvailable = @"
            SELECT * 
            FROM [dbo].[EmailTemplates] 
            WHERE IsDeleted = 0 AND IsHidden = 0
            ORDER BY Created DESC";

    public const string QueryGetById = @"
            SELECT * 
            FROM [dbo].[EmailTemplates] 
            WHERE Id = @Id";

    public const string QueryGetByTemplateCode = @"
            SELECT * 
            FROM [dbo].[EmailTemplates] 
            WHERE TemplateCode = @TemplateCode";

    public const string QueryInsert = @"
            INSERT INTO [dbo].[EmailTemplates] (
                Id,
                TemplateCode,
                TemplateName,
                TemplateDescription,
                Subject,
                BodyHTML,
                IsHidden,
                IsDeleted,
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
                @TemplateCode,
                @TemplateName,
                @TemplateDescription,
                @Subject,
                @BodyHTML,
                @IsHidden,
                @IsDeleted,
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
            UPDATE [dbo].[EmailTemplates]
            SET
                TemplateCode = @TemplateCode,
                TemplateName = @TemplateName,
                TemplateDescription = @TemplateDescription,
                Subject = @Subject,
                BodyHTML = @BodyHTML,
                IsHidden = @IsHidden,
                IsDeleted = @IsDeleted,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDelete = @"
            DELETE FROM [dbo].[EmailTemplates] 
            WHERE Id = @Id";

    public const string QueryDeleteByIds = @"
            DELETE FROM [dbo].[EmailTemplates] 
            WHERE Id IN @Ids";

    public const string IsDeletableQuery = @"
            SELECT CASE 
                WHEN EXISTS (
                    SELECT 1 
                    FROM [dbo].[DocumentMappingEmailTemplate]
                    WHERE IdEmailTemplate IN @Ids
                ) THEN 1 
                ELSE 0 
            END";
}

