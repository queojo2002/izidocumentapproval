namespace IZI.DA.Application.Queries.Queries
{
    public static class LinkDocumentSqlQueries
    {
        public const string QueryGetAllLinkDocument = @"
            SELECT *
            FROM [dbo].[LinkDocument]
            ORDER BY CreatedDate DESC";

        public const string QueryGetLinkDocumentByIdDocument = @"
            SELECT *
            FROM [dbo].[LinkDocument]
            WHERE DocumentId = @DocumentId";

        public const string QueryInsertLinkDocument = @"
            INSERT INTO [dbo].[LinkDocument] (Id, DocumentId, ReferenceDocumentIds, CreatedDate)
            VALUES (@Id, @DocumentId, @ReferenceDocumentIds, @CreatedDate)";

        public const string QueryUpdateLinkDocument = @"
            UPDATE [dbo].[LinkDocument]
            SET DocumentId = @DocumentId,
                ReferenceDocumentIds = @ReferenceDocumentIds,
                CreatedDate = @CreatedDate
            WHERE Id = @Id";

        public const string QueryDeleteLinkDocument = @"
            DELETE FROM [dbo].[LinkDocument]
            WHERE Id IN @Ids";

        public const string CheckTableQuery = @"
            SELECT COUNT(*) 
            FROM INFORMATION_SCHEMA.TABLES 
            WHERE TABLE_NAME = @TableName";
    }
}
