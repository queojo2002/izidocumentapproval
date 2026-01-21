namespace IZI.DA.Application.Queries.Queries;

public static class AttachmentFileSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM AttachmentFiles WHERE ORDER BY CreatedDate DESC";

    public const string QueryGetById = @"SELECT * FROM AttachmentFiles WHERE Id = @Id";
    public const string QueryGetByFileName = @"SELECT * FROM AttachmentFiles WHERE FileUniqueName = N'@FileUniqueName'";

    public const string QueryInsert = @"
        INSERT INTO AttachmentFiles 
        (Id, FileName, FileDisplayName, FileUniqueName, Size, Type, Extension, Description, FileAttach, LinkDownload, NameENG, Created, Modified)
        VALUES 
        (@Id, @FileName, @FileDisplayName, @FileUniqueName, @Size, @Type, @Extension, @Description, @FileAttach, @LinkDownload, @NameENG, @Created, @Modified)";

    public const string QueryUpdate = @"
            UPDATE AttachmentFiles
            SET 
                FileName        = @FileName,
                FileDisplayName = @FileDisplayName,
                FileUniqueName  = @FileUniqueName,
                Size            = @Size,
                Type            = @Type,
                Extension       = @Extension,
                Description     = @Description,
                FileAttach      = @FileAttach,
                LinkDownload    = @LinkDownload,
                NameENG         = @NameENG,
                Modified        = @Modified
            WHERE Id = @Id";

    public const string QueryUpdateDescription = @"
            UPDATE AttachmentFiles
            SET 
                Description     = @Description
            WHERE Id = @Id";

    public const string QueryDelete = @"DELETE FROM AttachmentFiles WHERE Id = @Id";

    public const string QueryRemoveList = @"DELETE FROM AttachmentFiles WHERE Id IN @Ids";


}

