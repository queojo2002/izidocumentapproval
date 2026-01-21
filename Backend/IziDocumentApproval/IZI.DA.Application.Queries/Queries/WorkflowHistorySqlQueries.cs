namespace DPD.HR.Application.Queries.Queries;

public static class WorkflowHistorySqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[WorkflowHistory] ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM [dbo].[WorkflowHistory] WHERE Id = @Id";

    public const string QueryGetAllByIdWorkFlowInstance = @"SELECT * FROM [dbo].[WorkflowHistory] WHERE WorkFlowInstanceId = @WorkFlowInstanceId ORDER BY Created ASC";
    //public const string QueryGetAllStepByIdWorkFlowInstance = @"SELECT * FROM [dbo].[WorkflowHistory] WHERE WorkFlowInstanceId = @WorkFlowInstanceId and CurrentStepId = @CurrentStepId ORDER BY Created ASC";
    public const string QueryGetAllStepByIdWorkFlowInstance = @"
        SELECT 
            b.Id,
            b.UserId,
            b.UserAssignmentId,
            b.Round,
            b.CurrentStepId,
            b.Action,
            a.Modified AS CreatedDate,         -- Lấy từ WorkflowInstances
            b.Created AS ApprovedAt,       -- Lấy từ WorkflowHistory
            b.IsCompleted,
            b.IsTerminated,
            b.IsRequestToChange,
            b.IsAssignment
        FROM [dbo].[WorkflowInstances] a
        JOIN [dbo].[WorkflowHistory] b ON a.Id = b.WorkFlowInstanceId
        WHERE b.WorkFlowInstanceId = @WorkFlowInstanceId
        ORDER BY b.Created ASC;";

    public const string QueryGetAllStepByIdWorkFlowDocumentInstance = @"
        SELECT 
            b.Id,
            b.UserId,
            b.UserAssignmentId,
            b.Round,
            b.CurrentStepId,
            b.Action,
            a.Modified AS CreatedDate,         -- Lấy từ WorkflowInstances
            b.Created AS ApprovedAt,       -- Lấy từ WorkflowHistory
            b.IsCompleted,
            b.IsTerminated,
            b.IsRequestToChange,
            b.IsAssignment
        FROM [dbo].[WorkflowDocumentInstances] a
        JOIN [dbo].[WorkflowDocumentHistory] b ON a.Id = b.WorkFlowInstanceId
        WHERE b.WorkFlowInstanceId = @WorkFlowInstanceId
        ORDER BY b.Created ASC;";

    public const string QueryGetAllByIdsWorkFlowInstance = @"SELECT * FROM [dbo].[WorkflowHistory] WHERE WorkFlowInstanceId IN @WorkFlowInstanceIds ORDER BY Created ASC";


    public const string QueryInsert = @"
            INSERT INTO [dbo].[WorkflowHistory] (
                Id,
                CurrentStepId,
                WorkFlowInstanceId,
                UserAssignmentId,
                UserId,
                AppId,
                Action,
                Note,
                Message,
                Round,
                IsCompleted,
                IsTerminated,
                IsRequestToChange,
                IsAssignment,
                IsSendForward,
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
                @WorkFlowInstanceId,
                @UserAssignmentId,
                @UserId,
                @AppId,
                @Action,
                @Note,
                @Message,
                @Round,
                @IsCompleted,
                @IsTerminated,
                @IsRequestToChange,
                @IsAssignment,
                @IsSendForward,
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
            UPDATE [dbo].[WorkflowHistory]
            SET
                CurrentStepId = @CurrentStepId,
                WorkFlowInstanceId = @WorkFlowInstanceId,
                UserAssignmentId = @UserAssignmentId,
                UserId = @UserId,
                AppId = @AppId,
                Action = @Action,
                Note = @Note,
                Message = @Message,
                Round = @Round,
                IsCompleted = @IsCompleted,
                IsTerminated = @IsTerminated,
                IsRequestToChange = @IsRequestToChange,
                IsAssignment = @IsAssignment,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDelete = @"DELETE FROM [dbo].[WorkflowHistory] WHERE Id = @Id";

    public const string QueryDeleteByInstanceId = @"DELETE FROM [dbo].[WorkflowHistory] WHERE WorkFlowInstanceId = @WorkFlowInstanceId";
}