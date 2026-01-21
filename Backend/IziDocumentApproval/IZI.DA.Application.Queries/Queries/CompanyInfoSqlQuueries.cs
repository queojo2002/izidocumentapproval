namespace IZI.DA.Application.Queries.Queries
{
    public class CompanyInfoSqlQueries
    {
        public const string GetAllCompanyInfo = @"
            SELECT * 
            FROM [dbo].[CompanyInfos] 
            WHERE IsDeleted = 0
            Order By Created DESC";

        public const string QueryInsertCompanyInfo = @"
            INSERT INTO [dbo].[CompanyInfos]
                ([Id],
                 [DepartmentId],
                 [TaxNo],
                 [CompanyName],
                 [Address],
                 [WardId],
                 [ProvinceId],
                 [FullAddress],
                 [PhoneNumber],
                 [ReportingPeriod],
                 [ReportingDate],
                 [ReportingDateInWords],
                 [PreparedByName],
                 [AccountantId],
                 [AccountantName],
                 [CeoId],
                 [CeoName],
                 [PositionName],
                 [BusinessSector],
                 [RegulatoryAgency],
                 [AccountingMethod],
                 [ReportingPeriodAbbreviation],
                 [OwnershipForm],
                 [TotalEmployees],
                 [IsDeleted],
                 [Created],
                 [Modified],
                 [CreatedById],
                 [ModifiedById],
                 [CreatedBy],
                 [ModifiedBy],
                 [CreatedByFullName],
                 [ModifiedByFullName])
            VALUES
                (@Id,
                 @DepartmentId,
                 @TaxNo,
                 @CompanyName,
                 @Address,
                 @WardId,
                 @ProvinceId,
                 @FullAddress,
                 @PhoneNumber,
                 @ReportingPeriod,
                 @ReportingDate,
                 @ReportingDateInWords,
                 @PreparedByName,
                 @AccountantId,
                 @AccountantName,
                 @CeoId,
                 @CeoName,
                 @PositionName,
                 @BusinessSector,
                 @RegulatoryAgency,
                 @AccountingMethod,
                 @ReportingPeriodAbbreviation,
                 @OwnershipForm,
                 @TotalEmployees,
                 @IsDeleted,
                 @Created,
                 @Modified,
                 @CreatedById,
                 @ModifiedById,
                 @CreatedBy,
                 @ModifiedBy,
                 @CreatedByFullName,
                 @ModifiedByFullName)";

        public const string QueryUpdateCompanyInfo = @"
            UPDATE [dbo].[CompanyInfos]
            SET 
                [DepartmentId] = @DepartmentId,
                [TaxNo] = @TaxNo,
                [CompanyName] = @CompanyName,
                [Address] = @Address,
                [WardId] = @WardId,
                [ProvinceId] = @ProvinceId,
                [FullAddress] = @FullAddress,
                [PhoneNumber] = @PhoneNumber,
                [ReportingPeriod] = @ReportingPeriod,
                [ReportingDate] = @ReportingDate,
                [ReportingDateInWords] = @ReportingDateInWords,
                [PreparedByName] = @PreparedByName,
                [AccountantId] = @AccountantId,
                [AccountantName] = @AccountantName,
                [CeoId] = @CeoId,
                [CeoName] = @CeoName,
                [PositionName] = @PositionName,
                [BusinessSector] = @BusinessSector,
                [RegulatoryAgency] = @RegulatoryAgency,
                [AccountingMethod] = @AccountingMethod,
                [ReportingPeriodAbbreviation] = @ReportingPeriodAbbreviation,
                [OwnershipForm] = @OwnershipForm,
                [TotalEmployees] = @TotalEmployees,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName
            WHERE [Id] = @Id
              AND [IsDeleted] = 0";

        public const string QuerySoftDeleteCompanyInfo = @"
            UPDATE [dbo].[CompanyInfos]
            SET IsDeleted = 1
            WHERE Id IN @Ids";

        public const string QueryHardDeleteCompanyInfo = @"
            DELETE FROM [dbo].[CompanyInfos]
            WHERE Id IN @Ids";
    }
}
