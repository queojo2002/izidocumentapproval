namespace IZI.DA.Application.Queries.Queries.BusinessPlan
{
    public static class BusinessPlanTemplateSqlQueries
    {
        public const string QueryGetAll = @"SELECT * FROM BusinessPlanTemplate ORDER BY Created DESC";

        public const string QueryGetById = @"SELECT * FROM BusinessPlanTemplate WHERE Id = @Id ORDER BY Created DESC";

        public const string QueryInsert = @"
            INSERT INTO BusinessPlanTemplate (
                Id, 
                Name, 
                Note, 
                IsDefault, 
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
                @Name, 
                @Note, 
                @IsDefault,
                @Created,
                @Modified,
                @CreatedById, 
                @ModifiedById,
                @CreatedBy, 
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName)";

        public const string QueryUpdate = @"
            UPDATE
                BusinessPlanTemplate 
            SET 
                Name = @Name, 
                Note = @Note, 
                IsDefault = @IsDefault,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE   
                Id = @Id";

        public const string QueryDeleteById = @"DELETE FROM BusinessPlanTemplate WHERE Id = @Id";
    }
}
