namespace IZI.DA.Application.Queries.Queries;

public static class DocumentTemplateDataQueries
{
    public const string QueryInsert = @"
            INSERT INTO [dbo].[DocumentTemplateData]
                ([Id]
                ,[IdAttachmentFile]
                ,[No]
                ,[Name]
                ,[Description]
                ,[Created]
                ,[Modified]
                ,[CreatedBy]
                ,[ModifiedBy])
            VALUES
                (@Id, @IdAttachmentFile, @No, @Name, @Description, @Created, @Modified, @CreatedBy, @ModifiedBy)";

    public const string QueryUpdate = @"
            UPDATE [dbo].[DocumentTemplateData]
            SET 
                [No] = @No,
                [Name] = @Name,
                [Description] = @Description,
                [IdAttachmentFile] = @IdAttachmentFile,
                [Modified] = @Modified,
                [ModifiedBy] = @ModifiedBy
            WHERE [Id] = @Id";

    public const string QueryDelete = @"DELETE FROM [dbo].[DocumentTemplateData] WHERE Id IN @Ids";

    public const string QueryGetById = @"SELECT * FROM [dbo].[DocumentTemplateData] WHERE Id = @Id";

    public const string QueryGetAll = @"SELECT * FROM [dbo].[DocumentTemplateData] ORDER BY [Created] DESC";
}

