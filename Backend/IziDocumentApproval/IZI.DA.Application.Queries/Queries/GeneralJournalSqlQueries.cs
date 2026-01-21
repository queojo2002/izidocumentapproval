namespace IZI.DA.Application.Queries.Queries;

public static class GeneralJournalSqlQueries
{
    public static string GetAll = @"SELECT * FROM GeneralJournals ORDER BY Created DESC";
    public static string GetAllDetails = @"SELECT * FROM GeneralJournalDetails ORDER BY Created DESC";
    public static string GetById = @"SELECT * FROM GeneralJournals WHERE Id = @Id";
    public static string GetGeneralJournallDetailsById = @"SELECT * FROM GeneralJournalDetails WHERE Id = @Id";
    public static string GetByIdGeneralJournallDetails = @"SELECT * FROM GeneralJournalDetails WHERE GeneralJournalId = @GeneralJournalId ORDER BY Created DESC";
    public static string QueryCheckDuplicateDocumentNo = @"SELECT COUNT(1) FROM GeneralJournals WHERE DocumentNo = @DocumentNo AND (@Id IS NULL OR Id <> @Id)";
    public const string QueryInsert = @"
            INSERT INTO [dbo].[GeneralJournals]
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
                 [ModifiedByFullName])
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
                 @ModifiedByFullName)";

    public const string QueryInsertGeneralJournalDetails = @"
            INSERT INTO [dbo].[GeneralJournalDetails]
                ([Id],
                 [TypeId],
                 [GeneralJournalId],
                 [DepartmentId],
                 [DebitAccountId],
                 [CreditAccountId],
                 [ObjectMasterId],
                 [DateOfPeriod],
                 [DocumentNo],
                 [DocumentDate],
                 [Description],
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
                 [ModifiedByFullName])
            VALUES
                (@Id,
                 @TypeId,
                 @GeneralJournalId,
                 @DepartmentId,
                 @DebitAccountId,
                 @CreditAccountId,
                 @ObjectMasterId,
                 @DateOfPeriod,
                 @DocumentNo,
                 @DocumentDate,
                 @Description,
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
                 @ModifiedByFullName)";

    public static string QueryDeleteByGeneralJournallId = @"
    DELETE FROM GeneralJournalDetails WHERE GeneralJournalId = @Id;
    DELETE FROM GeneralJournals WHERE Id = @Id;";


}


