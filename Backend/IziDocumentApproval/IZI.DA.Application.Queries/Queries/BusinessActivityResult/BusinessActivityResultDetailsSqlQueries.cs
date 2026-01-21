namespace IZI.DA.Application.Queries.Queries.BusinessActivityResult;


public static class BusinessActivityResultDetailsSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM BusinessActivityResultDetails Order By [Index]";

    public const string QueryGetById = @"SELECT * FROM BusinessActivityResultDetails WHERE Id = @Id Order By [Index]";

    public const string QueryGetByBusinessActivityResultId = @"SELECT * FROM BusinessActivityResultDetails WHERE BusinessActivityResultId = @BusinessActivityResultId Order By [Index]";

    public const string QueryDeleteByBusinessActivityResultId = @"DELETE FROM BusinessActivityResultDetails WHERE BusinessActivityResultId = @BusinessActivityResultId";

    public const string QueryGetByBusinessActivityResultTemplateDetailId = @"SELECT * FROM BusinessActivityResultDetails WHERE BusinessActivityResultTemplateDetailId = @BusinessActivityResultTemplateDetailId Order By [Index]";

    public const string QueryInsert = @"
            INSERT INTO BusinessActivityResultDetails (
                Id, 
                BusinessActivityResultId, 
                BusinessActivityResultTemplateDetailId, 
                IndexCode, 
                OpeningBalance, 
                ClosingBalances,
                IsBold,
                [Index],
                IndexName,
                Name,
                MaSo,
                ExplanationDetailName,
                ExplanationDetailId,
                FormulaJson,
                IsInternalFormula,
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
                @BusinessActivityResultId, 
                @BusinessActivityResultTemplateDetailId, 
                @IndexCode, 
                @OpeningBalance, 
                @ClosingBalances,
                @IsBold,
                @Index,
                @IndexName,
                @Name,
                @MaSo,
                @ExplanationDetailName,
                @ExplanationDetailId,
                @FormulaJson,
                @IsInternalFormula,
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
                    BusinessActivityResultDetails 
                SET 
                    BusinessActivityResultId = @BusinessActivityResultId, 
                    BusinessActivityResultTemplateDetailId = @BusinessActivityResultTemplateDetailId, 
                    IndexCode = @IndexCode, 
                    OpeningBalance = @OpeningBalance, 
                    ClosingBalances = @ClosingBalances,
                    IsBold = @IsBold,
                    [Index] = @Index,
                    IndexName = @IndexName,
                    Name = @Name,
                    MaSo = @MaSo,
                    ExplanationDetailName = @ExplanationDetailName,
                    ExplanationDetailId = @ExplanationDetailId,
                    FormulaJson = @FormulaJson,
                    IsInternalFormula = @IsInternalFormula,
                    Modified = @Modified,
                    ModifiedById = @Modified
                    ModifiedBy = @ModifiedBy,
                    ModifiedByFullName = @ModifiedByFullName
                WHERE
                    Id = @Id";

    public const string QueryDelete = @"DELETE FROM BusinessActivityResultDetails WHERE Id = @Id";

}
