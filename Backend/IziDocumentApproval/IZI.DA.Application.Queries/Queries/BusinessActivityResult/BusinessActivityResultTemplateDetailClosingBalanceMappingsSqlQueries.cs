namespace IZI.DA.Application.Queries.Queries.BusinessActivityResult;

public static class BusinessActivityResultTemplateDetailClosingBalanceMappingsSqlQueries
{
    public const string QueryGetAll = @"Select * FROM BusinessActivityResultTemplateDetailClosingBalanceMappings Order By Created DESC";

    public const string QueryGetByBusinessActivityResultTemplateDetailId = @"Select * FROM BusinessActivityResultTemplateDetailClosingBalanceMappings Where BusinessActivityResultTemplateDetailId = @BusinessActivityResultTemplateDetailId ORDER BY Created DESC";

    public const string QueryDeleteByBusinessActivityResultTemplateDetailId = @"DELETE FROM BusinessActivityResultTemplateDetailClosingBalanceMappings Where BusinessActivityResultTemplateDetailId = @BusinessActivityResultTemplateDetailId";

    public const string QueryInsert = @"
            INSERT INTO BusinessActivityResultTemplateDetailClosingBalanceMappings (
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

