namespace IZI.DA.Application.Queries.Queries;

public class TrialRegistrationSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM TrialRegistrations ORDER BY CreatedAt DESC";

    public const string QueryGetById = @"SELECT * FROM TrialRegistrations WHERE Id = @Id";

    public const string QueryInsert = @"
            INSERT INTO TrialRegistrations (
                Id,
                Product,
                BusinessType,
                CCCD,
                TaxCode,
                TenantName,
                FirstName,
                LastName,
                Email,
                Phone,
                JobPosition,
                SalerCode,
                CreatedAt,
                Status
            )
            VALUES (
                @Id,
                @Product,
                @BusinessType,
                @CCCD,
                @TaxCode,
                @TenantName,
                @FirstName,
                @LastName,
                @Email,
                @Phone,
                @JobPosition,
                @SalerCode,
                @CreatedAt,
                @Status
            )";

    public const string QueryUpdate = @"
            UPDATE TrialRegistrations
            SET
                Product = @Product,
                BusinessType = @BusinessType,
                CCCD = @CCCD,
                TaxCode = @TaxCode,
                TenantName = @TenantName,
                FirstName = @FirstName,
                LastName = @LastName,
                Email = @Email,
                Phone = @Phone,
                JobPosition = @JobPosition,
                SalerCode = @SalerCode,
                Status = @Status
            WHERE Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM TrialRegistrations WHERE Id = @Id";

}

