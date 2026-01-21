namespace IZI.DA.Application.Queries.Queries;

public static class TaskManagementSqlQueries
{
    public const string GetAll = "SELECT * FROM [dbo].[TaskManagements] WHERE IsDeleted = 0 Order By Created DESC";

    public const string GetAllRoot = "SELECT * FROM [dbo].[TaskManagements] WHERE IsDeleted = 0 AND ParentTaskId IS NULL Order By Created DESC";

    public const string GetAllChildTasks = "SELECT * FROM [dbo].[TaskManagements] WHERE IsDeleted = 0 AND ParentTaskId IS NOT NULL Order By Created DESC";

    public const string GetAllChildById = "SELECT * FROM [dbo].[TaskManagements] WHERE IsDeleted = 0 AND ParentTaskId IS NOT NULL AND ParentTaskId = @ParentTaskId Order By Created DESC";

    public const string GetById = "SELECT * FROM [dbo].[TaskManagements] WHERE Id = @Id AND IsDeleted = 0";

    public const string GetTaskByTaskType = "SELECT * FROM [dbo].[TaskManagements] WHERE ItemId = @ItemId AND TaskType = @TaskType AND IsDeleted = 0 AND PercentCompleted <> 100 Order By Created DESC";

    public const string GetChildTasksWithoutWorkflow = "SELECT * FROM [dbo].[TaskManagements] WHERE ItemId = @ItemId AND WorkflowInstanceId IS NULL AND WorkflowStepId IS NULL AND ParentTaskId IS NOT NULL AND IsDeleted = 0 AND PercentCompleted <> 100 Order By Created DESC";

    public const string GetByAppId = "SELECT * FROM [dbo].[TaskManagements] WHERE AppId = @AppId AND ItemId IS NULL AND IsDeleted = 0 Order By Created DESC";

    public const string GetParentTaskByItemId = @"SELECT TOP 1 * FROM [TaskManagements] WHERE ItemId = @ItemId AND IsDeleted = 0 AND WorkflowInstanceId IS NULL AND WorkflowStepId IS NULL ORDER BY Created ASC";

    public const string GetStageByStep = @"SELECT TOP 1 Id FROM TaskManagements WHERE ParentTaskId = @ParentTaskId AND CreatedById = @CreatedById AND IsDeleted = 0 ORDER BY Created ASC;";

    public const string GetRootTaskByItemId = @"SELECT TOP 1 Id FROM TaskManagements WHERE ItemId = @ItemId AND ParentTaskId IS NULL AND IsDeleted = 0 ORDER BY Created";

    public const string GetAllChildrenByIdRoot = @"
                ;WITH TaskCTE AS
                (
                    SELECT *
                    FROM TaskManagements
                    WHERE ParentTaskId = @ParentId AND IsDeleted = 0

                    UNION ALL

                    SELECT t.*
                    FROM TaskManagements t
                    INNER JOIN TaskCTE c ON t.ParentTaskId = c.Id
                    WHERE t.IsDeleted = 0
                )
                SELECT *
                FROM TaskCTE
                ORDER BY Created DESC;
                ";


    public const string GetByIdDocumentInternal = "SELECT * FROM [dbo].[TaskManagements] WHERE DocumentInternalTextId = @DocumentInternalTextId";

    public const string GetChildrenByParentId = @"SELECT * FROM TaskManagements WHERE ParentTaskId = @ParentTaskId AND IsDeleted = 0 ORDER BY Created DESC;";

    public const string QueryInsert = @"
        INSERT INTO [dbo].[TaskManagements] (Id, ParentTaskId, WorkflowInstanceId, WorkflowStepId, Name, ReferenceNumber, ProcessorId, MainAssigneeId, AssignType, DocumentId, DocumentInternalTextId, Type, CriticalLevel, ClassifyId, Content, FromDate, ToDate, Hour, PercentCompleted, IsReportRequest, Status, PlanType, IsSendMail, IsDeleted, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName, AppId, ItemId, TaskType)
        VALUES (@Id, @ParentTaskId, @WorkflowInstanceId, @WorkflowStepId, @Name, @ReferenceNumber, @ProcessorId, @MainAssigneeId, @AssignType, @DocumentId, @DocumentInternalTextId, @Type, @CriticalLevel, @ClassifyId, @Content, @FromDate, @ToDate, @Hour, @PercentCompleted, @IsReportRequest, @Status, @PlanType, @IsSendMail, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName, @AppId, @ItemId, @TaskType)";

    public const string QueryUpdate = @"Update 
                                            [dbo].[TaskManagements] 
                                        Set 
                                            Name = @Name,
                                            Type = @Type,
                                            FromDate = @FromDate,
                                            ToDate = @ToDate,
                                            ClassifyId = @ClassifyId,
                                            MainAssigneeId = @MainAssigneeId,
                                            CriticalLevel = @CriticalLevel,
                                            Content = @Content,
                                            Hour = @Hour,
                                            Status = @Status,
                                            Modified = @Modified, 
                                            ModifiedById = @ModifiedById, 
                                            ModifiedBy = @ModifiedBy,
                                            ModifiedByFullName = @ModifiedByFullName
                                        Where 
                                            Id = @Id";

    public const string QueryUpdateProcessTask = @" Update 
                                                    [dbo].[TaskManagements] 
                                                Set 
                                                    Content = @Content,
                                                    Status = @Status,
                                                    PercentCompleted = @PercentCompleted,   
                                                    Modified = @Modified, 
                                                    ModifiedById = @ModifiedById, 
                                                    ModifiedBy = @ModifiedBy,
                                                    ModifiedByFullName = @ModifiedByFullName
                                                Where 
                                                    Id = @Id";

    public const string QueryUpdateToDate = @"
        Update 
            [dbo].[TaskManagements] 
        Set 
            ToDate = @ToDate,
            Modified = @Modified, 
            ModifiedById = @ModifiedById, 
            ModifiedBy = @ModifiedBy,
            ModifiedByFullName = @ModifiedByFullName
        Where 
            Id = @Id";

    public const string QueryUpdateStatus = @"
        Update 
            [dbo].[TaskManagements] 
        Set 
            Status = @Status,
            PercentCompleted = @PercentCompleted,
            Modified = @Modified, 
            ModifiedById = @ModifiedById, 
            ModifiedBy = @ModifiedBy,
            ModifiedByFullName = @ModifiedByFullName
        Where 
            Id = @Id";
    public const string QueryUpdateScale = @"
        Update 
            [dbo].[TaskManagements] 
        Set 
            Scale = @Scale,
            Modified = @Modified, 
            ModifiedById = @ModifiedById, 
            ModifiedBy = @ModifiedBy,
            ModifiedByFullName = @ModifiedByFullName
        Where 
            Id = @Id";

    public const string QueryDeleteTaskManagement = @"
            UPDATE [dbo].[TaskManagements]
            SET [IsDeleted] = 1
            WHERE [Id] IN @Ids";

    public const string QueryGetParentTaskIdByTaskTypeAndItemId = @"Select Id From [dbo].[TaskManagements] Where TaskType = @TaskType AND ItemId = @ItemId";
}

