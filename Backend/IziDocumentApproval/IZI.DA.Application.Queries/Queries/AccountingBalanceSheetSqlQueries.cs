namespace IZI.DA.Application.Queries.Queries;

public static class AccountingBalanceSheetSqlQueries
{
    // =========================
    // AccountingBalanceSheet
    // =========================
    public const string QueryGetAll = @"
        SELECT * 
        FROM AccountingBalanceSheets 
        ORDER BY Created DESC";

    public const string QueryGetById = @"
        SELECT * 
        FROM AccountingBalanceSheets 
        WHERE Id = @Id 
        ORDER BY Created DESC";

    public const string QueryDeleteById = @"
        DELETE FROM AccountingBalanceSheets 
        WHERE Id = @Id";

    public const string QueryUpdate = @"
        UPDATE AccountingBalanceSheets 
        SET 
            AccountingBalanceSheetTemplateId = @AccountingBalanceSheetTemplateId,
            Name = @Name,
            Filter = @Filter,
            Status = @Status,
            Modified = @Modified, 
            ModifiedById = @ModifiedById,
            ModifiedBy = @ModifiedBy, 
            ModifiedByFullName = @ModifiedByFullName
        WHERE Id = @Id";

    public const string QueryInsert = @"
        INSERT INTO AccountingBalanceSheets (
            Id,
            ReferenceNumber,
            Year,
            Filter,
            CompanyId,
            Name,
            TemplateNo,
            CurrencyUnit,
            Status,
            AccountingBalanceSheetTemplateId,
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
            @ReferenceNumber,
            @Year,
            @Filter,
            @CompanyId,
            @Name,
            @TemplateNo,
            @CurrencyUnit,
            @Status,
            @AccountingBalanceSheetTemplateId,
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

    // =========================
    // AccountingBalanceSheetDetails
    // =========================
    public const string QueryGetAllDetails = @"
        SELECT * 
        FROM AccountingBalanceSheetDetails 
        ORDER BY [Index] ASC";

    public const string QueryGetDetailById = @"
        SELECT * 
        FROM AccountingBalanceSheetDetails 
        WHERE Id = @Id 
        ORDER BY [Index] ASC";

    public const string QueryGetDetailsBySheetId = @"
        SELECT * 
        FROM AccountingBalanceSheetDetails 
        WHERE AccountingBalanceSheetId = @AccountingBalanceSheetId 
        ORDER BY [Index] ASC";

    public const string QueryDeleteDetailByAccountingBalanceSheetId = @"
        DELETE FROM AccountingBalanceSheetDetails 
        WHERE AccountingBalanceSheetId = @AccountingBalanceSheetId";

    public const string QueryInsertDetails = @"
        INSERT INTO AccountingBalanceSheetDetails (
            Id,
            AccountingBalanceSheetTemplateDetailId,
            AccountingBalanceSheetId,
            Type,
            IndexCode,
            OpeningBalance,
            ClosingBalances,
            [Index],
            IndexName,
            Name,
            MaSo,
            ExplanationDetailName,
            ExplanationDetailId,
            FormulaJson,
            IsInternalFormula,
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
            @AccountingBalanceSheetTemplateDetailId,
            @AccountingBalanceSheetId,
            @Type,
            @IndexCode,
            @OpeningBalance,
            @ClosingBalances,
            @Index,
            @IndexName,
            @Name,
            @MaSo,
            @ExplanationDetailName,
            @ExplanationDetailId,
            @FormulaJson,
            @IsInternalFormula,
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

    public const string QueryDeleteDetailsBySheetId = @"
        DELETE FROM AccountingBalanceSheetDetails 
        WHERE AccountingBalanceSheetId = @AccountingBalanceSheetId";
}


