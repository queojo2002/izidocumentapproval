namespace IZI.DA.Application.Queries.Queries;

public class UrgencyLevelSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[UrgencyLevel] ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM [dbo].[UrgencyLevel] WHERE Id = @Id";

    public const string QueryInsert = @"
            INSERT INTO [dbo].[UrgencyLevel] (
                Id,
                Name,
                Code,
                Description,
                Status,
                Created,
                Modified,
                CreatedById,
                ModifiedById,
                CreatedBy,
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName
            )
            VALUES (
                @Id,
                @Name,
                @Code,
                @Description,
                @Status,
                @Created,
                @Modified,
                @CreatedById,
                @ModifiedById,
                @CreatedBy,
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName
            )";

    public const string QueryUpdate = @"
            UPDATE [dbo].[UrgencyLevel]
            SET
                Name = @Name,
                Code = @Code,
                Description = @Description,
                Status = @Status,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDelete = @"DELETE FROM [dbo].[UrgencyLevel] WHERE Id = @Id";

    public const string QueryDeleteByIds = @"DELETE FROM [dbo].[UrgencyLevel] WHERE Id IN @Ids";

    public const string IsDeletableQuery = @" 
            SELECT CASE WHEN EXISTS (SELECT 1 FROM DocumentsOutgoingText WHERE UrgencyLevelId IN @Ids) 
            THEN 1 WHEN EXISTS (SELECT 1 FROM DocumentsInternalText WHERE UrgencyLevelId IN @Ids) 
            THEN 1 WHEN EXISTS (SELECT 1 FROM DocumentsIncomingText WHERE UrgencyLevelId IN @Ids) 
            THEN 1 ELSE 0 END AS isDeletable ";
}

