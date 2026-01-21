namespace IZI.DA.Application.Queries.Queries
{
    public class ReceivingDepartmentDocumentQueries
    {
        public const string GetAll = @"
            SELECT * 
            FROM [dbo].[ReceivingDepartmentDocuments]";

        public const string GetById = @"
            SELECT * 
            FROM [dbo].[ReceivingDepartmentDocuments]
            WHERE Id = @Id";

        public const string GetByIdDocument = @"
            SELECT * 
            FROM [dbo].[ReceivingDepartmentDocuments]
            WHERE DocumentId = @DocumentId";

        public const string Insert = @"
            INSERT INTO [dbo].[ReceivingDepartmentDocuments]
            (Id, DepartmentId, DocumentId, Status, Created, Modified)
            VALUES (@Id, @DepartmentId, @DocumentId, @Status, @Created, @Modified)";

        public const string InsertAttachmentFiles = @"
            INSERT INTO [dbo].[AttachmentFiles]
            (Id, FileName, FileDisplayName, FileUniqueName, Size, Type, Extension, Description, FileAttach, LinkDownload, NameENG, Created, Modified)
            VALUES (@Id, @FileName, @FileDisplayName, @FileUniqueName, @Size, @Type, @Extension, @Description, @FileAttach, @LinkDownload, @NameENG, @Created, @Modified)";
        public const string GetByIdAttachmentFiles = @"
            SELECT * 
            FROM [dbo].[AttachmentFiles]
            WHERE Id = @Id";
        public const string GetAllAttachmentFilesByIdDocument = @"
            SELECT 
                af.Id,
                af.FileName,
                af.FileDisplayName,
                af.FileUniqueName,
                af.Size,
                af.Type,
                af.Extension,
                af.Description,
                af.FileAttach,
                af.LinkDownload,
                af.NameENG,
                af.Created,
                af.Modified
            FROM [dbo].[AttachmentFiles] af
            INNER JOIN [dbo].[DocumentAttachmentMappings] dam
                ON af.Id = dam.AttachmentFileId
            WHERE dam.DocumentId = @DocumentId
            ";

        public const string InsertDocumentAttachmentMappings = @"
            INSERT INTO [dbo].[DocumentAttachmentMappings]
            (Id, DocumentId, AttachmentFileId, Type, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName)
            VALUES (@Id, @DocumentId, @AttachmentFileId, @Type, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

        public const string QueryDeleteDocumentAttachmentMappingsById = @"DELETE FROM [dbo].[DocumentAttachmentMappings] WHERE Id = @Id";

        public const string Update = @"
            UPDATE [dbo].[ReceivingDepartmentDocuments]
            SET DepartmentId = @DepartmentId,
                DocumentId = @DocumentId,
                Status = @Status,
                Modified = @Modified
            WHERE Id = @Id";

        public const string GetDocumentAttachmentByDocumentId = @"
                                                    SELECT 
                                                        dam.Id,
                                                        dam.DocumentId,
                                                        dam.AttachmentFileId,
                                                        dam.Created AS MappingCreated,
                                                        af.FileName,
                                                        af.FileDisplayName,
                                                        af.FileUniqueName,
                                                        af.Size,
                                                        af.Type,
                                                        af.Extension,
                                                        af.LinkDownload
                                                    FROM 
                                                        DocumentAttachmentMappings dam
                                                    INNER JOIN 
                                                        AttachmentFiles af ON dam.AttachmentFileId = af.Id
                                                    WHERE 
                                                        dam.DocumentId = @DocumentId
                                                    ORDER BY 
                                                        dam.Created DESC;";

        public const string Delete = @"
            DELETE FROM [dbo].[ReceivingDepartmentDocuments]
            WHERE DocumentId = @DocumentId";

        public const string DeleteDocumentAttachmentMappings = @"
            DELETE FROM [dbo].[DocumentAttachmentMappings]
            WHERE DocumentId = @DocumentId";
        public const string DeleteDocumentAttachment = @"
            DELETE FROM [dbo].[DocumentAttachmentMappings]
            WHERE DocumentId = @DocumentId AND AttachmentFileId = @AttachmentFileId";

        public const string DeleteAttachmentFiles = @"
            DELETE FROM [dbo].[AttachmentFiles]
            WHERE Id = @Id";
    }
}
