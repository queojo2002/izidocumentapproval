using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Queries.Queries
{
    public class HandlerQueries
    {
        public const string QueryGetAll = @"SELECT * FROM Handler ORDER BY Created DESC";

        public const string QueryGetByToUserId = @"SELECT * FROM Handler Where ToUserId = @ToUserId ORDER BY Created DESC";
        public const string QueryGetByDocumentId = @"SELECT * FROM Handler Where DocumentId = @DocumentId ORDER BY Created DESC";

        public const string QueryInsert = @"
        INSERT INTO Handler
        (
            Id,
            DocumentId,
            FromUserId,
            ToUserId,
            Created,
            Modified,
            CreatedById,
            ModifiedById,
            CreatedBy,
            ModifiedBy,
            CreatedByFullName,
            ModifiedByFullName
        )
        VALUES
        (
            @Id,
            @DocumentId,
            @FromUserId,
            @ToUserId,
            @Created,
            @Modified,
            @CreatedById,
            @ModifiedById,
            @CreatedBy,
            @ModifiedBy,
            @CreatedByFullName,
            @ModifiedByFullName
        )";

        public const string QueryDelete = @"DELETE FROM Handler WHERE DocumentId = @DocumentId";

        public const string QueryIsDuplicate = @"SELECT COUNT(1) FROM Handler WHERE DocumentId = @DocumentId AND FromUserId = @FromUserId AND ToUserId = @ToUserId";

        public const string QueryCheckUserHasReceivedDocumentBefore = @"SELECT COUNT(*) FROM Handler WHERE DocumentId = @DocumentId AND ToUserId = @UserId";
    }
}
