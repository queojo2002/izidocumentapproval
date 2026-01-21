namespace IZI.DA.Application.Queries.Queries
{
    public class DocumentsInternalTextQueries
    {
        public const string QueryGetAllDocumentsInternalText = @"SELECT * FROM [dbo].[DocumentsInternalText] Where Type = @Type and IsDeleted = 0 ORDER BY Created DESC";
        public const string QueryGetListByDocumentTypeId = @"
            SELECT *
            FROM [dbo].[DocumentsInternalText]
            Where DocumentTypeId = @DocumentTypeId";
        //public const string QueryGetDocumentsInternalTextByToUserId = @"
        //                                                            SELECT 
        //                                                                d.*
        //                                                            FROM 
        //                                                                DocumentsInternalText d
        //                                                            INNER JOIN DocumentForwarding df
        //                                                                ON d.Id = df.DocumentId
        //                                                            WHERE 
        //                                                                df.ToUserId = @ToUserId
        //                                                                AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)
        //                                                            ORDER BY 
        //                                                                d.Created DESC;
        //                                                        ";
        public const string QueryGetDocumentsInternalTextByToUserId = @"
            SELECT DISTINCT d.*
            FROM DocumentsInternalText d
            INNER JOIN DocumentForwarding df
                ON d.Id = df.DocumentId
            WHERE 
                df.ToUserId = @ToUserId
                AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)

            UNION

            SELECT DISTINCT d.*
            FROM DocumentsInternalText d
            INNER JOIN WorkflowDocumentInstances wdi
                ON d.Id = wdi.ItemId
            WHERE 
                wdi.UserId = @ToUserId
                AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)

            ORDER BY d.Created DESC;
        ";

        public const string QueryGetDocumentsInternalTextByHanleToUserId = @"
                                                                    SELECT 
                                                                        d.*
                                                                    FROM 
                                                                        DocumentsInternalText d
                                                                    INNER JOIN DocumentForwarding df
                                                                        ON d.Id = df.DocumentId
                                                                    WHERE 
                                                                        df.ToUserId = @ToUserId
                                                                        AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)
                                                                    ORDER BY 
                                                                        d.Created DESC;
                                                                ";
        public const string QueryGetListAllDocumentsInternalText = @"SELECT * FROM [dbo].[DocumentsInternalText] Where IsDeleted = 0 ORDER BY Created DESC";

        public const string QueryGetDocumentsInternalTextById = @"SELECT * FROM [dbo].[DocumentsInternalText] WHERE Id = @Id";

        public const string QueryInsertDocumentsInternalText = @"
            INSERT INTO [dbo].[DocumentsInternalText]
            (
                Id, ProfileId, SecurityLevelId, UrgencyLevelId, ReferenceNumber, Name,
                IssueDate, ExpectedDate, RegistryId, Status, DocumentTypeId,
                SendingDepartmentId, SendingDepartmentCode, SendingDepartmentName, SendingOtherDepartment,
                DocumentDate, BanBo, PageCount, Description, IsDeleted,
                ImportanceAndUrgency, ProcessingResults, ProcessingTime, Created, Modified,
                CreatedById, ModifiedById, CreatedBy, ModifiedBy,
                CreatedByFullName, ModifiedByFullName, FormOfReceipt, AppId,ItemId,KeyDocument
            )
            VALUES
            (
                @Id, @ProfileId, @SecurityLevelId, @UrgencyLevelId, @ReferenceNumber, @Name,
                @IssueDate, @ExpectedDate, @RegistryId, @Status, @DocumentTypeId,
                @SendingDepartmentId, @SendingDepartmentCode, @SendingDepartmentName, @SendingOtherDepartment,
                @DocumentDate, @BanBo, @PageCount, @Description, @IsDeleted,
                @ImportanceAndUrgency, @ProcessingResults, @ProcessingTime, @Created, @Modified,
                @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy,
                @CreatedByFullName, @ModifiedByFullName, @FormOfReceipt,@AppId,@ItemId,@KeyDocument
            )";

        public const string QueryUpdateDocumentsInternalText = @"
    UPDATE [dbo].[DocumentsInternalText]
    SET
        ProfileId = @ProfileId,
        SecurityLevelId = @SecurityLevelId,
        UrgencyLevelId = @UrgencyLevelId,
        ReferenceNumber = @ReferenceNumber,
        Name = @Name,
        IssueDate = @IssueDate,
        ExpectedDate = @ExpectedDate,
        RegistryId = @RegistryId,
        Status = @Status,
        DocumentTypeId = @DocumentTypeId,
        SendingDepartmentId = @SendingDepartmentId,
        SendingDepartmentCode = @SendingDepartmentCode,
        SendingDepartmentName = @SendingDepartmentName,
        SendingOtherDepartment = @SendingOtherDepartment,
        DocumentDate = @DocumentDate,
        BanBo = @BanBo,
        PageCount = @PageCount,
        Description = @Description,
        ImportanceAndUrgency = @ImportanceAndUrgency,
        ProcessingResults = @ProcessingResults,
        ProcessingTime = @ProcessingTime,
        Modified = @Modified,
        ModifiedById = @ModifiedById,
        ModifiedBy = @ModifiedBy,
        ModifiedByFullName = @ModifiedByFullName,
        FormOfReceipt = @FormOfReceipt
    WHERE Id = @Id";


        public const string QueryUpdateDocumentByStatus = @"UPDATE [dbo].[DocumentsInternalText] SET Status = @Status WHERE Id = @Id";
        public const string QueryDeleteDocumentsInternalText = @"DELETE FROM [dbo].[DocumentsInternalText] WHERE Id IN @Ids";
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
