namespace IZI.DA.Application.Queries.Queries
{
    public class FieldOptionQueries
    {
        public const string QueryInsertFieldOption = @"
        INSERT INTO [dbo].[FieldOptions]
            ([Id]
            ,[AppFieldId]
            ,[Label]
            ,[Value]
            ,[SortOrder]
            ,[UpdatedAt]
            ,[CreatedAt])
        VALUES
            (@Id, @AppFieldId, @Label, @Value, @SortOrder, @UpdatedAt, @CreatedAt)";

        public const string QueryUpdateFieldOption = @"
        UPDATE [dbo].[FieldOptions]
        SET AppFieldId = @AppFieldId,
            Label = @Label,
            Value = @Value,
            SortOrder = @SortOrder,
            UpdatedAt = @UpdatedAt
        WHERE Id = @Id";

        public const string QueryDeleteFieldOption = @"
        DELETE FROM [dbo].[FieldOptions]
        WHERE AppFieldId IN @AppFieldId";

        public const string QueryDeleteFieldOptionOne = @"
        DELETE FROM [dbo].[FieldOptions]
        WHERE AppFieldId = @AppFieldId";

        public const string QueryGetByIdFieldOption = @"
        SELECT *
        FROM [dbo].[FieldOptions]
        WHERE Id = @Id";
        public const string QueryGetListAll = @"
        SELECT *
        FROM [dbo].[FieldOptions]";

        public const string QueryGetAllFieldOptions = @"
        SELECT *
        FROM [dbo].[FieldOptions]
        ORDER BY SortOrder ASC";

        public const string QueryGetFieldOptionsByAppFieldId = @"
        SELECT Id, AppFieldId, Label, Value, SortOrder, UpdatedAt, CreatedAt
        FROM [dbo].[FieldOptions]
        WHERE AppFieldId = @AppFieldId
        ORDER BY SortOrder ASC";

        public const string QueryGetFieldOptionsByFieldId = @"
        SELECT Id, AppFieldId, Label, Value, SortOrder, UpdatedAt, CreatedAt
        FROM [dbo].[FieldOptions]
        WHERE FieldId = @FieldId
        ORDER BY SortOrder ASC";


    }
}
