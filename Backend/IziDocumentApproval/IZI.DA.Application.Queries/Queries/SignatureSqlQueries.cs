namespace IZI.DA.Application.Queries.Queries
{
    public class SignatureSqlQueries
    {
        public const string GetAllSignature = @"
            SELECT *
            FROM [dbo].[Signatures]
            ORDER BY Created DESC";
        public const string GetAll = @"
            SELECT a.*, b.FullName
            FROM [dbo].[Signatures] a
            JOIN [dbo].[User] b ON a.UserId = b.Id
            WHERE a.IsActive = 1
            ORDER BY a.Created DESC";

        public const string GetSignatureByUserId = @"
            SELECT *
            FROM [dbo].[Signatures] 
            WHERE UserId = @UserId";

        public const string GetById = @"
            SELECT *
            FROM [dbo].[Signatures] 
            WHERE Id = @Id";

        public const string Insert = @"
            INSERT INTO [dbo].[Signatures]
                ([Id],
                 [UserId],
                 [SignatureName],
                 [ImageFile],
                 [Created],
                 [Modified],
                 [CreatedById],
                 [ModifiedById],
                 [CreatedBy],
                 [ModifiedBy],
                 [CreatedByFullName],
                 [ModifiedByFullName],
                 [IsActive],
                 [TypeSignature])
            VALUES
                (@Id,
                 @UserId,
                 @SignatureName,
                 @ImageFile,
                 @Created,
                 @Modified,
                 @CreatedById,
                 @ModifiedById,
                 @CreatedBy,
                 @ModifiedBy,
                 @CreatedByFullName,
                 @ModifiedByFullName,
                 @IsActive,
                 @TypeSignature)";

        public const string Update = @"
            UPDATE [dbo].[Signatures]
            SET
                [UserId] = @UserId,
                [SignatureName] = @SignatureName,
                [ImageFile] = @ImageFile,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName,
                [IsActive] = @IsActive,
                [TypeSignature] = @TypeSignature
            WHERE [Id] = @Id";

        public const string Delete = @"
            DELETE FROM [dbo].[Signatures]
            WHERE [Id] IN @Ids";
        public const string QueryDeleteById = @"
                    DELETE FROM Signatures
                    WHERE Id = @Id";

    }
}
