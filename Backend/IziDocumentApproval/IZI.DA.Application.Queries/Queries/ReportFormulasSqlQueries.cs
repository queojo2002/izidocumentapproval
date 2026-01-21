namespace IZI.DA.Application.Queries.Queries;

public static class ReportFormulasSqlQueries
{
    public const string QueryGetAll = @"SELECT * 
                                        FROM ReportFormulas 
                                        ORDER BY [Index] ASC";


    public const string QueryGetById = @"SELECT * 
                                         FROM ReportFormulas 
                                         WHERE Id = @Id 
                                         ORDER BY [Index] ASC";

    public const string QueryInsert = @"INSERT INTO ReportFormulas (Id, ItemId, ItemType, ReportType, [Index], Operator, FormulaId, FormulaName, Description, FinanceAccountId, FinanceAccountNo, FinanceAccountName, ContraAccountId, ContraAccountNo, ContraAccountName, FinanceGroupAccountNo, ContraGroupAccountNo, IsDefault, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName) 
                                           VALUES (@Id, @ItemId, @ItemType, @ReportType, @Index, @Operator, @FormulaId, @FormulaName, @Description, @FinanceAccountId, @FinanceAccountNo, @FinanceAccountName, @ContraAccountId, @ContraAccountNo, @ContraAccountName, @FinanceGroupAccountNo, @ContraGroupAccountNo, @IsDefault, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

    public const string QueryDeleteById = @"DELETE FROM ReportFormulas WHERE Id = @Id";
}

