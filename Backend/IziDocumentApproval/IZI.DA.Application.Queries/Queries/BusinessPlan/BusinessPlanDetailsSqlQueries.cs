namespace IZI.DA.Application.Queries.Queries.BusinessPlan;

public static class BusinessPlanDetailsSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM BusinessPlanDetails ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM BusinessPlanDetails WHERE Id = @Id ORDER BY Created DESC";

    public const string QueryGetByBusinessPlanId = @"SELECT * FROM BusinessPlanDetails WHERE BusinessPlanId = @BusinessPlanId ORDER BY Created DESC";

    public const string QueryInsert = @"
            INSERT INTO BusinessPlanDetails (
                Id,
                BusinessPlanId,
                BusinessPlanTemplateDetailId,
                IndexCode,
                Name,
                PartOf,
                IsBold,
                IsInternalFormula,
                InternalFormula,
                [Index],
                KhId,
                UomId,
                VatRateId,
                IsDefault,
                IsTitle,
                IsUseKh,
                Total,
                TotalGeneralJournal,
                Average,
                Description,
                Sddk,
                TotalPlan,
                ModifyLineIdsStr,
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
                @BusinessPlanId,
                @BusinessPlanTemplateDetailId,
                @IndexCode,
                @Name,
                @PartOf,
                @IsBold,
                @IsInternalFormula,
                @InternalFormula,
                @Index,
                @KhId,
                @UomId,
                @VatRateId,
                @IsDefault,
                @IsTitle,
                @IsUseKh,
                @Total,
                @TotalGeneralJournal,
                @Average,
                @Description,
                @Sddk,
                @TotalPlan,
                @ModifyLineIdsStr,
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
            UPDATE BusinessPlanDetails
            SET
                BusinessPlanId = @BusinessPlanId,
                BusinessPlanTemplateDetailId = @BusinessPlanTemplateDetailId,
                IndexCode = @IndexCode,
                Name = @Name,
                PartOf = @PartOf,
                IsBold = @IsBold,
                IsInternalFormula = @IsInternalFormula,
                InternalFormula = @InternalFormula,
                [Index] = @Index,
                KhId = @KhId,
                UomId = @UomId,
                VatRateId = @VatRateId,
                IsDefault = @IsDefault,
                IsTitle = @IsTitle,
                IsUseKh = @IsUseKh,
                Total = @Total,
                TotalGeneralJournal = @TotalGeneralJournal,
                Average = @Average,
                Description = @Description,
                Sddk = @Sddk,
                TotalPlan = @TotalPlan,
                ModifyLineIdsStr = @ModifyLineIdsStr,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM BusinessPlanDetails WHERE Id = @Id";
    public const string QueryDeleteByBusinessPlanId = @"DELETE FROM BusinessPlanDetails WHERE BusinessPlanId = @BusinessPlanId";
    public const string QueryGetIdsByBusinessPlanId = @"SELECT Id FROM BusinessPlanDetails WHERE BusinessPlanId = @BusinessPlanId";
}

