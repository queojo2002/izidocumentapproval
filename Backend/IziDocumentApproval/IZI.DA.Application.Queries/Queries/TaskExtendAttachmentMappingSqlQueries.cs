namespace IZI.DA.Application.Queries.Queries;

public static class TaskExtendAttachmentMappingSqlQueries
{
    public const string QueryGetByTaskExtendId = @"
        SELECT 
            tam.Id, 
            tam.TaskExtendId as 'TaskExtendMappingId', 
            tam.AttachmentFileId, 
            tam.Created AS MappingCreated, 
            af.FileName, 
            af.FileDisplayName, 
            af.FileUniqueName, 
            af.Size, 
            af.Type, 
            af.Extension 
        FROM TaskExtendAttachmentMappings tam 
        INNER JOIN AttachmentFiles af ON tam.AttachmentFileId = af.Id 
        WHERE tam.TaskExtendId = @TaskExtendId
        ORDER BY tam.Created DESC;";

    public const string QueryInsert = @"
        INSERT INTO TaskExtendAttachmentMappings (
            Id, 
            TaskExtendId, 
            AttachmentFileId, 
            Created, 
            Modified, 
            CreatedById, 
            ModifiedById, 
            CreatedBy, 
            ModifiedBy, 
            CreatedByFullName, 
            ModifiedByFullName
        ) 
        VALUES (
            @Id, 
            @TaskExtendId, 
            @AttachmentFileId, 
            @Created, 
            @Modified, 
            @CreatedById, 
            @ModifiedById, 
            @CreatedBy, 
            @ModifiedBy, 
            @CreatedByFullName, 
            @ModifiedByFullName
        );";

    public const string QueryDelete = @"
        DELETE FROM TaskExtendAttachmentMappings 
        WHERE Id = @Id;";
}