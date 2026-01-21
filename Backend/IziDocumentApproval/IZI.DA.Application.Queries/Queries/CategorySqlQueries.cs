namespace IZI.DA.Application.Queries.Queries
{
    public static class CategorySqlQueries
    {
        public const string QueryGetAllCategory = @"
            SELECT * FROM Category
            WHERE (@searchTerm IS NULL OR CategoryName LIKE '%' + @searchTerm + '%')
            Order By CreatedAt DESC";

        public const string QueryGetCategoryById = @"
            SELECT * FROM Category WHERE Id = @Id";

        public const string QueryActiveListCategory = @"
            Update 
                [dbo].[Category]
            SET 
                Status = 1, UpdatedAt = @UpdatedAt
            WHERE Id IN @Ids";

        public const string QueryGetByIdCategory = @"
            SELECT *
            FROM [dbo].[Category]
            WHERE Id = @Id";

        public const string checkTableQuery = @"
                SELECT COUNT(*) 
                FROM INFORMATION_SCHEMA.TABLES 
                WHERE TABLE_NAME = @TableName";

        public const string QueryInsertCategory = @"
            INSERT INTO Category (Id, CategoryCode, CategoryName, Description, Status, CreatedBy, CreatedAt, UpdatedAt)
            VALUES (@Id, @CategoryCode, @CategoryName, @Description, @Status, @CreatedBy, @CreatedAt, @UpdatedAt)";

        public const string QueryUpdateCategory = @"
            UPDATE Category
            SET CategoryCode = @CategoryCode,
                CategoryName = @CategoryName,
                Description = @Description,
                Status = @Status,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id";

        public const string QueryDeleteCategory = @"
            DELETE FROM Category WHERE Id IN @Ids";
    }
}
