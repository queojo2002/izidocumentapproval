namespace IZI.DA.Application.Queries.Queries
{
    public class GeneralJournalDetailQueries
    {
        public const string QueryInsert = @"
            INSERT INTO [dbo].[GeneralJournalDetails] (
                [Id],
                [GeneralJournalId],
                [DepartmentId],
                [DateOfPeriod],
                [DocumentNo],
                [DocumentDate],
                [Description],
                [DebitAccountId],
                [CreditAccountId],
                [Amount],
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
                [ObjectMasterId],
                [TypeId]
            )
            VALUES (
                @Id,
                @GeneralJournalId,
                @DepartmentId,
                @DateOfPeriod,
                @DocumentNo,
                @DocumentDate,
                @Description,
                @DebitAccountId,
                @CreditAccountId,
                @Amount,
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
                @ObjectMasterId,
                @TypeId
            );";

        //DepartmentId = @DepartmentId,
        //        KhId = @KhId,
        public const string QueryUpdate = @"
            UPDATE [dbo].[GeneralJournalDetails]
            SET
                DateOfPeriod = @DateOfPeriod,
                DocumentNo = @DocumentNo,
                DocumentDate = @DocumentDate,
                Description = @Description,
                DebitAccountId = @DebitAccountId,
                CreditAccountId = @CreditAccountId,
                Amount = @Amount,
                ObjectMasterId = @ObjectMasterId,
                TypeId = @TypeId
            WHERE Id = @Id;";

        public const string QueryUpdateByGeneralJournalId = @"
            UPDATE [dbo].[GeneralJournalDetails]
            SET
                DepartmentId = @DepartmentId,
                DateOfPeriod = @DateOfPeriod,
                DocumentNo = @DocumentNo,
                DocumentDate = @DocumentDate,
                Description = @Description,
                DebitAccountId = @DebitAccountId,
                CreditAccountId = @CreditAccountId,
                Amount = @Amount,
                KhId = @KhId,
                ObjectMasterId = @ObjectMasterId,
                TypeId = @TypeId
            WHERE GeneralJournalId = @GeneralJournalId;";

        public const string QueryDelete = @"
            DELETE FROM [dbo].[GeneralJournalDetails]
            WHERE Id IN @Ids;";
        public const string QueryDeleteByGeneralJournalId = @"
            DELETE FROM [dbo].[GeneralJournalDetails]
            WHERE GeneralJournalId IN @Ids;";

        public const string QueryGetAll = @"
            SELECT *
            FROM [dbo].[GeneralJournalDetails]
            WHERE ISNULL(IsDeleted, 0) = 0
            ORDER BY Created DESC;";

        public const string QueryGetListByIdGeneralJournalId = @"
           SELECT *
            FROM [dbo].[GeneralJournalDetails]
            WHERE GeneralJournalId = @GeneralJournalId";
        public const string QueryGetById = @"
           SELECT *
            FROM [dbo].[GeneralJournalDetails]
            WHERE Id = @Id";

    }
}
