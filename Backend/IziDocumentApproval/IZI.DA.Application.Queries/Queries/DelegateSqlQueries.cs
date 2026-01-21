namespace IZI.DA.Application.Queries.Queries
{
    public class DelegateSqlQueries
    {
        public const string QueryGetAll = @"
            SELECT *
            FROM Delegate";

        public const string QueryGetById = @"
            SELECT *
            FROM Delegate
            WHERE Id = @Id";

        public const string QueryGetByAppId = @"
            SELECT *
            FROM Delegate
            WHERE AppId = @AppId
            ORDER BY Created DESC";

        public const string QueryGetByFromUser = @"
            SELECT *
            FROM Delegate
            WHERE FromUserId = @FromUserId
            ORDER BY FromDate DESC";

        public const string QueryGetByToUser = @"
            SELECT *
            FROM Delegate
            WHERE ToUserId = @ToUserId
            ORDER BY FromDate DESC";

        public const string QueryGetDelegationOk = @"
             SELECT COUNT(1)
        FROM Delegate
        WHERE FromUserId = @FromUserId
          AND ToUserId = @ToUserId
          AND AppId = @AppId 
          AND GETDATE() >= FromDate
  AND GETDATE() < DATEADD(DAY, 1, CAST(ToDate AS DATE))";

        /// <summary>
        /// Lấy ủy quyền đang hiệu lực của 1 user tại thời điểm hiện tại
        /// </summary>
        public const string QueryGetActiveDelegation = @"
            SELECT *
            FROM Delegate
            WHERE
                FromUserId = @FromUserId
                AND @CurrentDate BETWEEN FromDate AND ToDate";

        /// <summary>
        /// Kiểm tra user có đang được ủy quyền hay không
        /// </summary>
        public const string QueryCheckDelegatedUser = @"
            SELECT *
            FROM Delegate
            WHERE
                ToUserId = @ToUserId
                AND @CurrentDate BETWEEN FromDate AND ToDate";

        public const string QueryInsert = @"
            INSERT INTO Delegate
            (
                Id,
                AppId,
                FromUserId,
                ToUserId,
                FromDate,
                ToDate,
                Created,
                CreatedById,
                CreatedBy,
                CreatedByFullName
            )
            VALUES
            (
                @Id,
                @AppId,
                @FromUserId,
                @ToUserId,
                @FromDate,
                @ToDate,
                @Created,
                @CreatedById,
                @CreatedBy,
                @CreatedByFullName
            )";

        public const string QueryUpdate = @"
            UPDATE Delegate
            SET
                AppId = @AppId,
                ToUserId = @ToUserId,
                FromDate = @FromDate,
                ToDate = @ToDate,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

        public const string QueryDeleteById = @"
            DELETE FROM Delegate
            WHERE Id = @Id";
        public const string QueryDeleteByIds = @"
            DELETE FROM [dbo].[Delegate]
            WHERE [Id] IN @Ids";

        public const string QueryCountActiveByFromUser = @"
            SELECT COUNT(1)
            FROM Delegate
            WHERE
                FromUserId = @FromUserId
                AND @CurrentDate BETWEEN FromDate AND ToDate";

    }
}
