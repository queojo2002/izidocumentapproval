namespace IZI.DA.Application.Queries.Queries
{
    public class GeneralJournalTypeSqlQueries
    {
        public const string GetAllGeneralJournalTypes = @"
            SELECT 
                [Id],
                [Code],
                [Name],
                [IsDeleted],
                [Created],
                [Modified],
                [CreatedById],
                [ModifiedById],
                [CreatedBy],
                [ModifiedBy],
                [CreatedByFullName],
                [ModifiedByFullName]
            FROM [dbo].[GeneralJournalType]
            WHERE [IsDeleted] = 0 OR [IsDeleted] IS NULL Order By Created DESC";

        public const string QueryGetGeneralJournalTypeById = @"
            SELECT 
                [Id],
                [Code],
                [Name],
                [IsDeleted],
                [Created],
                [Modified],
                [CreatedById],
                [ModifiedById],
                [CreatedBy],
                [ModifiedBy],
                [CreatedByFullName],
                [ModifiedByFullName]
            FROM [dbo].[GeneralJournalType]
            WHERE [Id] = @Id";

        public const string QueryInsertGeneralJournalType = @"
            INSERT INTO [dbo].[GeneralJournalType]
                ([Id],
                 [Code],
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
                 @Code,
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

        public const string QueryUpdateGeneralJournalType = @"
            UPDATE [dbo].[GeneralJournalType]
            SET 
                [Code] = @Code,
                [Name] = @Name,
                [IsDeleted] = @IsDeleted,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName
            WHERE [Id] = @Id";

        public const string QueryDeleteGeneralJournalType = @"
            UPDATE [dbo].[GeneralJournalType]
            SET [IsDeleted] = 1,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName
            WHERE [Id] = @Id";
    }
}
