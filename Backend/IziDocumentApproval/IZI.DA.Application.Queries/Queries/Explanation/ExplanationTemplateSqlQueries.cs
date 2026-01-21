namespace IZI.DA.Application.Queries.Queries.Explanation
{
    public class ExplanationTemplatesSqlQueries
    {
        public const string GetAllExplanationTemplates = @"
            SELECT * 
            FROM [dbo].[ExplanationTemplates] 
            ORDER BY Created DESC";
        public const string GetAllTabExplanationTemplates = @"
            SELECT * 
            FROM [dbo].[ExplanationTemplates] 
            where IdParent is null
            ORDER BY [Index] ASC";

        public const string QueryGetDetailsByTemplateId = @"SELECT * 
                                                        FROM ExplanationTemplateDetails 
                                                        WHERE IdExplanationTemplate = @IdExplanationTemplate 
                                                        ORDER BY [Index] ASC";

        public const string QueryGetExplanationTemplateByType = @"SELECT * 
                                                        FROM ExplanationTemplates 
                                                        WHERE IdParent = @IdParent
                                                        ORDER BY [Index] ASC";

        public const string QueryGetById = @"SELECT * 
                                         FROM ExplanationTemplates 
                                         WHERE Id = @Id 
                                         ORDER BY Created DESC";


        public const string QueryInsert = @"INSERT INTO ExplanationTemplates
        (Id, Name, CurrencyUnit, IsDefault, IsDeleted, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName) 
        VALUES 
        (@Id, @Name, @CurrencyUnit, @IsDefault, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";


        public const string QueryUpdate = @"
        UPDATE 
            ExplanationTemplates 
        SET 
            Name = @Name, 
            IsDefault = @IsDefault,
            Modified = @Modified, 
            ModifiedById = @ModifiedById,
            ModifiedBy = @ModifiedBy, 
            ModifiedByFullName = @ModifiedByFullName
        WHERE Id = @Id";
        public const string QueryDeleteById = @"
        DELETE 
        FROM ExplanationTemplates 
        WHERE Id = @Id";
        public const string QueryDeleteExplanationTemplates = @"
            DELETE FROM [dbo].[ExplanationTemplates]
            WHERE Id IN @Ids";
    }
}
