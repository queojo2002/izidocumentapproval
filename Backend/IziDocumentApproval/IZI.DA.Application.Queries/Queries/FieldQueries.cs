namespace IZI.DA.Application.Queries.Queries
{
    public class FieldQueries
    {
        public const string QueryInsertField = @"
            INSERT INTO [dbo].[Field]
                ([Id]
                ,[Name]
                ,[Description]
                ,[Type]
                ,[Status]
                ,[CreatedAt]
                ,[UpdatedAt])
            VALUES
                (@Id, @Name, @Description, @Type, @Status, @CreatedAt, @UpdatedAt)";

        public const string QueryUpdateField = @"
            UPDATE [dbo].[Field]
            SET 
                Name = @Name,
                Description = @Description,
                [Type] = @Type
            WHERE Id = @Id";

        public const string QueryDeleteField = @"
            DELETE FROM [dbo].[Field]
            WHERE Id IN @Ids";

        public const string QueryGetByIdField = @"
            SELECT *
            FROM [dbo].[Field]
            WHERE Id = @Id";

        public const string QueryGetAllFields = @"
            SELECT *
            FROM [dbo].[Field]
            ORDER BY Name ASC";
    }
}
