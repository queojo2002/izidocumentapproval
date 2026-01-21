namespace IZI.DA.Application.Queries.Queries
{
    public class PLMasterDataSqlQueries
    {
        public const string GetAllPLMasterData = @"
            SELECT * 
            FROM [dbo].[PLMasterDatas] WHERE [IsDeleted] = 0 Order By Created DESC";

        public const string QueryInsertPLMasterData = @"
            INSERT INTO [dbo].[PLMasterDatas]
                ([Id],
                 [PLCode],
                 [PLName],
                 [Created],
                [IsDeleted],
                 [Modified],
                 [CreatedById],
                 [ModifiedById],
                 [CreatedBy],
                 [ModifiedBy],
                 [CreatedByFullName],
                 [ModifiedByFullName])
            VALUES
                (@Id,
                 @PLCode,
                 @PLName,
                 @Created,
                @IsDeleted,
                 @Modified,
                 @CreatedById,
                 @ModifiedById,
                 @CreatedBy,
                 @ModifiedBy,
                 @CreatedByFullName,
                 @ModifiedByFullName)";

        public const string QueryUpdatePLMasterData = @"
            UPDATE [dbo].[PLMasterDatas]
            SET 
                [PLCode] = @PLCode,
                [PLName] = @PLName,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName
            WHERE [Id] = @Id";

        public const string QueryDeletePLMasterData = @"
            UPDATE [dbo].[PLMasterDatas]
            SET [IsDeleted] = 1
            WHERE [Id] IN @Ids";

    }
}
