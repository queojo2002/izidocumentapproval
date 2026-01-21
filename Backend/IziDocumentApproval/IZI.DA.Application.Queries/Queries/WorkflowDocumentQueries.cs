namespace IZI.DA.Application.Queries.Queries;

public class WorkflowDocumentQueries
{
    public const string QueryGetAll = @"SELECT * FROM WorkflowDocument ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM WorkflowDocument WHERE Id = @Id";

    public const string QueryGetByDocumentId = @"SELECT * FROM WorkflowDocument WHERE DocumentId = @DocumentId";
    public const string QueryGetByTemplateId = @"SELECT * FROM WorkflowDocument WHERE TemplateId = @TemplateId";

    public const string QueryGetByDocumentIds = @"SELECT * FROM WorkflowDocument WHERE DocumentId IN @DocumentIds";

    public const string QueryInsert = @"
            INSERT INTO WorkflowDocument
            (
                Id,
                DocumentId,
                TemplateId,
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
                @TemplateId,
                @Created,
                @Modified,
                @CreatedById,
                @ModifiedById,
                @CreatedBy,
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName
            )";

    public const string QueryDeleteById = @"DELETE FROM WorkflowDocument WHERE Id = @Id";

    public const string QueryDeleteByList = @"DELETE FROM WorkflowDocument WHERE Id IN @Ids";

    public const string QueryDeleteByDocumentId = @"DELETE FROM WorkflowDocument WHERE DocumentId = @DocumentId";
}

