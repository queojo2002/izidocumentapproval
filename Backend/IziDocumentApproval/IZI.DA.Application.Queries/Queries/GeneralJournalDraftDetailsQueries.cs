using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Queries.Queries
{
    public class GeneralJournalDraftDetailsQueries
    {
        public const string QueryInsert = @"
            INSERT INTO [dbo].[GeneralJournalDraftDetails] (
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
                [TypeId],
                [InterfaceType]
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
                @TypeId,
                @InterfaceType
            );";

        //DepartmentId = @DepartmentId,
        //        KhId = @KhId,
        public const string QueryUpdate = @"
            UPDATE [dbo].[GeneralJournalDraftDetails]
            SET
                DateOfPeriod = @DateOfPeriod,
                DocumentNo = @DocumentNo,
                DocumentDate = @DocumentDate,
                Description = @Description,
                DebitAccountId = @DebitAccountId,
                CreditAccountId = @CreditAccountId,
                Amount = @Amount,
                ObjectMasterId = @ObjectMasterId,
                TypeId = @TypeId,
                DepartmentId = @DepartmentId
            WHERE Id = @Id;";

        public const string QueryUpdateByGeneralJournalId = @"
            UPDATE [dbo].[GeneralJournalDraftDetails]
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
            DELETE FROM [dbo].[GeneralJournalDraftDetails]
            WHERE Id IN @Ids;";
        public const string QueryDeleteByGeneralJournalId = @"
            DELETE FROM [dbo].[GeneralJournalDraftDetails]
            WHERE GeneralJournalId IN @Ids;";

        public const string QueryGetAll = @"
            SELECT *
            FROM [dbo].[GeneralJournalDetails]
            WHERE ISNULL(IsDeleted, 0) = 0
            ORDER BY Created DESC;";

        public const string QueryGetListByIdGeneralJournalId = @"
           SELECT *
            FROM [dbo].[GeneralJournalDraftDetails]
            WHERE GeneralJournalId = @GeneralJournalId";
        public const string QueryGetById = @"
           SELECT *
            FROM [dbo].[GeneralJournalDraftDetails]
            WHERE Id = @Id";
    }
}
