namespace IZI.DA.Application.Queries.Queries.Explanation
{
    public class ExplanationSqlQueries
    {
        public const string GetExplanationByParent = "select * from [dbo].[Explanation] Where IdParent = @IdParent And [IsDeleted] = 0 Order By Index ASC";

        public const string GetAllExplanation = @"
            SELECT * 
            FROM [dbo].[Explanation] 
            WHERE IsDeleted = 0
            ORDER BY Created DESC";

        public const string QueryGetById = @"
        SELECT * 
        FROM Explanation 
        WHERE Id = @Id 
        ORDER BY Created DESC";

        public const string QueryInsertExplanation = @"
            INSERT INTO [dbo].[Explanation]
                ([Id],
                 [CompanyId],
                 [Year],
                 [Name],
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
                (@Id,
                 @CompanyId,
                 @Year,
                 @Name,
                 @IsDeleted,
                 @Created,
                 @Modified,
                 @CreatedById,
                 @ModifiedById,
                 @CreatedBy,
                 @ModifiedBy,
                 @CreatedByFullName,
                 @ModifiedByFullName)";

        public const string QueryUpdateExplanation = @"
            UPDATE [dbo].[Explanation]
            SET 
                [CompanyId] = @CompanyId,
                [Year] = @Year,
                [Name] = @Name,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName
            WHERE [Id] = @Id
              AND [IsDeleted] = 0";

        public const string QuerySoftDeleteExplanation = @"
            UPDATE [dbo].[Explanation]
            SET IsDeleted = 1
            WHERE Id IN @Ids";

        public const string QueryHardDeleteExplanation = @"
            DELETE FROM [dbo].[Explanation]
            WHERE Id IN @Ids";
    }
}
