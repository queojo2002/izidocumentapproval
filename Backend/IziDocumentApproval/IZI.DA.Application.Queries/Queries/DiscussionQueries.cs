using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Queries.Queries
{
    public class DiscussionQueries
    {
        public const string InsertDocumentDiscussionMappings = @"
        INSERT INTO [dbo].[DocumentDiscussionMappings] 
            ([Id], [DocumentId], [DiscussionId], [Created], [Modified]) 
        VALUES 
            (@Id, @DocumentId, @DiscussionId, @Created, @Modified)";

        public const string UpdateDocumentDiscussionMappings = @"
        UPDATE [dbo].[DocumentDiscussionMappings]
        SET 
            [DocumentId] = @DocumentId,
            [DiscussionId] = @DiscussionId,
            [Modified] = @Modified
        WHERE [Id] = @Id";

        public const string DeleteDocumentDiscussionMappings = @"
        DELETE FROM [dbo].[DocumentDiscussionMappings]
        WHERE DocumentId = @DocumentId";

        public const string GetByIdDocumentDiscussionMappings = @"
        SELECT [Id], [DocumentId], [DiscussionId], [Created], [Modified]
        FROM [dbo].[DocumentDiscussionMappings]
        WHERE [Id] = @Id";

        public const string GetAllDocumentDiscussionMappings = @"
        SELECT [Id], [DocumentId], [DiscussionId], [Created], [Modified]
        FROM [dbo].[DocumentDiscussionMappings]";

        public const string InsertDiscussions = @"
        INSERT INTO [dbo].[Discussions]
            ([Id], [ParentDiscussionId], [Message], [Created], [Modified], 
             [CreatedById], [ModifiedById], [CreatedBy], [ModifiedBy], 
             [CreatedByFullName], [ModifiedByFullName]) 
        VALUES
            (@Id, @ParentDiscussionId, @Message, @Created, @Modified, 
             @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, 
             @CreatedByFullName, @ModifiedByFullName)";

        public const string UpdateDiscussions = @"
        UPDATE [dbo].[Discussions]
        SET
            [ParentDiscussionId] = @ParentDiscussionId,
            [Message] = @Message,
            [Modified] = @Modified,
            [ModifiedById] = @ModifiedById,
            [ModifiedBy] = @ModifiedBy,
            [ModifiedByFullName] = @ModifiedByFullName
        WHERE [Id] = @Id";

        public const string DeleteDiscussions = @"
        DELETE FROM [dbo].[Discussions]
        WHERE DocumentId = @DocumentId";

        public const string GetByIdDiscussions = @"
        SELECT [Id], [ParentDiscussionId], [Message], [Created], [Modified], 
               [CreatedById], [ModifiedById], [CreatedBy], [ModifiedBy], 
               [CreatedByFullName], [ModifiedByFullName]
        FROM [dbo].[Discussions]
        WHERE [Id] = @Id";

        public const string GetAllDiscussions = @"
        SELECT [Id], [ParentDiscussionId], [Message], [Created], [Modified], 
               [CreatedById], [ModifiedById], [CreatedBy], [ModifiedBy], 
               [CreatedByFullName], [ModifiedByFullName]
        FROM [dbo].[Discussions]";
        public const string GetDocumentDiscussions = @"
        SELECT 
            d.[Id],
            d.[ParentDiscussionId],
            d.[Message],
            d.[Created],
            d.[Modified],
            d.[CreatedById],
            d.[ModifiedById],
            d.[CreatedBy],
            d.[ModifiedBy],
            d.[CreatedByFullName],
            d.[ModifiedByFullName]
        FROM [dbo].[DocumentDiscussionMappings] ddm
        INNER JOIN [dbo].[Discussions] d
            ON ddm.[DiscussionId] = d.[Id]
        WHERE ddm.[DocumentId] = @DocumentId
        ORDER BY d.[Created] ASC";
    }
}
