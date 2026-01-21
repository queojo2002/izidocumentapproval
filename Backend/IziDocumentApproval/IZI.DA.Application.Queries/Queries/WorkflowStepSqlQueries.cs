namespace DPD.HR.Application.Queries.Queries;

public static class WorkflowStepSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[WorkflowStep] ORDER BY StepOrder ASC";

    public const string QueryGetByIdWorkflowStep = @"SELECT * FROM [dbo].[WorkflowStep] WHERE Id = @Id";

    public const string QueryGetByIdsWorkflowStep = @"SELECT * FROM [dbo].[WorkflowStep] WHERE Id IN @Ids";

    public const string QueryGetByTemplateIdAndStepOrder = @"SELECT * FROM [dbo].[WorkflowStep] WHERE TemplateId = @TemplateId And StepOrder = @StepOrder";

    public const string QueryGetByTemplateId = @"SELECT * FROM [dbo].[WorkflowStep] WHERE TemplateId = @TemplateId ORDER BY StepOrder ASC";

    public const string QueryGetWorkflowStepByTemplateId = @"SELECT  
                                                            Id AS CurrentStepId,
                                                            StepName AS Action 
                                                            FROM [dbo].[WorkflowStep] WHERE TemplateId = @TemplateId ORDER BY StepOrder ASC";
    public const string QueryInsert = @"
            INSERT INTO [dbo].[WorkflowStep] (
                Id,
                TemplateId,
                UserAssignId,
                RoleAssignId,
                UnitAssignId,
                StepName,
                StepOrder,
                Status,
                DueDays,
                ApproveButton,
                RejectButton,
                RequestEditButton,
                ForwardButton,
                Created,
                Modified,
                CreatedById,
                ModifiedById,
                CreatedBy,
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName,
                DigitalSignature
            )
            VALUES (
                @Id,
                @TemplateId,
                @UserAssignId,
                @RoleAssignId,
                @UnitAssignId,
                @StepName,
                @StepOrder,
                @Status,
                @DueDays,
                @ApproveButton,
                @RejectButton,
                @RequestEditButton,
                @ForwardButton,
                @Created,
                @Modified,
                @CreatedById,
                @ModifiedById,
                @CreatedBy,
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName,
                @DigitalSignature
            )";

    public const string QueryUpdate = @"
            UPDATE [dbo].[WorkflowStep]
            SET
                TemplateId = @TemplateId,
                UserAssignId = @UserAssignId,
                RoleAssignId = @RoleAssignId,
                UnitAssignId = @UnitAssignId,
                StepName = @StepName,
                Status = @Status,
                DigitalSignature = @DigitalSignature,
                DueDays = @DueDays,
                ApproveButton = @ApproveButton,
                RejectButton = @RejectButton,
                RequestEditButton = @RequestEditButton,
                ForwardButton = @ForwardButton,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDelete = @"DELETE FROM [dbo].[WorkflowStep] WHERE Id = @Id";

    public const string QueryDeleteByIds = @"DELETE FROM [dbo].[WorkflowStep] WHERE Id IN @Ids";

    public const string QueryDeleteByTemplateId = @"DELETE FROM [dbo].[WorkflowStep] WHERE TemplateId = @TemplateId";
}