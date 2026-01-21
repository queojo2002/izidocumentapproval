namespace IZI.DA.Application.Queries.Queries
{
    public class DocumentDraftSqlQueries
    {


        public const string QueryGetAll = @"
                    SELECT *
                    FROM DocumentsDraft
                    WHERE IsDeleted = 0
                    ORDER BY Created DESC";

        public const string QueryGetDocumentDraftById = @"
            SELECT *
            FROM [dbo].[DocumentsDraft]
            WHERE Id = @Id";

        public const string QueryInsertDocumentDraft = @"
            INSERT INTO[dbo].[DocumentsDraft]
        (
                Id, Type, ApproverId, ReferenceNumber, Name, IssueDate, ExpectedDate, RegistryId, Status,
                DocumentTypeId, ArrivalNumber, ArrivalDate, IsDirect, IsEmail, IsFax, IsPostOffice, SentBy,
                SendingDepartmentId, SendingDepartmentCode, SendingDepartmentName, SendingOtherDepartment,
                DocumentDate, SecurityLevelId, UrgencyLevelId, BanBo, PageCount, Description, ProfileId,
                CreateFromDocumentId, IsDeleted, Created, Modified, CreatedById, ModifiedById, CreatedBy,
                ModifiedBy, CreatedByFullName, ModifiedByFullName
            )
            VALUES
            (
                @Id, @Type, @ApproverId, @ReferenceNumber, @Name, @IssueDate, @ExpectedDate, @RegistryId, @Status,
                @DocumentTypeId, @ArrivalNumber, @ArrivalDate, @IsDirect, @IsEmail, @IsFax, @IsPostOffice, @SentBy,
                @SendingDepartmentId, @SendingDepartmentCode, @SendingDepartmentName, @SendingOtherDepartment,
                @DocumentDate, @SecurityLevelId, @UrgencyLevelId, @BanBo, @PageCount, @Description, @ProfileId,
                @CreateFromDocumentId, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy,
                @ModifiedBy, @CreatedByFullName, @ModifiedByFullName
            )";
        public const string QueryUpdateDocumentDraft = @"
            UPDATE [dbo].[DocumentsDraft]
            SET 
               ApproverId = @ApproverId,
                IssueDate = @IssueDate,
                ExpectedDate = @ExpectedDate,
                RegistryId = @RegistryId,
                DocumentTypeId = @DocumentTypeId,
                ArrivalNumber = @ArrivalNumber,
                ArrivalDate = @ArrivalDate,
                IsDirect = @IsDirect,
                IsEmail = @IsEmail,
                IsFax = @IsFax,
                IsPostOffice = @IsPostOffice,
                SentBy = @SentBy,
                SendingDepartmentId = @SendingDepartmentId,
                SendingDepartmentCode = @SendingDepartmentCode,
                SendingDepartmentName = @SendingDepartmentName,
                SendingOtherDepartment = @SendingOtherDepartment,
                DocumentDate = @DocumentDate,
                SecurityLevelId = @SecurityLevelId,
                UrgencyLevelId = @UrgencyLevelId,
                BanBo = @BanBo,
                PageCount = @PageCount,
                Description = @Description,
                ProfileId = @ProfileId,
                CreateFromDocumentId = @CreateFromDocumentId,
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

        public const string QueryDeleteById = @"
                    DELETE FROM DocumentsDraft
                    WHERE Id = @Id";

    }
}
