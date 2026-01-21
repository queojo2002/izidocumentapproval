namespace IZI.DA.Application.Queries.Queries;

public static class AppDataLinkConfigQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[AppDataLinkConfig] ORDER BY CreatedDate DESC";

    public const string QueryGetById = @"SELECT * FROM [dbo].[AppDataLinkConfig] Where Id = @Id ORDER BY CreatedDate DESC";

    public const string QueryGetBySourceAppId = @"SELECT * FROM [dbo].[AppDataLinkConfig] Where SourceAppId = @SourceAppId ORDER BY CreatedDate DESC";

    public const string QueryGetByTargetAppId = @"SELECT * FROM [dbo].[AppDataLinkConfig] Where TargetAppId = @TargetAppId ORDER BY CreatedDate DESC";

    public const string QueryCheckDupInsert = @"SELECT * FROM [dbo].[AppDataLinkConfig] Where SourceAppId = @SourceAppId And TargetAppId = @TargetAppId ORDER BY CreatedDate DESC";

    public const string QueryCheckDupUpdate = @"SELECT * FROM [dbo].[AppDataLinkConfig] Where SourceAppId = @SourceAppId And TargetAppId = @TargetAppId And Id <> @Id ORDER BY CreatedDate DESC";

    public static string Insert => @"
        INSERT INTO AppDataLinkConfig (
            Id,
            SourceAppId,
            TargetAppId,
            CreatedDate,
            CreatedBy,
            UpdatedAt
        ) VALUES (
            @Id,
            @SourceAppId,
            @TargetAppId,
            @CreatedDate,
            @CreatedBy,
            @UpdatedAt
        );";

    public static string Update => @"
        UPDATE AppDataLinkConfig
        SET 
            SourceAppId = @SourceAppId,
            TargetAppId = @TargetAppId,
            UpdatedAt = @UpdatedAt
        WHERE Id = @Id";

    public static string DeleteByAppDataLinkConfigIdAndAppFieldTargetId = @"DELETE FROM AppDataLinkMapping WHERE AppDataLinkConfigId = @AppDataLinkConfigId And AppFieldTargetId = @AppFieldTargetId";

    public static string DeleteList => @"DELETE FROM AppDataLinkConfig WHERE Id IN @Ids";
    public static string DeleteListBySourceAppId => @"
    DELETE FROM AppDataLinkMapping
    WHERE AppDataLinkConfigId IN (
        SELECT Id FROM AppDataLinkConfig WHERE SourceAppId IN @Ids
    );

    DELETE FROM AppDataLinkConfig
    WHERE SourceAppId IN @Ids;
";


}

