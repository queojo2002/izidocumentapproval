namespace IZI.DA.Application.Queries.Queries
{
    public class DocumentKeyWordSqlQueries
    {
        public const string QueryGetKeyWord = @"
            SELECT KeyWord
            FROM [dbo].[DocumentKeyWord]
            ";
        public const string QueryGetAllKeyWord = @"
            SELECT *
            FROM [dbo].[DocumentKeyWord]
            ";
        public const string QueryGetById = @"
        SELECT *
        FROM [dbo].[DocumentKeyWord]
        WHERE Id = @Id;
    ";
        public const string QueryInsert = @"
        INSERT INTO [dbo].[DocumentKeyWord] 
        (
            Id,
            KeyWord,
            IsChose,
            Created,
            Modified,
            CreatedById,
            ModifiedById,
            CreatedBy,
            ModifiedBy,
            CreatedByFullName,
            ModifiedByFullName
        )
        VALUES 
        (
            @Id,
            @KeyWord,
            @IsChose,
            @Created,
            @Modified,
            @CreatedById,
            @ModifiedById,
            @CreatedBy,
            @ModifiedBy,
            @CreatedByFullName,
            @ModifiedByFullName
        );
    ";

        // Cập nhật keyword
        public const string QueryUpdate = @"
        UPDATE [dbo].[DocumentKeyWord]
        SET 
            KeyWord = @KeyWord,
            IsChose = @IsChose,
            Modified = @Modified,
            ModifiedById = @ModifiedById,
            ModifiedBy = @ModifiedBy,
            ModifiedByFullName = @ModifiedByFullName
        WHERE Id = @Id;
    ";

        // Xoá keyword theo Id
        public const string QueryDeleteById = @"
        DELETE FROM [dbo].[DocumentKeyWord]
        WHERE Id = @Id;
    ";

    }
}
