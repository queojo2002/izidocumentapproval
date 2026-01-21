namespace IZI.DA.Application.Queries.Queries
{
    public class GeneralJournalsDraftMappingQueries
    {
        public const string QueryInsert = @"
            INSERT INTO [dbo].[GeneralJournalsDraftMapping]
                ([Id],
                 [AppId],
                 [AppFieldId],
                 [AppFiledKey],
                 [GeneralJournalsDraftByFieldCode],
                 [CreateDate],
                 [CreateUpdate],
                 [GeneralJournalsDraftByFieldId])
            VALUES
                (@Id,
                 @AppId,
                 @AppFieldId,
                 @AppFiledKey,
                 @GeneralJournalsDraftByFieldCode,
                 @CreateDate,
                 @CreateUpdate,
                 @GeneralJournalsDraftByFieldId)";

        public const string QueryUpdate = @"
            UPDATE [dbo].[GeneralJournalsDraftMapping]
            SET 
                AppId = @AppId,
                AppFieldId = @AppFieldId,
                AppFiledKey = @AppFiledKey,
                GeneralJournalsDraftByFieldCode = @GeneralJournalsDraftByFieldCode,
                CreateDate = @CreateDate,
                CreateUpdate = @CreateUpdate,
                GeneralJournalsDraftByFieldId = @GeneralJournalsDraftByFieldId
            WHERE Id = @Id";

        public const string QueryDelete = @"
            DELETE FROM [dbo].[GeneralJournalsDraftMapping]
            WHERE Id IN @Ids";

        public const string QueryGetAll = @"
            SELECT *
            FROM [dbo].[GeneralJournalsDraftMapping]";
        public const string QueryGetLinkMappingByGeneralJournalsDraft = @"SELECT * FROM [dbo].[GeneralJournalsDraftMapping] Where AppId = @AppDataLinkConfigId AND AppFieldId = @AppFieldTargetId ORDER BY CreateDate DESC";
        public const string QueryGetByIdGeneralJournalsDraftMapping = @"
            SELECT *
            FROM [dbo].[GeneralJournalsDraftMapping]
            WHERE Id = @Id";
        public const string QueryGetGeneralJournalsDraftMappingByAppId = @"
            SELECT *
            FROM [dbo].[GeneralJournalsDraftMapping]
            WHERE AppId = @AppId";
    }
}
