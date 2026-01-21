namespace IZI.DA.Application.Queries.Queries;

public static class AccountingBalanceSheetTemplatesSqlQueries
{
    // AccountingBalanceSheetTemplates
    public const string QueryGetAll = @"SELECT * 
                                        FROM AccountingBalanceSheetTemplates 
                                        ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * 
                                         FROM AccountingBalanceSheetTemplates 
                                         WHERE Id = @Id 
                                         ORDER BY Created DESC";

    public const string QueryUpdate = @"
        UPDATE 
            AccountingBalanceSheetTemplates 
        SET 
            Name = @Name, 
            IsDefault = @IsDefault,
            Modified = @Modified, 
            ModifiedById = @ModifiedById,
            ModifiedBy = @ModifiedBy, 
            ModifiedByFullName = @ModifiedByFullName
        WHERE Id = @Id";

    public const string QueryInsert = @"INSERT INTO AccountingBalanceSheetTemplates 
        (Id, Name, CurrencyUnit, IsDefault, IsDeleted, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName) 
        VALUES 
        (@Id, @Name, @CurrencyUnit, @IsDefault, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

    public const string QueryDeleteById = @"
        DELETE 
        FROM AccountingBalanceSheetTemplates 
        WHERE Id = @Id";

    // AccountingBalanceSheetTemplatesDetails
    public const string QueryGetAllDetails = @"SELECT * 
                                               FROM AccountingBalanceSheetTemplateDetails 
                                               ORDER BY [Index] ASC";

    public const string QueryGetDetailsById = @"SELECT * 
                                                FROM AccountingBalanceSheetTemplateDetails 
                                                WHERE Id = @Id 
                                                ORDER BY Created DESC";

    public const string QueryGetDetailsByTemplateId = @"SELECT * 
                                                        FROM AccountingBalanceSheetTemplateDetails 
                                                        WHERE AccountingBalanceSheetTemplateId = @AccountingBalanceSheetTemplateId 
                                                        ORDER BY [Index] ASC";

    public const string QueryGetDetailsByTemplateIdAndType = @"SELECT * 
                                                        FROM AccountingBalanceSheetTemplateDetails 
                                                        WHERE AccountingBalanceSheetTemplateId = @AccountingBalanceSheetTemplateId And Type = @Type
                                                        ORDER BY [Index] ASC";

    public const string QueryUpdateInternalFormulaOpeningBalances = @"
        UPDATE 
            AccountingBalanceSheetTemplateDetails
        SET 
            IsInternalFormula = 1,
            InternalFormulaOpeningBalances = @InternalFormulaOpeningBalances
        WHERE 
            Id = @Id";

    public const string QueryUpdateInternalFormulaClosingBalances = @"
        UPDATE 
            AccountingBalanceSheetTemplateDetails
        SET 
            IsInternalFormula = 1,
            InternalFormulaClosingBalances = @InternalFormulaClosingBalances
        WHERE 
            Id = @Id";

    public const string QueryUpdateDetails = @"
        UPDATE 
            AccountingBalanceSheetTemplateDetails 
        SET 
            Name = @Name, 
            [Index] = @Index, 
            IndexCode = @IndexCode, 
            PartOf = @PartOf, 
            IsBold = @IsBold, 
            MaSo = @MaSo, 
            IsInternalFormula = @IsInternalFormula, 
            ExplanationDetailName = @ExplanationDetailName, 
            Modified = @Modified, 
            ModifiedById = @ModifiedById,
            ModifiedBy = @ModifiedBy,
            ModifiedByFullName = @ModifiedByFullName
        WHERE
            Id = @Id";

    public const string QueryDeleteDetailsById = @"
        DELETE 
        FROM AccountingBalanceSheetTemplateDetails 
        WHERE Id = @Id";

    public const string QueryInsertDetails = @"INSERT INTO AccountingBalanceSheetTemplateDetails 
        (Id, AccountingBalanceSheetTemplateId, Type, [Index], IndexCode, Name, MaSo, ExplanationDetailName, OpeningBalance, ClosingBalances, PartOf, IsBold, IsInternalFormula, InternalFormulaClosingBalances, InternalFormulaOpeningBalances, IsDefault, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName) 
        VALUES 
        (@Id, @AccountingBalanceSheetTemplateId, @Type, @Index, @IndexCode, @Name, @MaSo, @ExplanationDetailName, @OpeningBalance, @ClosingBalances, @PartOf, @IsBold, @IsInternalFormula, @InternalFormulaClosingBalances, @InternalFormulaOpeningBalances, @IsDefault, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";


    // AccountingBalanceSheetTemplateDetailClosingBalanceMappings
    public const string GetAllClosing = @"
        SELECT *
        FROM AccountingBalanceSheetTemplateDetailClosingBalanceMappings
        ORDER BY Created DESC";

    public const string GetClosingByDetailId = @"
        SELECT *
        FROM AccountingBalanceSheetTemplateDetailClosingBalanceMappings
        WHERE AccountingBalanceSheetTemplateDetailId = @AccountingBalanceSheetTemplateDetailId
        ORDER BY Created DESC";

    public const string QueryDeleteClosingByDetailId = @"
        DELETE 
        FROM AccountingBalanceSheetTemplateDetailClosingBalanceMappings
        WHERE AccountingBalanceSheetTemplateDetailId = @AccountingBalanceSheetTemplateDetailId";

    public const string QueryInsertClosing = @"
        INSERT INTO AccountingBalanceSheetTemplateDetailClosingBalanceMappings 
        (Id, AccountingBalanceSheetTemplateDetailId, ReportFormulaId, IsDefault, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName) 
        VALUES 
        (@Id, @AccountingBalanceSheetTemplateDetailId, @ReportFormulaId, @IsDefault, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";


    // AccountingBalanceSheetTemplateDetailOpeningBalanceMappings
    public const string GetAllOpening = @"
        SELECT *
        FROM AccountingBalanceSheetTemplateDetailOpeningBalanceMappings
        ORDER BY Created DESC";

    public const string GetOpeningByDetailId = @"
        SELECT *
        FROM AccountingBalanceSheetTemplateDetailOpeningBalanceMappings
        WHERE AccountingBalanceSheetTemplateDetailId = @AccountingBalanceSheetTemplateDetailId
        ORDER BY Created DESC";

    public const string QueryDeleteOpeningByDetailId = @"
        DELETE 
        FROM AccountingBalanceSheetTemplateDetailOpeningBalanceMappings
        WHERE AccountingBalanceSheetTemplateDetailId = @AccountingBalanceSheetTemplateDetailId";

    public const string QueryInsertOpening = @"
        INSERT INTO AccountingBalanceSheetTemplateDetailOpeningBalanceMappings 
        (Id, AccountingBalanceSheetTemplateDetailId, ReportFormulaId, IsDefault, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName) 
        VALUES 
        (@Id, @AccountingBalanceSheetTemplateDetailId, @ReportFormulaId, @IsDefault, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";
}


