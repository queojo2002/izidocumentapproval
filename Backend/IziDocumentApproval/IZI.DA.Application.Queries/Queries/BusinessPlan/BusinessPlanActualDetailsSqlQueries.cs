namespace IZI.DA.Application.Queries.Queries.BusinessPlan;

public static class BusinessPlanActualDetailsSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM BusinessPlanActualDetails ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM BusinessPlanActualDetails WHERE Id = @Id ORDER BY Created DESC";

    public const string QueryGetByBusinessPlanActualId = @"
            SELECT * 
            FROM BusinessPlanActualDetails 
            WHERE BusinessPlanActualId = @BusinessPlanActualId 
            ORDER BY [Index]";

    public const string QueryInsert = @"
            INSERT INTO BusinessPlanActualDetails (
                Id,
                BusinessPlanActualId,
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
                @BusinessPlanActualId,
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
            UPDATE BusinessPlanActualDetails
            SET
                BusinessPlanActualId = @BusinessPlanActualId,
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

    public const string QueryDeleteById = @"DELETE FROM BusinessPlanActualDetails WHERE Id = @Id";

    public const string QueryDeleteByBusinessPlanActualId = @"DELETE FROM BusinessPlanActualDetails WHERE BusinessPlanActualId = @BusinessPlanActualId";

    public const string QueryGetIdsByBusinessPlanActualId = @"SELECT Id FROM BusinessPlanActualDetails WHERE BusinessPlanActualId = @BusinessPlanActualId";
}

