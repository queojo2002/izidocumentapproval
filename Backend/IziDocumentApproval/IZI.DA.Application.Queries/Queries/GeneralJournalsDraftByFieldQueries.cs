namespace IZI.DA.Application.Queries.Queries
{
    public class GeneralJournalsDraftByFieldQueries
    {
        public const string QueryInsert = @"
            INSERT INTO [dbo].[GeneralJournalsDraftByField]
                ([Id],
                 [GeneralJournalsDraftFieldCode],
                 [GeneralJournalsDraftName],
                 [Type])
            VALUES
                (@Id,
                 @GeneralJournalsDraftFieldCode,
                 @GeneralJournalsDraftName,
                 @Type)";

        public const string QueryUpdate = @"
            UPDATE [dbo].[GeneralJournalsDraftByField]
            SET 
                GeneralJournalsDraftFieldCode = @GeneralJournalsDraftFieldCode,
                GeneralJournalsDraftName = @GeneralJournalsDraftName,
                Type = @Type
            WHERE Id = @Id";

        public const string QueryDelete = @"
            DELETE FROM [dbo].[GeneralJournalsDraftByField]
            WHERE Id IN @Ids";

        public const string QueryGetAll = @"
            SELECT *
            FROM [dbo].[GeneralJournalsDraftByField]";
    }
}
