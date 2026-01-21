namespace IZI.DA.Application.Queries.Queries.BusinessPlan
{
    public static class BusinessPlanSqlQueries
    {
        public const string QueryGetAll = @"SELECT * FROM BusinessPlan ORDER BY Created DESC";

        public const string QueryGetById = @"SELECT * FROM BusinessPlan WHERE Id = @Id ORDER BY Created DESC";

        public const string QueryGetByIds = @"SELECT * FROM BusinessPlan WHERE Id IN @Ids ORDER BY Created DESC";

        public const string QueryInsert = @"
            INSERT INTO BusinessPlan (
                Id,
                BusinessPlanTemplateId,
                ReferenceNumber,
                Name,
                CompanyId,
                FromDate,
                ToDate,
                Note,
                IsBlocked,
                Created,
                Modified,
                CreatedById,
                ModifiedById,
                CreatedBy,
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName
            )
            VALUES (
                @Id,
                @BusinessPlanTemplateId,
                @ReferenceNumber,
                @Name,
                @CompanyId,
                @FromDate,
                @ToDate,
                @Note,
                @IsBlocked,
                @Created,
                @Modified,
                @CreatedById,
                @ModifiedById,
                @CreatedBy,
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName
            )";

        public const string QueryUpdate = @"
            UPDATE BusinessPlan
            SET
                BusinessPlanTemplateId = @BusinessPlanTemplateId,
                Name = @Name,
                CompanyId = @CompanyId,
                FromDate = @FromDate,
                ToDate = @ToDate,
                Note = @Note,
                IsBlocked = @IsBlocked,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

        public const string QueryDeleteById = @"DELETE FROM BusinessPlan WHERE Id = @Id";
    }
}
