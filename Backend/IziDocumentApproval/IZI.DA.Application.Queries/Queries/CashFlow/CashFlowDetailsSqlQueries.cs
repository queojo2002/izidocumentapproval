namespace IZI.DA.Application.Queries.Queries.CashFlow;
public static class CashFlowDetailsSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM CashFlowDetails Order By [Index]";

    public const string QueryGetById = @"SELECT * FROM CashFlowDetails WHERE Id = @Id Order By [Index]";

    public const string QueryGetByCashFlowId = @"SELECT * FROM CashFlowDetails WHERE CashFlowId = @CashFlowId Order By [Index]";

    public const string QueryGetByCashFlowTemplateDetailId = @"SELECT * FROM CashFlowDetails WHERE CashFlowTemplateDetailId = @CashFlowTemplateDetailId Order By [Index]";

    public const string QueryInsert = @"
            INSERT INTO CashFlowDetails (
                Id, 
                CashFlowId, 
                CashFlowTemplateDetailId, 
                IndexCode, 
                CurrentYearBalance, 
                PreviousYearBalance,
                IsBold,
                [Index],
                IndexName,
                Name,
                MaSo,
                ExplanationDetailName,
                ExplanationDetailId,
                FormulaJson,
                IsInternalFormula,
                IsNegative,
                IsDeleted,
                Created,
                Modified,
                CreatedById, 
                ModifiedById,
                CreatedBy, 
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName)
            VALUES 
               (@Id, 
                @CashFlowId, 
                @CashFlowTemplateDetailId, 
                @IndexCode, 
                @CurrentYearBalance, 
                @PreviousYearBalance,
                @IsBold,
                @Index,
                @IndexName,
                @Name,
                @MaSo,
                @ExplanationDetailName,
                @ExplanationDetailId,
                @FormulaJson,
                @IsInternalFormula,
                @IsNegative,
                @IsDeleted,
                @Created,
                @Modified,
                @CreatedById, 
                @ModifiedById,
                @CreatedBy, 
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName)";

    public const string QueryUpdate = @"
                Update
                    CashFlowDetails 
                SET 
                    CashFlowId = @CashFlowId, 
                    CashFlowTemplateDetailId = @CashFlowTemplateDetailId, 
                    IndexCode = @IndexCode, 
                    CurrentYearBalance = @CurrentYearBalance, 
                    PreviousYearBalance = @PreviousYearBalance,
                    IsBold = @IsBold,
                    [Index] = @Index,
                    IndexName = @IndexName,
                    Name = @Name,
                    MaSo = @MaSo,
                    ExplanationDetailName = @ExplanationDetailName,
                    ExplanationDetailId = @ExplanationDetailId,
                    FormulaJson = @FormulaJson,
                    IsInternalFormula = @IsInternalFormula,
                    IsNegative = @IsNegative,
                    IsDeleted = @IsDeleted,
                    Modified = @Modified,
                    ModifiedById = @Modified
                    ModifiedBy = @ModifiedBy,
                    ModifiedByFullName = @ModifiedByFullName
                WHERE
                    Id = @Id";

    public const string QueryDelete = @"DELETE FROM CashFlowDetails WHERE Id = @Id";

    public const string QueryDeleteByCashFlowId = @"DELETE FROM CashFlowDetails WHERE CashFlowId = @CashFlowId";


}
