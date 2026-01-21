namespace IZI.DA.Application.Queries.Queries
{
    public class WorkflowDocumentInstancesSqlQueries
    {
        public const string QueryGetAll = @"SELECT * FROM [dbo].[WorkflowDocumentInstances] ORDER BY Created DESC";

        public const string QueryGetById = @"SELECT * FROM [dbo].[WorkflowDocumentInstances] WHERE Id = @Id";

        public const string QueryGetByTemplateId = @"SELECT * FROM [dbo].[WorkflowDocumentInstances] WHERE TemplateId = @TemplateId ORDER BY Created DESC";

        public const string QueryGetByTemplateIds = @"SELECT * FROM [dbo].[WorkflowDocumentInstances] WHERE TemplateId IN @TemplateIds ORDER BY Created DESC";

        public const string QueryGetByItemId = @"SELECT * FROM [dbo].[WorkflowDocumentInstances] WHERE ItemId = @ItemId";

        public const string QueryGetByItemIds = @"SELECT * FROM [dbo].[WorkflowDocumentInstances] WHERE ItemId IN @ItemIds";

        public const string QueryGetByUserId = @"SELECT * FROM [dbo].[WorkflowDocumentInstances] WHERE UserId = @UserId ORDER BY Created DESC";

        public const string QueryInsert = @"
            INSERT INTO [dbo].[WorkflowDocumentInstances] (
                Id,
                CurrentStepId,
                TemplateId,
                ItemId,
                UserId,
                TypeDocument,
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
                @TypeDocument, 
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
            UPDATE [dbo].[WorkflowDocumentInstances]
            SET
                CurrentStepId = @CurrentStepId,
                TemplateId = @TemplateId,
                ItemId = @ItemId,
                UserId = @UserId,
                TypeDocument = @TypeDocument,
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

        public const string QueryDelete = @"DELETE FROM [dbo].[WorkflowDocumentInstances] WHERE Id = @Id";

        public const string QueryDeleteByTemplateId = @"DELETE FROM [dbo].[WorkflowDocumentInstances] WHERE TemplateId = @TemplateId";

        public const string QueryDeleteByItemId = @"DELETE FROM [dbo].[WorkflowDocumentInstances] WHERE ItemId = @ItemId";
    }
}
