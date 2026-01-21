using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Queries.Queries
{
    public class AppForwardingQueries
    {

        public const string QueryGetAll = @"SELECT * FROM AppForwarding ORDER BY Created DESC";
        public const string QueryGetById = @"SELECT * FROM AppForwarding WHERE Id = @Id ORDER BY Created DESC";

        public const string QueryGetByToUserId = @"SELECT * FROM AppForwarding WHERE ToUserId = @ToUserId ORDER BY Created DESC";

        public const string QueryGetByAppId = @"SELECT * FROM AppForwarding WHERE AppId = @AppId AND IdTableNew = @IdTableNew ORDER BY Created DESC";

        public const string QueryInsert = @"
            INSERT INTO AppForwarding
            (
                Id,
                AppId,
                FromUserId,
                ToUserId,
                Created,
                Modified,
                CreatedById,
                ModifiedById,
                CreatedBy,
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName,
                Type,
                IdTableNew
            )
            VALUES
            (
                @Id,
                @AppId,
                @FromUserId,
                @ToUserId,
                @Created,
                @Modified,
                @CreatedById,
                @ModifiedById,
                @CreatedBy,
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName,
                @Type,
                @IdTableNew
            )";

        public const string QueryDeleteByAppId = @"DELETE FROM AppForwarding WHERE AppId = @AppId";
        public const string QueryDelete = @"DELETE FROM AppForwarding WHERE Id = @Id";

        public const string QueryIsDuplicate = @"SELECT COUNT(1) FROM AppForwarding WHERE AppId = @AppId AND FromUserId = @FromUserId AND ToUserId = @ToUserId";

        public const string QueryCheckUserHasReceivedAppBefore = @"SELECT COUNT(*) FROM AppForwarding WHERE AppId = @AppId AND ToUserId = @UserId";
        public const string QueryCheckUser = @"SELECT COUNT(*) FROM AppForwarding WHERE IdTableNew = @IdTableNew AND ToUserId = @UserId";
    }
}
