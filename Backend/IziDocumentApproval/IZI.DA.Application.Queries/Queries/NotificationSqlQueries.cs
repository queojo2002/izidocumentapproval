namespace IZI.DA.Application.Queries.Queries
{
    public class NotificationSqlQueries
    {
        public const string QueryInsertNotification = @"
        INSERT INTO [dbo].[Notification]
            ([Id],
             [AppId],
             [ItemId],
             [DocumentIncomingTextId],
             [DocumentInternalTextId],
             [DocumentOutgoingTextId],
             [TaskManagementId],
             [WorkflowInstanceId],
             [WorkflowDocumentInstanceId],
             [UserId],
             [Title],
             [MainContent],
             [SenderId],
             [Url],
             [IsRead],
             [CreatedDate],
             [ReadDate])
        VALUES
            (@Id, @AppId, @ItemId, @DocumentIncomingTextId, @DocumentInternalTextId, @DocumentOutgoingTextId, @TaskManagementId, @WorkflowInstanceId, @WorkflowDocumentInstanceId, @UserId, @Title, @MainContent, @SenderId, @Url, @IsRead, @CreatedDate, @ReadDate)";

        public const string QueryUpdateNotification = @"
                                        UPDATE 
                                            [dbo].[Notification] 
                                        SET 
                                            IsRead = @IsRead,
                                            ReadDate = @ReadDate
                                        WHERE Id = @Id";

        public const string QueryGetUrl = @"SELECT wt.Url
                                                                FROM [dbo].[MenuApp] wa
                                                                JOIN [dbo].[Menus] wt ON wa.MenuId = wt.Id
                                                                WHERE wa.AppId = @AppId";

        public const string GetNotificationById = @"select * from [dbo].[Notification] where Id = @Id";

        public const string AllNotification = @"select * from [dbo].[Notification] order by CreatedDate desc";

        public const string GetNotificationByUserId = @"select * from [dbo].[Notification] where UserId = @UserId order by CreatedDate desc";

        public const string QueryRemoveListNotification = @"DELETE FROM [dbo].[Notification] WHERE Id IN @Ids";

        public const string QueryRemoveAllNotificationByUserId = @"DELETE FROM [dbo].[Notification] WHERE UserId = @UserId";

        public const string QueryUpdateSeenAllNotificationByUserId = @"UPDATE [dbo].[Notification] SET IsRead = 1 WHERE UserId = @UserId";

    }
}
