namespace IZI.DA.Application.Queries.Queries
{
    public class KHMasterDataSqlQueries
    {
        public const string GetAllKhMasterData = @"
            SELECT *
            FROM [dbo].[KhMasterDatas]
            WHERE [IsDeleted] = 0 Order By Created DESC";

        public const string QueryGetById = @"SELECT * FROM [dbo].[KhMasterDatas] WHERE [Id] = @Id AND ([IsDeleted] = 0 OR [IsDeleted] IS NULL)";

        public const string QueryInsertKhMasterData = @"
                INSERT INTO [dbo].[KhMasterDatas]
                    ([Id],
                     [PLId],
                     [Code],
                     [Name],
                     [Description],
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
                     @PLId,
                     @Code,
                     @Name,
                     @Description,
                        @IsDeleted,
                     @Created,
                     @Modified,
                     @CreatedById,
                     @ModifiedById,
                     @CreatedBy,
                     @ModifiedBy,
                     @CreatedByFullName,
                     @ModifiedByFullName)";


        public const string QueryUpdateKhMasterData = @"
                UPDATE [dbo].[KhMasterDatas]
                SET 
                    [PLId] = @PLId,
                    [Code] = @Code,
                    [Name] = @Name,
                    [Modified] = @Modified,
                    [ModifiedByFullName] = @ModifiedByFullName
                WHERE [Id] = @Id";

        public const string QueryUpdateKhMasterDataCustom = @"
                UPDATE [dbo].[KhMasterDatas]
                SET 
                    [Name] = @Name,
                    [Modified] = @Modified,
                    [ModifiedByFullName] = @ModifiedByFullName
                WHERE [Id] = @Id";


        public const string QueryHardDeleteKhMasterData = @"
                UPDATE [dbo].[KhMasterDatas]
            SET [IsDeleted] = 1
            WHERE [Id] IN @Ids";

        public const string QueryCheckGeneralJournals = @"
                SELECT *
                FROM [dbo].[GeneralJournals] 
                WHERE [KhId] = @KhId AND ([IsDeleted] = 0 OR [IsDeleted] IS NULL)";

        public const string QueryCheckGeneralJournalDetails = @"
                SELECT *
                FROM [dbo].[GeneralJournalDetails] 
                WHERE [KhId] = @KhId AND ([IsDeleted] = 0 OR [IsDeleted] IS NULL)";

        public const string QueryCheckBusinessPlanTemplateDetails = @"
                SELECT *
                FROM [dbo].[BusinessPlanTemplateDetails] 
                WHERE [KhId] = @KhId";


    }
}
