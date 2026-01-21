namespace DPD.HR.Application.Queries.Queries;

public static class WorkflowInstancesSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[WorkflowInstances] ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM [dbo].[WorkflowInstances] WHERE Id = @Id";

    public const string QueryGetByTemplateId = @"SELECT * FROM [dbo].[WorkflowInstances] WHERE TemplateId = @TemplateId ORDER BY Created DESC";

    public const string QueryGetByTemplateIds = @"SELECT * FROM [dbo].[WorkflowInstances] WHERE TemplateId IN @TemplateIds ORDER BY Created DESC";

    public const string QueryGetByItemId = @"SELECT * FROM [dbo].[WorkflowInstances] WHERE ItemId = @ItemId";

    public const string QueryGetByItemIds = @"SELECT * FROM [dbo].[WorkflowInstances] WHERE ItemId IN @ItemIds";

    public const string QueryGetByUserId = @"SELECT * FROM [dbo].[WorkflowInstances] WHERE UserId = @UserId ORDER BY Created DESC";

    public const string QueryInsert = @"
            INSERT INTO [dbo].[WorkflowInstances] (
                Id,
                CurrentStepId,
                TemplateId,
                ItemId,
                UserId,
                AppId,
                InstancesName,
                InstancesCode,
                Message,
                Round,
                IsCompleted,
                IsTerminated,
                IsRequestToChange,
                IsAssignment,
                ApprovalDate,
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
                @CurrentStepId,
                @TemplateId,
                @ItemId,
                @UserId,
                @AppId, 
                @InstancesName,
                @InstancesCode,
                @Message,
                @Round,
                @IsCompleted,
                @IsTerminated,
                @IsRequestToChange,
                @IsAssignment,
                @ApprovalDate,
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
            UPDATE [dbo].[WorkflowInstances]
            SET
                CurrentStepId = @CurrentStepId,
                TemplateId = @TemplateId,
                ItemId = @ItemId,
                UserId = @UserId,
                AppId = @AppId,
                InstancesName = @InstancesName,
                Round = @Round,
                Message = @Message,
                IsCompleted = @IsCompleted,
                IsTerminated = @IsTerminated,
                IsRequestToChange = @IsRequestToChange,
                IsAssignment = @IsAssignment,
                ApprovalDate = @ApprovalDate,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDelete = @"DELETE FROM [dbo].[WorkflowInstances] WHERE Id = @Id";

    public const string QueryDeleteByTemplateId = @"DELETE FROM [dbo].[WorkflowInstances] WHERE TemplateId = @TemplateId";

    public const string QueryDeleteByItemId = @"DELETE FROM [dbo].[WorkflowInstances] WHERE ItemId = @ItemId";
}