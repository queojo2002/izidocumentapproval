namespace IZI.DA.Application.Queries.Queries;

public static class AccrualBalanceSheetSqlQueries
{
    public const string QueryGetAll = @"Select * From AccrualBalanceSheets Order By Created DESC";
    public const string QueryGetById = @"Select * From AccrualBalanceSheets Where Id = @Id Order By Created DESC";
    public const string QueryGetDetailsByAccrualBalanceSheetId = @"Select * From AccrualBalanceSheetDetails Where AccrualBalanceSheetId = @AccrualBalanceSheetId Order By AccountNo ASC";
    public const string QueryDeletedDetails = @"DELETE FROM AccrualBalanceSheetDetails WHERE AccrualBalanceSheetId = @AccrualBalanceSheetId";
    public const string QueryDeletedById = @"DELETE FROM AccrualBalanceSheets WHERE Id = @Id";
    public const string QueryInsert = @"
        INSERT INTO AccrualBalanceSheets (
            Id,
            DepartmentId,
            ReferenceNumber,
            Name,
            Year,
            Filter,
            CompanyId,
            Status,
            TotalOpeningDebitBalance,
            TotalOpeningCreditBalance,
            TotalDebitBalanceDuringPeriod,
            TotalCreditBalanceDuringPeriod,
            TotalClosingDebitBalance,
            TotalClosingCreditBalance,
            IsDeleted,
            Created,
            Modified,
            CreatedById,
            ModifiedById,
            CreatedBy,
            ModifiedBy,
            CreatedByFullName,
            ModifiedByFullName,
            FileName
        ) VALUES (
            @Id,
            @DepartmentId,
            @ReferenceNumber,
            @Name,
            @Year,
            @Filter,
            @CompanyId,
            @Status,
            @TotalOpeningDebitBalance,
            @TotalOpeningCreditBalance,
            @TotalDebitBalanceDuringPeriod,
            @TotalCreditBalanceDuringPeriod,
            @TotalClosingDebitBalance,
            @TotalClosingCreditBalance,
            @IsDeleted,
            @Created,
            @Modified,
            @CreatedById,
            @ModifiedById,
            @CreatedBy,
            @ModifiedBy,
            @CreatedByFullName,
            @ModifiedByFullName,
            @FileName
        );";

    public const string QueryInsertDetails = @"
        INSERT INTO AccrualBalanceSheetDetails (
            Id,
            AccrualBalanceSheetId,
            FinanceAccountId,
            AccountNo,
            AccountName,
            Description,
            OpeningDebitBalance,
            OpeningCreditBalance,
            DebitBalanceDuringPeriod,
            CreditBalanceDuringPeriod,
            ClosingDebitBalance,
            ClosingCreditBalance,
            IsDeleted,
            Created,
            Modified,
            CreatedById,
            ModifiedById,
            CreatedBy,
            ModifiedBy,
            CreatedByFullName,
            ModifiedByFullName
        ) VALUES (
            @Id,
            @AccrualBalanceSheetId,
            @FinanceAccountId,
            @AccountNo,
            @AccountName,
            @Description,
            @OpeningDebitBalance,
            @OpeningCreditBalance,
            @DebitBalanceDuringPeriod,
            @CreditBalanceDuringPeriod,
            @ClosingDebitBalance,
            @ClosingCreditBalance,
            @IsDeleted,
            @Created,
            @Modified,
            @CreatedById,
            @ModifiedById,
            @CreatedBy,
            @ModifiedBy,
            @CreatedByFullName,
            @ModifiedByFullName
        );";

    public static string QueryUpdate => @"
        UPDATE AccrualBalanceSheets
        SET 
            DepartmentId = @DepartmentId,
            Name = @Name,
            Year = @Year,
            Filter = @Filter, 
            CompanyId = @CompanyId,
            Status = @Status,
            TotalOpeningDebitBalance = @TotalOpeningDebitBalance,
            TotalOpeningCreditBalance = @TotalOpeningCreditBalance,
            TotalDebitBalanceDuringPeriod = @TotalDebitBalanceDuringPeriod,
            TotalCreditBalanceDuringPeriod = @TotalCreditBalanceDuringPeriod,   
            TotalClosingDebitBalance = @TotalClosingDebitBalance,   
            TotalClosingCreditBalance = @TotalClosingCreditBalance,
            Modified = @Modified,
            ModifiedById = @ModifiedById,
            ModifiedBy = @ModifiedBy,
            ModifiedByFullName = @ModifiedByFullName
        WHERE Id = @Id";


    public const string QueryOpeningSql = @"
            SELECT AccountId,
                   SUM(Debit)  AS Debit,
                   SUM(Credit) AS Credit
            FROM (
                SELECT DebitAccountId AS AccountId, SUM(Amount) AS Debit, CAST(0 AS decimal(18,2)) AS Credit
                FROM dbo.GeneralJournalDetails
                WHERE DateOfPeriod < @FromDate
                  AND (@DepartmentId IS NULL OR DepartmentId = @DepartmentId)
                GROUP BY DebitAccountId

                UNION ALL

                SELECT CreditAccountId AS AccountId, CAST(0 AS decimal(18,2)) AS Debit, SUM(Amount) AS Credit
                FROM dbo.GeneralJournalDetails
                WHERE DateOfPeriod < @FromDate
                  AND (@DepartmentId IS NULL OR DepartmentId = @DepartmentId)
                GROUP BY CreditAccountId
            ) X
            GROUP BY AccountId;
            ";

    public const string QueryPeriodSql = @"
            SELECT AccountId,
                   SUM(Debit)  AS Debit,
                   SUM(Credit) AS Credit
            FROM (
                SELECT DebitAccountId  AS AccountId, SUM(Amount) AS Debit, CAST(0 AS decimal(18,2)) AS Credit
                FROM dbo.GeneralJournalDetails
                WHERE DateOfPeriod >= @FromDate AND DateOfPeriod < @ToDateEndExclusive
                  AND (@DepartmentId IS NULL OR DepartmentId = @DepartmentId)
                GROUP BY DebitAccountId

                UNION ALL

                SELECT CreditAccountId AS AccountId, CAST(0 AS decimal(18,2)) AS Debit, SUM(Amount) AS Credit
                FROM dbo.GeneralJournalDetails
                WHERE DateOfPeriod >= @FromDate AND DateOfPeriod < @ToDateEndExclusive
                  AND (@DepartmentId IS NULL OR DepartmentId = @DepartmentId)
                GROUP BY CreditAccountId
            ) X
            GROUP BY AccountId;
            ";
}

