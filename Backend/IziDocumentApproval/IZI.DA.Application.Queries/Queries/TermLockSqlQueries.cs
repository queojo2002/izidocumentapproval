namespace IZI.DA.Application.Queries.Queries
{
    public class TermLockSqlQueries
    {
        public const string GetAllTermLocks = @"
            SELECT * 
            FROM [dbo].[TermLock]
            WHERE [IsDeleted] = 0
            ORDER BY [Created] DESC";

        public const string QueryGetTermLockById = @"
            SELECT * 
            FROM [dbo].[TermLock]
            WHERE [Id] = @Id AND [IsDeleted] = 0";

        public const string QueryInsertTermLock = @"
            INSERT INTO [dbo].[TermLock]
                ([Id],
                 [Name],
                 [Description],
                 [FromDate],
                 [ToDate],
                 [Fillter],
                 [IsLock],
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
                 @Name,
                 @Description,
                 @FromDate,
                 @ToDate,
                 @Fillter,
                 @IsLock,
                 @IsDeleted,
                 @Created,
                 @Modified,
                 @CreatedById,
                 @ModifiedById,
                 @CreatedBy,
                 @ModifiedBy,
                 @CreatedByFullName,
                 @ModifiedByFullName)";

        public const string QueryUpdateTermLock = @"
            UPDATE [dbo].[TermLock]
            SET 
                [Name] = @Name,
                [Description] = @Description,
                [FromDate] = @FromDate,
                [ToDate] = @ToDate,
                [Fillter] = @Fillter,
                [IsLock] = @IsLock,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName
            WHERE [Id] = @Id AND [IsDeleted] = 0";

        public const string QueryDeleteTermLock = @"
            UPDATE [dbo].[TermLock]
            SET [IsDeleted] = 1
            WHERE [Id] IN @Ids";
    }
}
