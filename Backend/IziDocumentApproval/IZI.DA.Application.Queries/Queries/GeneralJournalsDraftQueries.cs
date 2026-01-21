namespace IZI.DA.Application.Queries.Queries
{
    public class GeneralJournalsDraftQueries
    {
        public const string QueryInsert = @"
            INSERT INTO [dbo].[GeneralJournalsDraft]
                ([Id],
                 [DepartmentId],
                 [DateOfPeriod],
                 [DocumentNo],
                 [DocumentDate],
                 [Description],
                 [TotalAmount],
                 [VATPercent],
                 [KhId],
                 [IsDeleted],
                 [Created],
                 [Modified],
                 [CreatedById],
                 [ModifiedById],
                 [CreatedBy],
                 [ModifiedBy],
                 [CreatedByFullName],
                 [ModifiedByFullName],
                 [AppId],
                 [Status],
                 [IdTableNew])
            VALUES
                (@Id,
                 @DepartmentId,
                 @DateOfPeriod,
                 @DocumentNo,
                 @DocumentDate,
                 @Description,
                 @TotalAmount,
                 @VATPercent,
                 @KhId,
                 @IsDeleted,
                 @Created,
                 @Modified,
                 @CreatedById,
                 @ModifiedById,
                 @CreatedBy,
                 @ModifiedBy,
                 @CreatedByFullName,
                 @ModifiedByFullName,
                 @AppId,
                 @Status,
                 @IdTableNew)";
        public static string QueryCheckDuplicateDocumentNo = @"SELECT COUNT(1) FROM GeneralJournalsDraft WHERE DocumentNo = @DocumentNo AND (@Id IS NULL OR Id <> @Id)";
        public const string QueryUpdate = @"
            UPDATE [dbo].[GeneralJournalsDraft]
            SET 
                DepartmentId = @DepartmentId,
                DateOfPeriod = @DateOfPeriod,
                DocumentNo = @DocumentNo,
                DocumentDate = @DocumentDate,
                Description = @Description,
                TotalAmount = @TotalAmount,
                VATPercent = @VATPercent,
                KhId = @KhId
            WHERE Id = @Id";

        public const string QueryUpdateDetails = @"
            UPDATE [dbo].[GeneralJournalDetails]
            SET
                KhId = @KhId
            WHERE GeneralJournalId = @Id";


        public const string QueryUpdateByStatus = @"
            UPDATE [dbo].[GeneralJournalsDraft]
            SET 
                Status = 1
            WHERE IdTableNew = @IdTableNew";
        public const string QueryUpdateByStatusById = @"
            UPDATE [dbo].[GeneralJournalsDraft]
            SET 
                Status = 2
            WHERE Id = @Id";
        public const string QueryUpdateByIdTableNew = @"
            UPDATE [dbo].[GeneralJournalsDraft]
            SET 
                DepartmentId = @DepartmentId,
                DateOfPeriod = @DateOfPeriod,
                DocumentNo = @DocumentNo,
                DocumentDate = @DocumentDate,
                Description = @Description,
                TotalAmount = @TotalAmount,
                VATPercent = @VATPercent,
                KhId = @KhId
            WHERE IdTableNew = @IdTableNew";
        public const string QueryDelete = @"
            DELETE FROM [dbo].[GeneralJournalsDraft]
            WHERE Id IN @Ids";
        public const string QueryDeleteByAppId = @"
            DELETE FROM [dbo].[GeneralJournalsDraft]
            WHERE IdTableNew IN @Ids";
        public const string QueryGetAll = @"
            SELECT *
            FROM [dbo].[GeneralJournalsDraft]  WHERE Status <> 0 Order by Created DESC";
        public const string QueryGetListById = @"
           SELECT *
            FROM [dbo].[GeneralJournalsDraft]
            WHERE Id = @Id";
        public const string QueryGetListByIdTableNew = @"
           SELECT *
            FROM [dbo].[GeneralJournalsDraft]
            WHERE IdTableNew = @IdTableNew";
        public const string QueryGetListKHMasterDatas = @"
           SELECT *
            FROM [dbo].[KHMasterDatas]
            ORDER BY Created DESC";
        public const string QueryGetListFinancialAccounts = @"
          SELECT *
            FROM [dbo].[FinancialAccounts]
            WHERE IsDeleted = 0
            ORDER BY Created DESC";
        public const string QueryGetListGeneralJournalType = @"
          SELECT *
            FROM [dbo].[GeneralJournalType]
            WHERE IsDeleted = 0
            ORDER BY Created DESC";
        public const string QueryGetListObjectMaster = @"
          SELECT *
            FROM [dbo].[ObjectMaster]
            WHERE IsDeleted = 0
            ORDER BY Created DESC";
    }
}
