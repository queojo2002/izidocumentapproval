namespace IZI.DA.Application.Queries.Queries.BusinessPlan;

public static class BusinessPlanTemplateDetailsSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM BusinessPlanTemplateDetails ORDER BY [Index] ASC";

    public const string QueryGetById = @"SELECT * FROM BusinessPlanTemplateDetails WHERE Id = @Id ORDER BY Created DESC";

    public const string QueryGetByBusinessPlanTemplateId = @"SELECT * FROM BusinessPlanTemplateDetails WHERE BusinessPlanTemplateId = @BusinessPlanTemplateId ORDER BY [Index] ASC";

    public const string QueryInsert = @"
            INSERT INTO BusinessPlanTemplateDetails (
                Id,
                BusinessPlanTemplateId,
                [Index],
                IndexCode,
                Name,
                PartOf,
                IsBold,
                KhId,
                UomId,
                VatRateId,
                IsTitle,
                IsUseKh,
                IsDefault,
                IsInternalFormula,
                InternalFormula,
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
                @Index,
                @IndexCode,
                @Name,
                @PartOf,
                @IsBold,
                @KhId,
                @UomId,
                @VatRateId,
                @IsTitle,
                @IsUseKh,
                @IsDefault,
                @IsInternalFormula,
                @InternalFormula,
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
            UPDATE
                BusinessPlanTemplateDetails
            SET
                BusinessPlanTemplateId = @BusinessPlanTemplateId,
                [Index] = @Index,
                IndexCode = @IndexCode,
                Name = @Name,
                PartOf = @PartOf,
                IsBold = @IsBold,
                KhId = @KhId,
                UomId = @UomId,
                VatRateId = @VatRateId,
                IsTitle = @IsTitle,
                IsUseKh = @IsUseKh,
                IsDefault = @IsDefault,
                IsInternalFormula = @IsInternalFormula,
                InternalFormula = @InternalFormula,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE
                Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM BusinessPlanTemplateDetails WHERE Id = @Id";
}

