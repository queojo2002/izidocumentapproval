namespace IZI.DA.Application.Queries.Queries
{
    public class WorkflowDocumentHistorySqlQueries
    {
        public const string QueryGetAll = @"SELECT * FROM [dbo].[WorkflowDocumentHistory] ORDER BY Created DESC";

        public const string QueryGetById = @"SELECT * FROM [dbo].[WorkflowDocumentHistory] WHERE Id = @Id";

        public const string QueryGetAllByIdWorkFlowInstance = @"SELECT * FROM [dbo].[WorkflowDocumentHistory] WHERE WorkFlowInstanceId = @WorkFlowInstanceId ORDER BY Created ASC";
        //public const string QueryGetAllStepByIdWorkFlowInstance = @"SELECT * FROM [dbo].[WorkflowDocumentHistory] WHERE WorkFlowInstanceId = @WorkFlowInstanceId and CurrentStepId = @CurrentStepId ORDER BY Created ASC";
        public const string QueryGetAllStepByIdWorkFlowInstance = @"
        SELECT 
            b.Id,
            b.UserId,
            b.UserAssignmentId,
            b.Round,
            b.CurrentStepId,
            b.Action,
            a.Modified AS CreatedDate,         -- Lấy từ WorkflowInstances
            b.Created AS ApprovedAt,       -- Lấy từ WorkflowDocumentHistory
            b.IsCompleted,
            b.IsTerminated,
            b.IsRequestToChange,
            b.IsAssignment
        FROM [dbo].[WorkflowInstances] a
        JOIN [dbo].[WorkflowDocumentHistory] b ON a.Id = b.WorkFlowInstanceId
        WHERE b.WorkFlowInstanceId = @WorkFlowInstanceId
        ORDER BY b.Created ASC;";

        public const string QueryGetAllByIdsWorkFlowInstance = @"SELECT * FROM [dbo].[WorkflowDocumentHistory] WHERE WorkFlowInstanceId IN @WorkFlowInstanceIds ORDER BY Created ASC";


        public const string QueryInsert = @"
            INSERT INTO [dbo].[WorkflowDocumentHistory] (
                Id,
                CurrentStepId,
                WorkFlowInstanceId,
                UserAssignmentId,
                UserId,
                TypeDocument,
                Action,
                Note,
                Message,
                Round,
                IsCompleted,
                IsTerminated,
                IsRequestToChange,
                IsAssignment,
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
                @TypeDocument,
                @Action,
                @Note,
                @Message,
                @Round,
                @IsCompleted,
                @IsTerminated,
                @IsRequestToChange,
                @IsAssignment,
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
            UPDATE [dbo].[WorkflowDocumentHistory]
            SET
                CurrentStepId = @CurrentStepId,
                WorkFlowInstanceId = @WorkFlowInstanceId,
                UserAssignmentId = @UserAssignmentId,
                UserId = @UserId,
                TypeDocument = @TypeDocument,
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

        public const string QueryDelete = @"DELETE FROM [dbo].[WorkflowDocumentHistory] WHERE Id = @Id";

        public const string QueryDeleteByInstanceId = @"DELETE FROM [dbo].[WorkflowDocumentHistory] WHERE WorkFlowInstanceId = @WorkFlowInstanceId";
    }
}
