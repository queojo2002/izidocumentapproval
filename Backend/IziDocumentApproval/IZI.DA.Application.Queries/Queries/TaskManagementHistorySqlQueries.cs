namespace IZI.DA.Application.Queries.Queries;

public static class TaskManagementHistorySqlQueries
{

    public const string QueryGetByTaskManagementId = @"SELECT * FROM [dbo].[TaskManagementHistories] Where TaskManagementId = @TaskManagementId Order by Created DESC";

    public const string QueryInsertTaskManagementHistory = @" 
        INSERT INTO [dbo].[TaskManagementHistories] 
        (Id, TaskManagementId, Type, Status, ExtendToDate, PercentCompleted, Note, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName) 
        VALUES 
        (@Id, @TaskManagementId, @Type, @Status, @ExtendToDate, @PercentCompleted, @Note, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";
}

