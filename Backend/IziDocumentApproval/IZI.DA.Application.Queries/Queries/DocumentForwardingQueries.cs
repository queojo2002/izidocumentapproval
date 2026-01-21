namespace IZI.DA.Application.Queries.Queries;

public class DocumentForwardingQueries
{
    public const string QueryGetAll = @"SELECT * FROM DocumentForwarding ORDER BY Created DESC";

    public const string QueryGetByToUserId = @"SELECT * FROM DocumentForwarding Where ToUserId = @ToUserId ORDER BY Created DESC";
    public const string QueryGetByDocumentId = @"SELECT * FROM DocumentForwarding Where DocumentId = @DocumentId ORDER BY Created DESC";

    public const string QueryInsert = @"
        INSERT INTO DocumentForwarding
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
            ModifiedByFullName,
            Type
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
            @ModifiedByFullName,
            @Type
        )";

    public const string QueryDelete = @"DELETE FROM DocumentForwarding WHERE DocumentId = @DocumentId";

    public const string QueryIsDuplicate = @"SELECT COUNT(1) FROM DocumentForwarding WHERE DocumentId = @DocumentId AND FromUserId = @FromUserId AND ToUserId = @ToUserId";

    public const string QueryCheckUserHasReceivedDocumentBefore = @"SELECT COUNT(*) FROM DocumentForwarding WHERE DocumentId = @DocumentId AND ToUserId = @UserId";

}

