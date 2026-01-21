namespace IZI.DA.Application.Queries.Queries
{
    public class MappingColumnQueries
    {
        public const string QueryInsert = @"
            INSERT INTO [dbo].[MappingColumn]
                ([Id],
                 [AppId],
                 [AppFieldId],
                 [CreateDate])
            VALUES
                (@Id,
                 @AppId,
                 @AppFieldId,
                 @CreateDate)";

        public const string QueryUpdate = @"
            UPDATE [dbo].[MappingColumn]
            SET 
                AppId = @AppId,
                AppFieldId = @AppFieldId,
                CreateDate = @CreateDate
            WHERE Id = @Id";

        public const string QueryDelete = @"
            DELETE FROM [dbo].[MappingColumn]
            WHERE AppFieldId IN @Ids";

        public const string QueryGetAll = @"
            SELECT *
            FROM [dbo].[MappingColumn] where AppId = @AppId";

    }
}
