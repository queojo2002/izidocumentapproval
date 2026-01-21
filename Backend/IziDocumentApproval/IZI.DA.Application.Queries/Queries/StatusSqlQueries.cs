namespace IZI.DA.Application.Queries.Queries
{
    public class StatusSqlQueries
    {
        public const string GetAllStatus = @"
            SELECT * 
            FROM [dbo].[Status] WHERE [IsDeleted] = 0 Order By Created DESC";

        public const string QueryInsertStatus = @"
            INSERT INTO [dbo].[Status]
                ([Id],
                 [Code],
                 [Name],
                 [IsDefault],
                 [IsWorkflow],
                 [Type],
                 [IsActive],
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
                 @IsDefault,
                 @IsWorkflow,
                 @Type,
                 @IsActive,
                @IsDeleted,
                 @Created,
                 @Modified,
                 @CreatedById,
                 @ModifiedById,
                 @CreatedBy,
                 @ModifiedBy,
                 @CreatedByFullName,
                 @ModifiedByFullName)";

        public const string QueryUpdateStatus = @"
            UPDATE [dbo].[Status]
            SET 
                [Code] = @Code,
                [Name] = @Name,
                [IsDefault] = @IsDefault,
                [IsWorkflow] = @IsWorkflow,
                [Type] = @Type,
                [IsActive] = @IsActive,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName
            WHERE [Id] = @Id";

        public const string QueryDeleteStatus = @"
            UPDATE [dbo].[Status]
            SET [IsDeleted] = 1
            WHERE [Id] IN @Ids";
    }
}
