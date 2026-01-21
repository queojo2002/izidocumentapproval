namespace IZI.DA.Application.Queries.Queries
{
    public static class CategoryItemSqlQueries
    {
        public const string QueryGetAll = @"SELECT * FROM CategoryItem";

        public const string QueryGetById = @"SELECT * FROM CategoryItem WHERE Id = @Id";

        public const string QueryGetByCategoryId = @"SELECT * FROM CategoryItem WHERE CategoryId = @CategoryId";

        public const string QueryInsert = @"INSERT INTO CategoryItem (Id, CategoryId, Code, Name, Value, CreatedAt, UpdatedAt) 
                                            VALUES (@Id, @CategoryId, @Code, @Name, @Value, @CreatedAt, @UpdatedAt)";

        public const string QueryUpdate = @"UPDATE CategoryItem SET Code = @Code, Name = @Name, Value = @Value, UpdatedAt = @UpdatedAt WHERE Id = @Id";

        public const string QueryDelete = @"DELETE FROM CategoryItem WHERE Id IN @Ids";
    }
}
