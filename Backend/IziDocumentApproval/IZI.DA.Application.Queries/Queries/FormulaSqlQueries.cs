namespace IZI.DA.Application.Queries.Queries
{
    public class FormulaSqlQueries
    {
        public const string GetAllFormulas = @"
            SELECT 
                [Id],
                [Name],
                [ReportType],
                [Description],
                [Created],
                [Modified]
            FROM [dbo].[Formulas]
            WHERE [IsDeleted] = 0 Order By Created DESC";

        public const string QueryGetFormulaById = @"
            SELECT 
                *
            FROM [dbo].[Formulas]
            WHERE Id = @Id";

        public const string QueryInsertFormula = @"
            INSERT INTO [dbo].[Formulas]
                ([Id],
                 [Name],
                 [ReportType],
                 [Description],
                 [Created],
                 [Modified],
                 [IsDeleted])
            VALUES
                (@Id,
                 @Name,
                 @ReportType,
                 @Description,
                 @Created,
                 @Modified,
                 @IsDeleted)";

        public const string QueryUpdateFormula = @"
            UPDATE [dbo].[Formulas]
            SET 
                [Name] = @Name,
                [ReportType] = @ReportType,
                [Description] = @Description,
                [Modified] = @Modified
            WHERE [Id] = @Id";

        public const string QueryDeleteFormula = @"
             UPDATE [dbo].[Formulas]
            SET [IsDeleted] = 1
            WHERE [Id] IN @Ids";
    }
}
