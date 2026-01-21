namespace IZI.DA.Application.Queries.Queries;

public static class TaskAttachmentMappingSqlQueries
{
    public const string QueryGetById = @"SELECT * From TaskAttachmentMappings Where Id = @Id";

    public const string QueryGetByTaskManagementId = @"
                                                    SELECT 
                                                        tam.Id,
                                                        tam.TaskManagementId as 'TaskManagementMappingId',
                                                        tam.AttachmentFileId,
                                                        tam.Created AS MappingCreated,
                                                        af.FileName,
                                                        af.FileDisplayName,
                                                        af.FileUniqueName,
                                                        af.Size,
                                                        af.Type,
                                                        af.Extension,
                                                        af.LinkDownload
                                                    FROM 
                                                        TaskAttachmentMappings tam
                                                    INNER JOIN 
                                                        AttachmentFiles af ON tam.AttachmentFileId = af.Id
                                                    WHERE 
                                                        tam.TaskManagementId = @TaskManagementId
                                                    ORDER BY 
                                                        tam.Created DESC;";

    public const string QueryInsert = @"
        INSERT INTO TaskAttachmentMappings (Id, TaskManagementId, AttachmentFileId, Type, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName)
        VALUES (@Id, @TaskManagementId, @AttachmentFileId, @Type, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName);";

    public const string QueryDelete = @"Delete From TaskAttachmentMappings Where Id = @Id";
}
