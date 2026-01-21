namespace IZI.DA.Application.Queries.Queries.BusinessPlan;

public static class BusinessPlanActualSqlQueries
{

    public const string QueryGetAll = @"SELECT * FROM BusinessPlanActual ORDER BY Created DESC";

    public const string QueryGetByIds = @"SELECT * FROM BusinessPlanActual WHERE Id IN @Ids ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM BusinessPlanActual WHERE Id = @Id ORDER BY Created DESC";

    public const string QueryInsert = @"
            INSERT INTO BusinessPlanActual (
                Id,
                BusinessPlanTemplateId,
                ReferenceNumber,
                CompanyId,
                FromDate,
                ToDate,
                Name,
                IsBlocked,
                IsDeleted,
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
                @CompanyId,
                @FromDate,
                @ToDate,
                @Name,
                @IsBlocked,
                @IsDeleted,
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
            UPDATE BusinessPlanActual
            SET
                BusinessPlanTemplateId = @BusinessPlanTemplateId,
                CompanyId = @CompanyId,
                FromDate = @FromDate,
                ToDate = @ToDate,
                Name = @Name,
                IsBlocked = @IsBlocked,
                IsDeleted = @IsDeleted,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM BusinessPlanActual WHERE Id = @Id";

    public const string QuerySoftDelete = @"
            UPDATE BusinessPlanActual
            SET
                IsDeleted = 1,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

}

