namespace DPD.HR.Application.Queries.Queries;

public static class WorkflowTemplateSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[WorkflowTemplate] ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM [dbo].[WorkflowTemplate] WHERE Id = @Id";

    public const string QueryGetByCode = @"SELECT * FROM [dbo].[WorkflowTemplate] WHERE WorkflowCode = @WorkflowCode";

    public const string QueryInsert = @"
            INSERT INTO [dbo].[WorkflowTemplate] (
                Id,
                WorkflowName,
                WorkflowCode,
                [Order],
                Status,
                Freedom,
                StartButton,
                FinalButton,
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
                @WorkflowName,
                @WorkflowCode,
                @Order,
                @Status,
                @Freedom,
                @StartButton,
                @FinalButton,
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
            UPDATE [dbo].[WorkflowTemplate]
            SET
                WorkflowName = @WorkflowName,
                WorkflowCode = @WorkflowCode,
                [Order] = @Order,
                Status = @Status,
                StartButton = @StartButton,
                FinalButton = @FinalButton,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDelete = @"DELETE FROM [dbo].[WorkflowTemplate] WHERE Id = @Id";
}