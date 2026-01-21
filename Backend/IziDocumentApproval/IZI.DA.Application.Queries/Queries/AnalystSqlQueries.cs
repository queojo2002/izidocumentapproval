namespace IZI.DA.Application.Queries.Queries;

public static class AnalystSqlQueries
{
    public static string GetAllAnalyst => @"
        SELECT 
            *
        FROM Analyst";

    public static string GetAnalystById => @"
        SELECT 
            *
        FROM Analyst
        WHERE Id = @Id";

    public static string GetAnalystByAppId => @"SELECT  * FROM Analyst WHERE AppId = @AppId";

    public static string InsertAnalyst => @"
        INSERT INTO Analyst (
            Id,
            AppId,
            AnalystName,
            AnalystCode,
            Type,
            Status,
            Description,
            CreatedBy,
            UpdatedBy,
            CreatedDate,
            UpdatedAt
        ) VALUES (
            @Id,
            @AppId,
            @AnalystName,
            @AnalystCode,
            @Type,
            @Status,
            @Description,   
            @CreatedBy,
            @UpdatedBy,
            @CreatedDate,
            @UpdatedAt
        );";

    public static string UpdateAnalyst => @"
        UPDATE Analyst
        SET 
            AppId = @AppId,
            AnalystName = @AnalystName,
            AnalystCode = @AnalystCode,
            Description = @Description, 
            Type = @Type,
            Status = @Status,
            UpdatedBy = @UpdatedBy,
            UpdatedAt = @UpdatedAt
        WHERE Id = @Id";

    public static string DeleteAnalyst => @"
        DELETE FROM Analyst
        WHERE Id = @Id";

    public static string QueryGetMenuAnalystByAnalystId = @"Select * FROM MenuAnalyst Where AnalystId IN @Ids";

    public static string DeleteAnalystByAppIds => @"
        DELETE FROM Analyst
        WHERE AppId IN @AppIds";

    public static string DeleteListAnalyst => @"DELETE FROM Analyst WHERE Id IN @Ids";


}