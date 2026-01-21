namespace IZI.DA.Application.Queries.Queries
{
    public static class DocumentsIncomingTextSqlQueries
    {
        public const string QueryGetAllDocumentsIncomingText = @"
            SELECT *
            FROM [dbo].[DocumentsIncomingText]
            Where Type = @Type and IsDeleted = 0
            ORDER BY Created DESC";
        public const string QueryGetListAllDocumentsIncomingText = @"
            SELECT *
            FROM [dbo].[DocumentsIncomingText]
            Where IsDeleted = 0
            ORDER BY Created DESC";
        //public const string QueryGetDocumentsIncomingTextByToUserId = @"
        //                                                            SELECT 
        //                                                                d.*
        //                                                            FROM 
        //                                                                DocumentsIncomingText d
        //                                                            INNER JOIN DocumentForwarding df
        //                                                                ON d.Id = df.DocumentId
        //                                                            WHERE 
        //                                                                df.ToUserId = @ToUserId
        //                                                                AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)
        //                                                            ORDER BY 
        //                                                                d.Created DESC;
        //                                                        ";
        public const string QueryGetDocumentsIncomingTextByToUserId = @"

    SELECT DISTINCT d.*
    FROM DocumentsIncomingText d
    INNER JOIN DocumentForwarding df
        ON d.Id = df.DocumentId
    WHERE 
        df.ToUserId = @ToUserId
        AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)

    UNION


    SELECT DISTINCT d.*
    FROM DocumentsIncomingText d
    INNER JOIN WorkflowDocumentInstances wdi
        ON d.Id = wdi.ItemId
    WHERE 
        wdi.UserId = @ToUserId
        AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)

    ORDER BY Created DESC;
";

        public const string QueryGetDocumentsIncomingTextByHandleToUserId = @"
                                                                    SELECT 
                                                                        d.*
                                                                    FROM 
                                                                        DocumentsIncomingText d
                                                                    INNER JOIN Handler df
                                                                        ON d.Id = df.DocumentId
                                                                    WHERE 
                                                                        df.ToUserId = @ToUserId
                                                                        AND (d.IsDeleted = 0 OR d.IsDeleted IS NULL)
                                                                    ORDER BY 
                                                                        d.Created DESC;
                                                                ";

        public const string QueryGetDocumentsIncomingTextById = @"SELECT * FROM [dbo].[DocumentsIncomingText] WHERE Id = @Id";

        public const string QueryInsertDocumentsIncomingText = @"
        INSERT INTO [dbo].[DocumentsIncomingText] 
        (
            Id, ReferenceNumber, Name, DurationDate, RegistryId, Status, 
            DocumentTypeId, ArrivalNumber, ArrivalDate, ContactInformation,
            SendingDepartmentId, SendingDepartmentCode, SendingDepartmentName, SendingOtherDepartment, 
            DocumentDate, SecurityLevelId, UrgencyLevelId, BanBo, PageCount, Description, ProfileId, 
            IsDeleted, Created, Modified, CreatedById, ModifiedById, CreatedBy, 
            ModifiedBy, CreatedByFullName, ModifiedByFullName, ImportanceAndUrgency, ProcessingResults, ProcessingTime,FormOfReceipt
        )
        VALUES
        (
            @Id, @ReferenceNumber, @Name, @DurationDate, @RegistryId, @Status, 
            @DocumentTypeId, @ArrivalNumber, @ArrivalDate, @ContactInformation,
            @SendingDepartmentId, @SendingDepartmentCode, @SendingDepartmentName, @SendingOtherDepartment, 
            @DocumentDate, @SecurityLevelId, @UrgencyLevelId, @BanBo, @PageCount, @Description, @ProfileId, 
            @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, 
            @ModifiedBy, @CreatedByFullName, @ModifiedByFullName, @ImportanceAndUrgency, @ProcessingResults, @ProcessingTime,@FormOfReceipt
        )";

        public const string QueryUpdateDocumentsIncomingText = @"
            UPDATE [dbo].[DocumentsIncomingText]
            SET 
                Name = @Name,
                DurationDate = @DurationDate,
                Status = @Status,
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
                ImportanceAndUrgency = @ImportanceAndUrgency,
                ProcessingResults = @ProcessingResults,
                ProcessingTime = @ProcessingTime,
                ContactInformation = @ContactInformation,
                FormOfReceipt = @FormOfReceipt
            WHERE Id = @Id";
        public const string QueryGetListByDocumentTypeId = @"
            SELECT *
            FROM [dbo].[DocumentsIncomingText]
            Where DocumentTypeId = @DocumentTypeId";
        public const string QueryUpdateDocumentsIncomingTextByStatus = @"
            UPDATE [dbo].[DocumentsIncomingText]
            SET  
                Status = @Status
            WHERE Id = @Id";

        public const string QueryDeleteDocument = @"
            DELETE FROM [dbo].[DocumentsIncomingText]
            WHERE Id IN @Ids";

        public const string CheckTableExists = @"
            SELECT COUNT(*) 
            FROM INFORMATION_SCHEMA.TABLES 
            WHERE TABLE_NAME = @TableName";

        public const string QuerySearchDocumentsIncomingText = @"
            SELECT DISTINCT d.*
            FROM [dbo].[DocumentsIncomingText] d
            WHERE d.IsDeleted = 0
              AND (@RegistryId IS NULL OR d.RegistryId = @RegistryId)
              AND (@ReferenceNumber IS NULL OR d.ReferenceNumber LIKE '%' + @ReferenceNumber + '%')
              AND (@ArrivalNumber IS NULL OR d.ArrivalNumber = @ArrivalNumber)
              AND (@DocumentTypeId IS NULL OR d.DocumentTypeId = @DocumentTypeId)
              AND (@ProfileId IS NULL OR d.ProfileId = @ProfileId)
              AND (@SecurityLevelId IS NULL OR d.SecurityLevelId = @SecurityLevelId)
              AND (@UrgencyLevelId IS NULL OR d.UrgencyLevelId = @UrgencyLevelId)
              AND (@BanBo IS NULL OR d.BanBo = @BanBo)
             AND (
                @ArrivalDateFrom IS NULL
                OR CAST(d.ArrivalDate AS DATE) >= CAST(@ArrivalDateFrom AS DATE)
            )
            AND (
                @ArrivalDateTo IS NULL
                OR CAST(d.ArrivalDate AS DATE) <= CAST(@ArrivalDateTo AS DATE)
            )
            ORDER BY d.Created DESC;
        ";
        public const string QuerySearchDocumentsInternalText = @"
            SELECT DISTINCT d.*
            FROM [dbo].[DocumentsInternalText] d
            WHERE d.IsDeleted = 0
              AND (@RegistryId IS NULL OR d.RegistryId = @RegistryId)
              AND (@ReferenceNumber IS NULL OR d.ReferenceNumber LIKE '%' + @ReferenceNumber + '%')
              AND (@DocumentTypeId IS NULL OR d.DocumentTypeId = @DocumentTypeId)
              AND (@ProfileId IS NULL OR d.ProfileId = @ProfileId)
              AND (@SecurityLevelId IS NULL OR d.SecurityLevelId = @SecurityLevelId)
              AND (@UrgencyLevelId IS NULL OR d.UrgencyLevelId = @UrgencyLevelId)
              AND (@BanBo IS NULL OR d.BanBo = @BanBo)
              AND (@ReceivingDepartments IS NULL or d.SendingDepartmentId = @ReceivingDepartments )
            ORDER BY d.Created DESC;
        ";
        public const string QuerySearchDocumentsOutgoingText = @"
            SELECT DISTINCT d.*
            FROM [dbo].[DocumentsOutgoingText] d
            WHERE d.IsDeleted = 0
              AND (@RegistryId IS NULL OR d.RegistryId = @RegistryId)
              AND (@ReferenceNumber IS NULL OR d.ReferenceNumber LIKE '%' + @ReferenceNumber + '%')
              AND (@DocumentTypeId IS NULL OR d.DocumentTypeId = @DocumentTypeId)
              AND (@ProfileId IS NULL OR d.ProfileId = @ProfileId)
              AND (@SecurityLevelId IS NULL OR d.SecurityLevelId = @SecurityLevelId)
              AND (@UrgencyLevelId IS NULL OR d.UrgencyLevelId = @UrgencyLevelId)
              AND (@BanBo IS NULL OR d.BanBo = @BanBo)
              AND (@ReceivingDepartments IS NULL or d.SendingDepartmentId = @ReceivingDepartments )
            ORDER BY d.Created DESC;
        ";
        public const string QueryGetListDocumentWithPartner = @"
            SELECT 
                c.*
            FROM [dbo].[DocumentsIncomingText] AS a
            INNER JOIN [dbo].[DocumentMappingPartner] AS b
                ON a.Id = b.IdDocument
            INNER JOIN [dbo].[Partner] AS c
                ON b.IdPartner = c.Id
            Where a.Id = @DocumentId";
    }
}
