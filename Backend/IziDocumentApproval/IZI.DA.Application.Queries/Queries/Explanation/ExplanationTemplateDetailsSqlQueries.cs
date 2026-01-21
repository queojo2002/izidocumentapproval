namespace IZI.DA.Application.Queries.Queries.Explanation
{
    public class ExplanationTemplateDetailsSqlQueries
    {
        public const string GetAllExplanationTemplateDetailByTeamplate = @"
            SELECT * 
            FROM [dbo].[ExplanationTemplateDetails] 
            where IdParent is not null and IdExplanationTemplate = @IdExplanationTemplate
            ORDER BY [Index] ASC";
        public const string GetAllTabExplanationTemplateDetails = @"
            SELECT * 
            FROM [dbo].[ExplanationTemplateDetails] 
            where IdParent is null and IdExplanationTemplate = @IdExplanationTemplate
            ORDER BY [Index] ASC";
        public const string GetAllExplanationTemplateDetailDefaul = @"
            SELECT * 
            FROM [dbo].[ExplanationTemplates] 
            where  IsDefault = 1";

        public const string QueryGetExplanationTemplateByType = @"SELECT * 
                                                        FROM ExplanationTemplateDetails 
                                                        WHERE IdParent = @IdParent
                                                        ORDER BY [Index] ASC";

        public const string QueryGetById = @"SELECT * 
                                         FROM ExplanationTemplateDetails 
                                         WHERE Id = @Id 
                                         ORDER BY Created DESC";
        public const string QueryExplanationTemplateParentAndChill = @"WITH ret AS (
                                            SELECT *
                                            FROM ExplanationTemplateDetails
                                            WHERE idParent = @TabId  

                                            UNION ALL

                                            SELECT t.*
                                            FROM ExplanationTemplateDetails t
                                            INNER JOIN ret r ON t.idParent = r.id
                                        )
                                        SELECT *
                                        FROM ret
                                        ORDER BY [Index] ASC";

        public const string QueryExplanationTemplateParentAndChillExport = @"WITH ret AS (
    SELECT 
        *,
        CAST(RIGHT('0000' + CAST([Index] AS VARCHAR(10)), 4) AS VARCHAR(MAX)) AS SortPath
    FROM ExplanationTemplateDetails
    WHERE idParent = @TabId

    UNION ALL

    SELECT 
        t.*,
        r.SortPath + '.' + RIGHT('0000' + CAST(t.[Index] AS VARCHAR(10)), 4) AS SortPath
    FROM ExplanationTemplateDetails t
    INNER JOIN ret r ON t.idParent = r.id
)
SELECT *
FROM ret
ORDER BY SortPath
";


        public const string QueryInsertExplanationTemplateDetails = @"
            INSERT INTO [dbo].[ExplanationTemplateDetails]
                ([Id],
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
                 [Isitali],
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
                 @Isitali,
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

        public const string QueryUpdateExplanationTemplateDetails = @"
            UPDATE [dbo].[ExplanationTemplateDetails]
            SET 
                [Type] = @Type,
                [IdParent]= @IdParent,
                [Index] = @Index,
                [IndexCode] = @IndexCode,
                [Name] = @Name,
                [Description] = @Description,
                [MaSo] = @MaSo,
                [ExplanationDetailName] = @ExplanationDetailName,
                [PartOf] = @PartOf,
                [Isitali] = @Isitali,
                [IsBold] = @IsBold,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName,
[RowType] = @RowType,
[SubTable] = @SubTable
            WHERE [Id] = @Id";
        public const string QueryDeleteById = @"
        DELETE 
        FROM ExplanationTemplateDetails 
        WHERE Id = @Id";
        public const string QueryDeleteExplanationTemplateDetails = @"
            DELETE FROM [dbo].[ExplanationTemplateDetails]
            WHERE Id IN @Ids";
    }
}
