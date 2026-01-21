namespace IZI.DA.Application.Queries.Queries;

public static class TaskExtendSqlQueries
{
    public const string GetTaskExtendById = @"
        SELECT * FROM TaskExtends
        WHERE Id = @Id
    ";
    public const string GetUncompletedTaskExtendByTaskManagementId = @"
        SELECT * FROM TaskExtends
        WHERE TaskManagementId = @TaskManagementId AND IsCompleted = 0
    ";
    public const string GetUnapprovedTaskExtendByTaskManagementId = @"
        SELECT * FROM TaskExtends
        WHERE TaskManagementId = @TaskManagementId AND IsApproved = 0
    ";
    public const string GetTaskExtendByTaskManagementIds = @"
        SELECT * FROM TaskExtends
        WHERE TaskManagementId IN @TaskManagementIds
    ";
    public const string GetTaskExtendByTaskManagementId = @"
        SELECT * FROM TaskExtends
        WHERE TaskManagementId = @TaskManagementId
        Order By Created DESC
    ";

    public const string GetAllTaskExtends = @"
        SELECT * FROM TaskExtends
    ";

    public const string InsertTaskExtend = @"
        INSERT INTO TaskExtends (Id, TaskManagementId, ToDate, Note, NumberOfDaysIncurred, AssignToUserId, ApproverExtendToDate, ApproverNote, IsApproved, IsCompleted, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName)
        VALUES (@Id, @TaskManagementId, @ToDate, @Note, @NumberOfDaysIncurred, @AssignToUserId, @ApproverExtendToDate, @ApproverNote, @IsApproved, @IsCompleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)
    ";

    public const string QueryUpdateTaskExtend = @"
        UPDATE TaskExtends
        SET
            ApproverExtendToDate = @ApproverExtendToDate,
            ApproverNote = @ApproverNote,
            IsApproved = @IsApproved,
            IsCompleted = @IsCompleted,
            Modified = @Modified, 
            ModifiedById = @ModifiedById, 
            ModifiedBy = @ModifiedBy,
            ModifiedByFullName = @ModifiedByFullName
        WHERE Id = @Id";
}

