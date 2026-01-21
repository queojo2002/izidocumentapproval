namespace IZI.DA.Application.Queries.Queries;

public class AppDataLinkMappingQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[AppDataLinkMapping] ORDER BY CreatedDate DESC";

    public const string QueryGetById = @"SELECT * FROM [dbo].[AppDataLinkMapping] Where Id = @Id ORDER BY CreatedDate DESC";

    public const string QueryGetByAppFieldTargetId = @"SELECT * FROM [dbo].[AppDataLinkMapping] Where AppFieldTargetId = @AppFieldTargetId ORDER BY CreatedDate DESC";

    public const string QueryGetLinkMappingByConfigAndTarget = @"SELECT * FROM [dbo].[AppDataLinkMapping] Where AppDataLinkConfigId = @AppDataLinkConfigId AND AppFieldTargetId = @AppFieldTargetId ORDER BY CreatedDate DESC";

    public const string QueryGetByAppDataLinkConfigId = @"SELECT * FROM [dbo].[AppDataLinkMapping] Where AppDataLinkConfigId = @AppDataLinkConfigId ORDER BY CreatedDate DESC";

    public static string Insert => @"
        INSERT INTO AppDataLinkMapping (
            Id,
            AppDataLinkConfigId,
            AppFieldSourceId,
            AppFieldTargetId,
            ConstantValue,
            CreatedDate,
            CreatedBy,
            UpdatedAt
        ) VALUES (
            @Id,
            @AppDataLinkConfigId,
            @AppFieldSourceId,
            @AppFieldTargetId,
            @ConstantValue,
            @CreatedDate,
            @CreatedBy,
            @UpdatedAt
        );";

    public static string Update => @"
        UPDATE AppDataLinkMapping
        SET 
            AppFieldSourceId = @AppFieldSourceId,
            AppFieldTargetId = @AppFieldTargetId,
            ConstantValue = @ConstantValue,
            UpdatedAt = @UpdatedAt
        WHERE Id = @Id";

    public static string DeleteList => @"DELETE FROM AppDataLinkMapping WHERE Id IN @Ids";

    public static string DeleteListByAppDataLinkConfigId => @"DELETE FROM AppDataLinkMapping WHERE AppDataLinkConfigId IN @Ids";

}

