namespace IZI.DA.Application.Queries.Queries;

public class WorkflowAppSqlQueries
{
    public const string QueryGetAllWorkflowApp = @"SELECT * FROM WorkflowApp WHERE (@searchTerm IS NULL OR WorkflowAppName LIKE '%' + @searchTerm + '%')";

    public const string QueryGetWorkflowAppById = @"SELECT * FROM WorkflowApp WHERE Id = @Id";

    public const string QueryGetAppId = @"SELECT * FROM WorkflowApp WHERE AppId = @AppId";

    public const string QueryGetWorkflowAppByTemplateId = @"SELECT * FROM WorkflowApp WHERE TemplateId = @TemplateId";

    public const string QueryActiveListWorkflowApp = @"
            Update 
                [dbo].[WorkflowApp]
            SET 
                Status = 1, UpdatedAt = @UpdatedAt
            WHERE Id IN @Ids";

    public const string QueryInsertWorkflowApp = @"
            INSERT INTO WorkflowApp (Id,AppId, TemplateId, CreatedBy, CreatedAt, UpdatedAt,IsSignature)
            VALUES (@Id, @AppId, @TemplateId, @CreatedBy, @CreatedAt, @UpdatedAt,@IsSignature)";

    public const string QueryDeleteWorkflowApp = @"DELETE FROM WorkflowApp WHERE AppId = @AppId";

    public const string QueryWorkflowStep = @"
                                    SELECT 
                                        ws.*
                                    FROM 
                                        WorkflowStep AS ws
                                        INNER JOIN WorkflowInstances AS wi 
                                            ON wi.TemplateId = ws.TemplateId 
                                           AND wi.Id = @IdWorkflowInstance
                                    ORDER BY 
                                        ws.[Order]
                                    OFFSET 
                                        (@CurrentStep - 1) ROWS
                                    FETCH NEXT 
                                        1 ROWS ONLY;";


}

