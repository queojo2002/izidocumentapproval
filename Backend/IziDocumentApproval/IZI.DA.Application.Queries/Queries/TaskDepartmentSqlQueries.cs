namespace IZI.DA.Application.Queries.Queries;

public static class TaskDepartmentSqlQueries
{
    public const string GetAll = "SELECT * FROM [dbo].[TaskDepartmentMappings]";

    public const string GetById = "SELECT * FROM [dbo].[TaskDepartmentMappings] WHERE Id = @Id";

    public const string GetByUserId = "SELECT * FROM [dbo].[TaskDepartmentMappings] WHERE UserId = @UserId";

    public const string GetByTaskManagementId = "SELECT * FROM [dbo].[TaskDepartmentMappings] WHERE TaskManagementId = @TaskManagementId";

    public const string QueryInsert = @"
        INSERT INTO [dbo].[TaskDepartmentMappings] (Id, UserId, DepartmentId, TaskManagementId, IsProcessed, IsCoordinated, IsViewed, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName)
        VALUES (@Id, @UserId, @DepartmentId, @TaskManagementId, @IsProcessed, @IsCoordinated, @IsViewed, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

    public const string QueryDelete = @"DELETE FROM [dbo].[TaskDepartmentMappings] Where Id = @Id";
}

