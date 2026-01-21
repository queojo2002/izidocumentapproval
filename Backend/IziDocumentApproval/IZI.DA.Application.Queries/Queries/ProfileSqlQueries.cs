namespace IZI.DA.Application.Queries.Queries
{
    public class ProfileSqlQueries
    {
        public const string GetAllProfile = "select * from [dbo].[Profiles] where IsDeleted = 0 Order By Created DESC";
        public const string QueryInsertProfile = @"
                INSERT INTO [dbo].[Profiles]
                    ([Id],
                     [Code],
                     [Name],
                     [Description],
                     [IsDeleted],
                     [Created],
                     [Modified],
                     [CreatedById],
                     [ModifiedById],
                     [CreatedBy],
                     [ModifiedBy],
                     [CreatedByFullName],
                     [ModifiedByFullName])
                VALUES
                    (@Id,
                     @Code,
                     @Name,
                     @Description,
                     @IsDeleted,
                     @Created,
                     @Modified,
                     @CreatedById,
                     @ModifiedById,
                     @CreatedBy,
                     @ModifiedBy,
                     @CreatedByFullName,
                     @ModifiedByFullName)";

        public const string QueryUpdateProfile = @"
                    UPDATE [dbo].[Profiles]
                    SET 
                        [Code] = @Code,
                        [Name] = @Name,
                        [Description] = @Description,
                        [Modified] = @Modified,
                        [ModifiedById] = @ModifiedById,
                        [ModifiedBy] = @ModifiedBy,
                        [ModifiedByFullName] = @ModifiedByFullName
                    WHERE [Id] = @Id
                      AND [IsDeleted] = 0";

        public const string QuerySoftDeleteProfile = @"DELETE FROM Profiles WHERE Id IN @Ids";

        public const string QueryHardDeleteProfile = @"DELETE FROM [dbo].[Profiles]  WHERE [Id] IN @Ids";

    }
}
