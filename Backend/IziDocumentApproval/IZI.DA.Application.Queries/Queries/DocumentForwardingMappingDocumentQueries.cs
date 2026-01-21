using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Queries.Queries
{
    public class DocumentForwardingMappingDocumentQueries
    {
        public const string QueryGetAll = @"
            SELECT *
            FROM [dbo].[DocumentForwardingMappingDocument]
            ORDER BY CreateDate DESC";

        public const string QueryGetById = @"
            SELECT *
            FROM [dbo].[DocumentForwardingMappingDocument]
            WHERE Id = @Id";

        public const string QueryGetByDocumentId = @"
            SELECT *
            FROM [dbo].[DocumentForwardingMappingDocument]
            WHERE IdDocument = @IdDocument";

        public const string QueryInsert = @"
            INSERT INTO [dbo].[DocumentForwardingMappingDocument]
                (Id, IdDocument, IdDocumentForwarding, CreateDate, CreateById)
            VALUES
                (@Id, @IdDocument, @IdDocumentForwarding, @CreateDate, @CreateById)";

        public const string QueryUpdate = @"
            UPDATE [dbo].[DocumentForwardingMappingDocument]
            SET 
                IdDocument = @IdDocument,
                IdDocumentForwarding = @IdDocumentForwarding,
                CreateDate = @CreateDate,
                CreateById = @CreateById
            WHERE Id = @Id";

        public const string QueryDelete = @"
            DELETE FROM [dbo].[DocumentForwardingMappingDocument]
            WHERE Id IN @Ids";
    }
}
