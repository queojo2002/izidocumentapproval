namespace IZI.DA.Application.Queries.Queries;

public class PartnerSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM [dbo].[Partner] ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM [dbo].[Partner] WHERE Id = @Id";

    public const string QueryInsert = @"
            INSERT INTO [dbo].[Partner] (
                Id,
                Name,
                Address,
                Email,
                PhoneNumber,
                Status,
                Created,
                Modified,
                CreatedById,
                ModifiedById,
                CreatedBy,
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName
            )
            VALUES (
                @Id,
                @Name,
                @Address,
                @Email,
                @PhoneNumber,
                @Status,
                @Created,
                @Modified,
                @CreatedById,
                @ModifiedById,
                @CreatedBy,
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName
            )";

    public const string QueryUpdate = @"
            UPDATE [dbo].[Partner]
            SET
                Name = @Name,
                Address = @Address,
                Email = @Email,
                PhoneNumber = @PhoneNumber,
                Status = @Status,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDelete = @"DELETE FROM [dbo].[Partner] WHERE Id = @Id";
    public const string QueryDeleteByIds = @"DELETE FROM [dbo].[Partner] WHERE Id IN @Ids";
    public const string IsDeletableQuery = @"SELECT CASE 
    WHEN EXISTS (
        SELECT 1 
        FROM [dbo].[DocumentMappingPartner]
        WHERE IdPartner IN @Ids
    ) THEN 1 
    ELSE 0 
END";
}

