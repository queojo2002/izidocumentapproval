namespace IZI.DA.Application.Queries.Queries
{
    public class ObjectMasterSqlQueries
    {
        public const string GetAllObjectMasters = @"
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
            FROM [dbo].[ObjectMaster]
            WHERE [IsDeleted] = 0 OR [IsDeleted] IS NULL Order By Created DESC";

        public const string QueryGetObjectMasterById = @"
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
            FROM [dbo].[ObjectMaster]
            WHERE [Id] = @Id AND ([IsDeleted] = 0 OR [IsDeleted] IS NULL)";

        public const string QueryInsertObjectMaster = @"
            INSERT INTO [dbo].[ObjectMaster]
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

        public const string QueryUpdateObjectMaster = @"
            UPDATE [dbo].[ObjectMaster]
            SET 
                [Code] = @Code,
                [Name] = @Name,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName
            WHERE [Id] = @Id";

        // Delete mềm = Update IsDeleted = 1
        public const string QueryDeleteObjectMaster = @"
            UPDATE [dbo].[ObjectMaster]
            SET [IsDeleted] = 1
            WHERE [Id] IN @Ids";
    }
}
