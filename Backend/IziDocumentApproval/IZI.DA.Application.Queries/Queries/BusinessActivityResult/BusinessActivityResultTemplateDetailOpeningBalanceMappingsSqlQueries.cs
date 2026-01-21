namespace IZI.DA.Application.Queries.Queries.BusinessActivityResult;

public static class BusinessActivityResultTemplateDetailOpeningBalanceMappingsSqlQueries
{
    public const string QueryGetAll = @"Select * FROM BusinessActivityResultTemplateDetailOpeningBalanceMappings Order By Created DESC";

    public const string QueryGetByBusinessActivityResultTemplateDetailId = @"Select * FROM BusinessActivityResultTemplateDetailOpeningBalanceMappings Where BusinessActivityResultTemplateDetailId = @BusinessActivityResultTemplateDetailId ORDER BY Created DESC";

    public const string QueryDeleteByBusinessActivityResultTemplateDetailId = @"DELETE FROM BusinessActivityResultTemplateDetailOpeningBalanceMappings Where BusinessActivityResultTemplateDetailId = @BusinessActivityResultTemplateDetailId";

    public const string QueryInsert = @"
            INSERT INTO BusinessActivityResultTemplateDetailOpeningBalanceMappings (
                Id, 
                BusinessActivityResultTemplateDetailId, 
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
                @BusinessActivityResultTemplateDetailId, 
                @ReportFormulaId,
                @Created,
                @Modified,
                @CreatedById, 
                @ModifiedById,
                @CreatedBy, 
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName)";
}

