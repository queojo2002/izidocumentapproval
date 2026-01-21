namespace IZI.DA.Application.Queries.Queries
{
    public class UnitOfMeasureSqlQueries
    {
        public const string GetAllUnitOfMeasures = @"
            SELECT 
                [Id],
                [Code],
                [Name],
                [Description],
                [Created],
                [Modified]
            FROM [dbo].[UnitOfMeasure] WHERE [IsDeleted] = 0 Order By Created DESC";

        public const string QueryGetUnitOfMeasureById = @"
            SELECT 
                [Id],
                [Code],
                [Name],
                [Description],
                [Created],
                [Modified]
            FROM [dbo].[UnitOfMeasure]
            WHERE [Id] = @Id";

        public const string QueryInsertUnitOfMeasure = @"
            INSERT INTO [dbo].[UnitOfMeasure]
                ([Id],
                 [Code],
                 [Name],
                 [Description],
                 [IsDeleted],
                 [Created],
                 [Modified])
            VALUES
                (@Id,
                 @Code,
                 @Name,
                 @Description,
                 @IsDeleted,
                 @Created,
                 @Modified)";

        public const string QueryUpdateUnitOfMeasure = @"
            UPDATE [dbo].[UnitOfMeasure]
            SET 
                [Code] = @Code,
                [Name] = @Name,
                [Description] = @Description,
                [Modified] = @Modified
            WHERE [Id] = @Id";

        public const string QueryDeleteUnitOfMeasure = @"
            UPDATE [dbo].[UnitOfMeasure]
            SET [IsDeleted] = 1
            WHERE [Id] IN @Ids";
    }
}
