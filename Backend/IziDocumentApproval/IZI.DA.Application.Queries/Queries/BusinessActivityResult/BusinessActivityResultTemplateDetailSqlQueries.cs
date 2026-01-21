namespace IZI.DA.Application.Queries.Queries.BusinessActivityResult;

public class BusinessActivityResultTemplateDetailSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM BusinessActivityResultTemplateDetails Order By [Index]";

    public const string QueryGetById = @"SELECT * FROM BusinessActivityResultTemplateDetails WHERE Id = @Id Order By [Index]";

    public const string QueryGetByBusinessActivityResultTemplateId = @"SELECT * FROM BusinessActivityResultTemplateDetails WHERE BusinessActivityResultTemplateId = @BusinessActivityResultTemplateId Order By [Index]";

    public const string QueryInsert = @"
            INSERT INTO BusinessActivityResultTemplateDetails (
                Id, 
                BusinessActivityResultTemplateId, 
                [Index], 
                IndexCode,
                Name,
                MaSo,
                ExplanationDetailName,
                OpeningBalance,
                ClosingBalances,
                PartOf,
                IsBold,
                IsInternalFormula,
                InternalFormulaClosingBalances,
                InternalFormulaOpeningBalances,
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
                @BusinessActivityResultTemplateId, 
                @Index, 
                @IndexCode,
                @Name,
                @MaSo,
                @ExplanationDetailName,
                @OpeningBalance,
                @ClosingBalances,
                @PartOf,
                @IsBold,
                @IsInternalFormula,
                @InternalFormulaClosingBalances,
                @InternalFormulaOpeningBalances,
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
                    BusinessActivityResultTemplateDetails 
                SET 
                    BusinessActivityResultTemplateId = @BusinessActivityResultTemplateId, 
                    [Index] = @Index, 
                    IndexCode = @IndexCode,
                    Name = @Name,
                    MaSo = @MaSo,
                    ExplanationDetailName = @ExplanationDetailName,
                    OpeningBalance = @OpeningBalance,
                    ClosingBalances = @ClosingBalances,
                    PartOf = @PartOf,
                    IsBold = @IsBold,
                    IsInternalFormula = @IsInternalFormula,
                    InternalFormulaClosingBalances = @InternalFormulaClosingBalances,
                    InternalFormulaOpeningBalances = @InternalFormulaOpeningBalances,
                    Modified = @Modified,
                    ModifiedById = @ModifiedById,
                    ModifiedBy = @ModifiedBy,
                    ModifiedByFullName = @ModifiedByFullName
                WHERE   
                    Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM BusinessActivityResultTemplateDetails WHERE Id = @Id";
}

