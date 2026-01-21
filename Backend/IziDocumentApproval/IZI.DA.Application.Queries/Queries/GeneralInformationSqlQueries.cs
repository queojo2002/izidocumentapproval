namespace IZI.DA.Application.Queries.Queries
{
    public class GeneralInformationSqlQueries
    {
        public const string GetAll = @"
            SELECT *
            FROM [dbo].[GeneralInformation]
            ORDER BY Created DESC";

        public const string GetTopOne = @"
            SELECT TOP 1 *
            FROM [dbo].[GeneralInformation]
            ORDER BY Created DESC";

        public const string GetById = @"
            SELECT *
            FROM [dbo].[GeneralInformation]
            WHERE Id = @Id";

        public const string Insert = @"
            INSERT INTO [dbo].[GeneralInformation]
            (
                [Id],
                [OrganizationName],
                [TaxCode],
                [BankAccount],
                [Address],
                [Phone],
                [Email],
                [WorkingTime],
                [Copyright],
                [Logo],
                [Favicon],
                [Created],
                [Modified],
                [CreatedById],
                [ModifiedById],
                [CreatedBy],
                [ModifiedBy],
                [CreatedByFullName],
                [ModifiedByFullName]
            )
            VALUES
            (
                @Id,
                @OrganizationName,
                @TaxCode,
                @BankAccount,
                @Address,
                @Phone,
                @Email,
                @WorkingTime,
                @Copyright,
                @Logo,
                @Favicon,
                @Created,
                @Modified,
                @CreatedById,
                @ModifiedById,
                @CreatedBy,
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName
            )";

        public const string Update = @"
            UPDATE [dbo].[GeneralInformation]
            SET
                OrganizationName = @OrganizationName,
                TaxCode = @TaxCode,
                BankAccount = @BankAccount,
                Address = @Address,
                Phone = @Phone,
                Email = @Email,
                WorkingTime = @WorkingTime,
                Copyright = @Copyright,
                Logo =
        CASE
            WHEN @Logo IS NOT NULL AND DATALENGTH(@Logo) > 0
                THEN @Logo
            ELSE Logo
        END,
                Favicon =
        CASE
            WHEN @Favicon IS NOT NULL AND DATALENGTH(@Favicon) > 0
                THEN @Favicon
            ELSE Favicon
        END,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

        public const string DeleteById = @"
            DELETE FROM [dbo].[GeneralInformation]
            WHERE Id = @Id";
    }
}
