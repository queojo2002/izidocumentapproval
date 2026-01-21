namespace IZI.DA.Application.Queries.Queries
{
    public class DocumentsOutgoingTextQueries
    {
        public const string QueryGetAllDocumentsOutgoingText = @"SELECT * FROM [dbo].[DocumentsOutgoingText] Where Type = @Type and IsDeleted = 0 ORDER BY Created DESC";
        public const string QueryGetListByDocumentTypeId = @"
            SELECT *
            FROM [dbo].[DocumentsOutgoingText]
            Where DocumentTypeId = @DocumentTypeId";
        //public const string QueryGetDocumentsOutgoingTextByToUserId = @"
        //                                                            SELECT 
        //                                                                d.*
        //                                                            FROM 
        //                                                                DocumentsOutgoingText d
        //                                                            INNER JOIN DocumentForwarding df
        //                                                                ON d.Id = df.DocumentId
        //                                                            WHERE 
        //                                                                df.ToUserId = @ToUserId
        //                                                                AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)
        //                                                            ORDER BY 
        //                                                                d.Created DESC;
        //                                                        ";

        public const string QueryGetDocumentsOutgoingTextByToUserId = @"
                SELECT DISTINCT d.*
                FROM DocumentsOutgoingText d
                INNER JOIN DocumentForwarding df
                    ON d.Id = df.DocumentId
                WHERE 
                    df.ToUserId = @ToUserId
                    AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)

                UNION


                SELECT DISTINCT d.*
                    FROM DocumentsOutgoingText d
                    INNER JOIN WorkflowDocumentInstances wdi
                        ON d.Id = wdi.ItemId
                    WHERE 
                        wdi.UserId = @ToUserId
                        AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)

                    ORDER BY Created DESC;
            ";


        public const string QueryGetListAllDocumentsOutgoingText = @"SELECT * FROM [dbo].[DocumentsOutgoingText] Where IsDeleted = 0 ORDER BY Created DESC";

        public const string QueryGetDocumentsOutgoingTextById = @"SELECT * FROM [dbo].[DocumentsOutgoingText] WHERE Id = @Id";

        public const string QueryInsertDocumentsOutgoingText = @"
            INSERT INTO [dbo].[DocumentsOutgoingText] 
            (
                Id, ReferenceNumber, Name, IssueDate, ExpectedDate, RegistryId, Status, 
                DocumentTypeId, ArrivalNumber, ArrivalDate,SendingDepartmentId, SendingDepartmentCode, SendingDepartmentName, SendingOtherDepartment, 
                DocumentDate, SecurityLevelId, UrgencyLevelId, BanBo, PageCount, Description, ProfileId, 
                IsDeleted, Created, Modified, CreatedById, ModifiedById, CreatedBy, 
                ModifiedBy, CreatedByFullName, ModifiedByFullName, SignerId, FormOfReceipt
            )
            VALUES
            (
                @Id, @ReferenceNumber, @Name, @IssueDate, @ExpectedDate, @RegistryId, @Status, 
                @DocumentTypeId, @ArrivalNumber, @ArrivalDate,
                @SendingDepartmentId, @SendingDepartmentCode, @SendingDepartmentName, @SendingOtherDepartment, 
                @DocumentDate, @SecurityLevelId, @UrgencyLevelId, @BanBo, @PageCount, @Description, @ProfileId, 
                @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, 
                @ModifiedBy, @CreatedByFullName, @ModifiedByFullName, @SignerId, @FormOfReceipt
            )";

        public const string QueryUpdateDocumentsOutgoingText = @"
            UPDATE [dbo].[DocumentsOutgoingText]
            SET 
                Name = @Name,
                IssueDate = @IssueDate,
                ExpectedDate = @ExpectedDate,
                RegistryId = @RegistryId,
                DocumentTypeId = @DocumentTypeId,
                ArrivalNumber = @ArrivalNumber,
                ArrivalDate = @ArrivalDate,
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
                Modified = @Modified,
                ModifiedById = @ModifiedById,
                ModifiedBy = @ModifiedBy,
                ModifiedByFullName = @ModifiedByFullName,
                SignerId = @SignerId,
                FormOfReceipt = @FormOfReceipt
            WHERE Id = @Id";

        public const string QueryUpdateDocumentByStatus = @"UPDATE [dbo].[DocumentsOutgoingText] SET Status = @Status WHERE Id = @Id";
        public const string QueryDeleteDocumentsOutgoingText = @"DELETE FROM [dbo].[DocumentsOutgoingText] WHERE Id IN @Ids";
        public const string CheckTableExists = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES  WHERE TABLE_NAME = @TableName";
        public const string QueryInsertDocumentHistories = @"
            INSERT INTO [dbo].[DocumentHistories]
            (
                Id,
                DocumentId,
                CreateById,
                Action,
                Created,
                Modified,
                Note
            )
            VALUES
            (
                @Id,
                @DocumentId,
                @CreateById,
                @Action,
                @Created,
                @Modified,
                @Note
            )";
        public const string QueryGetByHistoryByDocumentId = @"
            SELECT * 
            FROM [dbo].[DocumentHistories]
            WHERE DocumentId = @DocumentId
            ORDER BY Created DESC";

    }
}
