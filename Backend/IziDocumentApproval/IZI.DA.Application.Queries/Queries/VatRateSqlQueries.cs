namespace IZI.DA.Application.Queries.Queries
{
    public class VatRateSqlQueries
    {
        public const string GetAllVatRates = @"
            SELECT 
                [Id],
                [Code],
                [Rate],
                [Description],
                [IsActive],
                [Created],
                [Modified]
            FROM [dbo].[VatRate] WHERE [IsDeleted] = 0 Order By Created DESC";

        public const string QueryGetVatRateById = @"
            SELECT 
                [Id],
                [Code],
                [Rate],
                [Description],
                [IsActive],
                [Created],
                [Modified]
            FROM [dbo].[VatRate]
            WHERE [Id] = @Id";

        public const string QueryInsertVatRate = @"
            INSERT INTO [dbo].[VatRate]
                ([Id],
                 [Code],
                 [Rate],
                 [Description],
                [IsDeleted],
                 [IsActive],
                 [Created],
                 [Modified])
            VALUES
                (@Id,
                 @Code,
                 @Rate,
                 @Description,
                 @IsDeleted,
                 @IsActive,
                 @Created,
                 @Modified)";

        public const string QueryUpdateVatRate = @"
            UPDATE [dbo].[VatRate]
            SET 
                [Code] = @Code,
                [Rate] = @Rate,
                [Description] = @Description,
                [Modified] = @Modified
            WHERE [Id] = @Id";

        public const string QueryDeleteVatRate = @"
            UPDATE [dbo].[VatRate]
            SET [IsDeleted] = 1
            WHERE [Id] IN @Ids";
    }
}
