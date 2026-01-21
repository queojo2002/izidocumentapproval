namespace IZI.DA.Application.Queries.Queries;

public static class DocumentTypeSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[DocumentType] ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM [dbo].[DocumentType] WHERE Id = @Id";

    public const string QueryInsert = @"
            INSERT INTO [dbo].[DocumentType] (
                Id,
                Name,
                ShortName,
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
                @ShortName,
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
            UPDATE [dbo].[DocumentType]
            SET
                Name = @Name,
                ShortName = @ShortName,
                Description = @Description,
                Status = @Status,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDelete = @"DELETE FROM [dbo].[DocumentType] WHERE Id = @Id";
    public const string QueryDeleteByIds = @"DELETE FROM [dbo].[DocumentType] WHERE Id IN @Ids";
    public const string IsDeletableQuery = @" 
            SELECT CASE WHEN EXISTS (SELECT 1 FROM DocumentsOutgoingText WHERE DocumentTypeId IN @Ids) 
            THEN 1 WHEN EXISTS (SELECT 1 FROM DocumentsInternalText WHERE DocumentTypeId IN @Ids) 
            THEN 1 WHEN EXISTS (SELECT 1 FROM DocumentsIncomingText WHERE DocumentTypeId IN @Ids) 
            THEN 1 ELSE 0 END AS isDeletable ";
}

