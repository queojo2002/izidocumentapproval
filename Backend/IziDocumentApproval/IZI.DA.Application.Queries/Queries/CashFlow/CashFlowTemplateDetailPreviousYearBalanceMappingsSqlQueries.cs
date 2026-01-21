namespace IZI.DA.Application.Queries.Queries.CashFlow;

public static class CashFlowTemplateDetailPreviousYearBalanceMappingsSqlQueries
{
    public const string QueryGetAll = @"Select * FROM CashFlowTemplateDetailPreviousYearBalanceMappings Order By Created DESC";

    public const string QueryGetByCashFlowTemplateDetailId = @"Select * FROM CashFlowTemplateDetailPreviousYearBalanceMappings Where CashFlowTemplateDetailId = @CashFlowTemplateDetailId ORDER BY Created DESC";

    public const string QueryDeleteByCashFlowTemplateId = @"DELETE FROM CashFlowTemplateDetailPreviousYearBalanceMappings Where CashFlowTemplateDetailId = @CashFlowTemplateDetailId";

    public const string QueryInsert = @"
            INSERT INTO CashFlowTemplateDetailPreviousYearBalanceMappings (
                Id, 
                CashFlowTemplateDetailId, 
                ReportFormulaId,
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
                @CashFlowTemplateDetailId, 
                @ReportFormulaId,
                @Created,
                @Modified,
                @CreatedById, 
                @ModifiedById,
                @CreatedBy, 
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName)";

    public const string QueryDeleteByCashFlowTemplateDetailId = @"DELETE FROM CashFlowTemplateDetailPreviousYearBalanceMappings Where CashFlowTemplateDetailId = @CashFlowTemplateDetailId";
}

