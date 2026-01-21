namespace IZI.DA.Application.Queries.Queries
{
    public static class SearchIndexSqlQueries
    {
        public const string Insert = @"
            INSERT INTO SearchIndex (Id, IdSearch, Module, Title, Contents, Extra, Path)
            VALUES (@Id, @IdSearch, @Module, @Title, @Contents, @Extra, @Path);
        ";

        public const string Update = @"
            UPDATE SearchIndex
            SET 
                Module = @Module,
                Title = @Title,
                Contents = @Contents,
                Extra = @Extra,
                Path = @Path
            WHERE Id = @Id;
        ";

        public const string Delete = @"
            DELETE FROM SearchIndex
            WHERE Id = @Id;
        ";

        // Tìm kiếm cơ bản (LIKE)
        public const string Search = @"
            SELECT *
            FROM SearchIndex
            WHERE 
                (@Keyword IS NULL OR
                 Title LIKE '%' + @Keyword + '%' OR
                 Contents LIKE '%' + @Keyword + '%' OR
                 Extra LIKE '%' + @Keyword + '%')
            ORDER BY Title;
        ";
    }
}
