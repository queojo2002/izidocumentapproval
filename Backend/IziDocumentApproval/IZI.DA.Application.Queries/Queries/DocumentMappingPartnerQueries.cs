namespace IZI.DA.Application.Queries.Queries
{
    public class DocumentMappingPartnerQueries
    {
        public const string QueryGetAllDocumentMappingPartner = @"
            SELECT * 
            FROM [dbo].[DocumentMappingPartner]
            ORDER BY CreateDate DESC";

        public const string QueryGetDocumentMappingPartnerById = @"
            SELECT * 
            FROM [dbo].[DocumentMappingPartner]
            WHERE Id = @Id";

        public const string QueryGetByDocumentId = @"
            SELECT * 
            FROM [dbo].[DocumentMappingPartner]
            WHERE IdDocument = @IdDocument";

        public const string QueryInsertDocumentMappingPartner = @"
            INSERT INTO [dbo].[DocumentMappingPartner]
                (Id, IdDocument, IdPartner, CreateDate, CreateById)
            VALUES
                (@Id, @IdDocument, @IdPartner, @CreateDate, @CreateById)";
        public const string Delete = @"
            DELETE FROM [dbo].[DocumentMappingPartner]
            WHERE IdDocument = @IdDocument";
        public const string QueryUpdateDocumentMappingPartner = @"
            UPDATE [dbo].[DocumentMappingPartner]
            SET 
                IdDocument = @IdDocument,
                IdPartner = @IdPartner,
                CreateDate = @CreateDate,
                CreateById = @CreateById
            WHERE Id = @Id";

        public const string QueryDeleteDocumentMappingPartner = @"
            DELETE FROM [dbo].[DocumentMappingPartner]
            WHERE Id IN @Ids";
        public const string QueryGetListDocumentWithPartner = @"
            SELECT 
                c.*
            FROM [dbo].[DocumentsOutgoingText] AS a
            INNER JOIN [dbo].[DocumentMappingPartner] AS b
                ON a.Id = b.IdDocument
            INNER JOIN [dbo].[Partner] AS c
                ON b.IdPartner = c.Id
            Where a.Id = @DocumentId";
    }
}
