namespace IZI.DA.Application.Queries.Queries.CashFlow;

public static class CashFlowTemplateDetailSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM CashFlowTemplateDetails Order By [Index]";

    public const string QueryGetById = @"SELECT * FROM CashFlowTemplateDetails WHERE Id = @Id Order By [Index]";

    public const string QueryGetByCashFlowTemplateId = @"SELECT * FROM CashFlowTemplateDetails WHERE CashFlowTemplateId = @CashFlowTemplateId Order By [Index]";

    public const string QueryInsert = @"
            INSERT INTO CashFlowTemplateDetails (
                Id, 
                CashFlowTemplateId, 
                [Index], 
                IndexCode,
                Name,
                MaSo,
                ExplanationDetailName,
                CurrentYearBalance,
                PreviousYearBalance,
                PartOf,
                IsBold,
                IsInternalFormula,
                InternalFormulaCurrentYearBalances,
                InternalFormulaPreviousYearBalances,
                IsNegative,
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
                @CashFlowTemplateId, 
                @Index, 
                @IndexCode,
                @Name,
                @MaSo,
                @ExplanationDetailName,
                @CurrentYearBalance,
                @PreviousYearBalance,
                @PartOf,
                @IsBold,
                @IsInternalFormula,
                @InternalFormulaCurrentYearBalances,
                @InternalFormulaPreviousYearBalances,
                @IsNegative,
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
                    CashFlowTemplateDetails 
                SET 
                    CashFlowTemplateId = @CashFlowTemplateId, 
                    [Index] = @Index, 
                    IndexCode = @IndexCode,
                    Name = @Name,
                    MaSo = @MaSo,
                    ExplanationDetailName = @ExplanationDetailName,
                    CurrentYearBalance = @CurrentYearBalance,
                    PreviousYearBalance = @PreviousYearBalance,
                    PartOf = @PartOf,
                    IsBold = @IsBold,
                    IsInternalFormula = @IsInternalFormula,
                    InternalFormulaCurrentYearBalances = @InternalFormulaCurrentYearBalances,
                    InternalFormulaPreviousYearBalances = @InternalFormulaPreviousYearBalances,
                    IsNegative = @IsNegative,
                    Modified = @Modified,
                    ModifiedById = @ModifiedById,
                    ModifiedBy = @ModifiedBy,
                    ModifiedByFullName = @ModifiedByFullName
                WHERE   
                    Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM CashFlowTemplateDetails WHERE Id = @Id";
}

