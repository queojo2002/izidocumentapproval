namespace IZI.DA.Application.Queries.Queries.Explanation
{
    public class ExplanationTemplateMappingSqlQueries
    {
        public const string GetAllExplanationTemplateMappingByTeamplate = @"
            SELECT * 
            FROM [dbo].[ExplanationTemplateMapping] 
            where IdParent is not null and IdReport = @IdReport
            ORDER BY [Index] ASC";
        public const string GetAllTabExplanationTemplateMapping = @"
            SELECT * 
            FROM [dbo].[ExplanationTemplateMapping] 
            where IdParent is null and IdReport = @IdReport
            ORDER BY [Index] ASC";

        public const string GetAllIdReport = @"
            SELECT * 
            FROM [dbo].[ExplanationTemplateMapping] 
            where IdReport = @IdReport
            ORDER BY [Index] ASC";
        public const string GetAllExplanationTemplateMappingDefaul = @"
            SELECT a.*
            FROM [dbo].[ExplanationTemplateDetails] a join [dbo].[ExplanationTemplates] b
            on a.IdExplanationTemplate = b.Id
            where b.IsDefault = 1
            ORDER BY [Index] ASC";

        public const string QueryGetExplanationTemplateByType = @"SELECT * 
                                                        FROM ExplanationTemplateMapping 
                                                        WHERE IdParent = @IdParent
                                                        ORDER BY [Index] ASC";

        public const string QueryGetById = @"SELECT * 
                                         FROM ExplanationTemplateMapping 
                                         WHERE Id = @Id 
                                         ORDER BY Created DESC";
        public const string QueryExplanationTemplateParentAndChill = @"WITH ret AS (
                                            SELECT *
                                            FROM ExplanationTemplateMapping
                                            WHERE idParent = @TabId  

                                            UNION ALL

                                            SELECT t.*
                                            FROM ExplanationTemplateMapping t
                                            INNER JOIN ret r ON t.idParent = r.id
                                        )
                                        SELECT *
                                        FROM ret
                                        ORDER BY [Index] ASC";

        public const string QueryGetDataParentAndChill = @"WITH ret AS (
                                            SELECT *
                                            FROM ExplanationTemplateMapping
                                            WHERE IdReport = @idReport and IndexCode = @IndexCode  

                                            UNION ALL

                                            SELECT t.*
                                            FROM ExplanationTemplateMapping t
                                            INNER JOIN ret r ON t.idParent = r.id
                                        )
                                        SELECT *
                                        FROM ret
                                        ORDER BY [Index] ASC";

        public const string QueryGetTabByIndexCode = @"
                                        WITH ParentCTE AS (
                                            SELECT * 
                                            FROM ExplanationTemplateMapping
                                            WHERE IdReport = @idReport and IndexCode = @IndexCode

                                            UNION ALL

                                            SELECT p.*
                                            FROM ExplanationTemplateMapping p
                                            INNER JOIN ParentCTE c ON c.IdParent = p.Id
                                        )
                                        SELECT TOP 1 *
                                        FROM ParentCTE
                                        WHERE IdParent IS NULL";

        public const string QueryExplanationTemplateParentAndChillExport = @"WITH ret AS (
    SELECT 
        *,
        CAST(RIGHT('0000' + CAST([Index] AS VARCHAR(10)), 4) AS VARCHAR(MAX)) AS SortPath
    FROM ExplanationTemplateMapping
    WHERE idParent = @TabId

    UNION ALL

    SELECT 
        t.*,
        r.SortPath + '.' + RIGHT('0000' + CAST(t.[Index] AS VARCHAR(10)), 4) AS SortPath
    FROM ExplanationTemplateMapping t
    INNER JOIN ret r ON t.idParent = r.id
)
SELECT *
FROM ret
ORDER BY SortPath
";



        public const string QueryInsertExplanationTemplateMapping = @"
            INSERT INTO [dbo].[ExplanationTemplateMapping]
                ([Id],
                 [IdReport],
                [IdParent],
                [IdExplanationTemplate],
                 [Type],
                 [Index],
                 [IndexCode],
                 [Name],
                 [Description],
                 [MaSo],
                 [ExplanationDetailName],
                 [PartOf],
                 [IsBold],
                 [Created],
                 [Modified],
                 [CreatedById],
                 [ModifiedById],
                 [CreatedBy],
                 [ModifiedBy],
                 [CreatedByFullName],
                 [ModifiedByFullName],
                [RowType],
                [SubTable])
            VALUES
                (@Id,
                @IdReport,
                @IdParent,
                 @IdExplanationTemplate,
                 @Type,
                 @Index,
                 @IndexCode,
                 @Name,
                 @Description,
                 @MaSo,
                 @ExplanationDetailName,
                 @PartOf,
                 @IsBold,
                 @Created,
                 @Modified,
                 @CreatedById,
                 @ModifiedById,
                 @CreatedBy,
                 @ModifiedBy,
                 @CreatedByFullName,
                 @ModifiedByFullName,

@RowType,
@SubTable)";

        public const string QueryUpdateExplanationTemplateMapping = @"
            UPDATE [dbo].[ExplanationTemplateMapping]
            SET 
                [Type] = @Type,
                [IdParent]= @IdParent,
                [Index] = @Index,
                [Name] = @Name,
                [Description] = @Description,
                [MaSo] = @MaSo,
                [ExplanationDetailName] = @ExplanationDetailName,
                [PartOf] = @PartOf,
                [IsBold] = @IsBold,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName,
                [RowType] = @RowType,
                [SubTable] = @SubTable
            WHERE [Id] = @Id";
        public const string QueryDeleteById = @"DELETE FROM ExplanationTemplateMapping WHERE Id = @Id";
        public const string QueryDeleteByIdReport = @"DELETE FROM ExplanationTemplateMapping WHERE IdReport = @IdReport";

        public const string QueryDeleteExplanationTemplateMapping = @"
            DELETE FROM [dbo].[ExplanationTemplateMapping]
            WHERE Id IN @Ids";
    }
}
