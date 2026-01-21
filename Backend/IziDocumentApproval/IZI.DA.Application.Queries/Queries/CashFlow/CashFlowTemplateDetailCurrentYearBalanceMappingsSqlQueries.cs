namespace IZI.DA.Application.Queries.Queries.CashFlow;

public static class CashFlowTemplateDetailCurrentYearBalanceMappingsSqlQueries
{
    public const string QueryGetAll = @"Select * FROM CashFlowTemplateDetailCurrentYearBalanceMappings Order By Created DESC";

    public const string QueryGetByCashFlowTemplateDetailId = @"Select * FROM CashFlowTemplateDetailCurrentYearBalanceMappings Where CashFlowTemplateDetailId = @CashFlowTemplateDetailId ORDER BY Created DESC";

    public const string QueryDeleteByCashFlowTemplateId = @"DELETE FROM CashFlowTemplateDetailCurrentYearBalanceMappings Where CashFlowTemplateDetailId = @CashFlowTemplateDetailId";

    public const string QueryInsert = @"
            INSERT INTO CashFlowTemplateDetailCurrentYearBalanceMappings (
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

    public const string QueryDeleteByCashFlowTemplateDetailId = @"DELETE FROM CashFlowTemplateDetailCurrentYearBalanceMappings Where CashFlowTemplateDetailId = @CashFlowTemplateDetailId";
}

