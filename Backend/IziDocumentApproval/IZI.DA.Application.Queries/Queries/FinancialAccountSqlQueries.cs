namespace IZI.DA.Application.Queries.Queries
{
    public class FinancialAccountSqlQueries
    {
        public const string GetAllFinancialAccountsByParent = @"Select * FROM [dbo].[FinancialAccounts] Where [IsDeleted] = 0 AND [Id] NOT IN @Ids And ParentFinanceAccountId = @ParentFinanceAccountId";

        public const string GetFinancialAccountByParent = "select * from [dbo].[FinancialAccounts] Where ParentFinanceAccountId = @ParentFinanceAccountId And [IsDeleted] = 0 Order By AccountNo ASC";

        public const string GetById = @"SELECT * FROM [dbo].[FinancialAccounts] WHERE [Id] = @Id AND [IsDeleted] = 0";

        public const string GetAllFinancialAccounts = @"
            SELECT 
                *
            FROM [dbo].[FinancialAccounts]
            WHERE [IsDeleted] = 0 Order By AccountNo ASC";

        public const string GetListFinancialAccountleaf = @"
            SELECT *
            FROM [dbo].[FinancialAccounts] a
            WHERE  a.IsDeleted = 0 AND NOT EXISTS (
                SELECT 1
                FROM [dbo].[FinancialAccounts] b
                WHERE b.ParentFinanceAccountId = a.Id AND b.IsDeleted = 0
            )";

        public const string GetFinancialAccountById = @"SELECT * FROM [dbo].[FinancialAccounts] WHERE [Id] = @Id AND [IsDeleted] = 0";

        public const string InsertFinancialAccount = @"
            INSERT INTO [dbo].[FinancialAccounts]
                ([Id],
                 [ParentFinanceAccountId],
                 [AccountNo],
                 [AccountName],
                 [Description],
                 [FinancialCodeId],
                 [FinancialCode133Id],
                 [IsDeleted],
                 [Created],
                 [CreatedById],
                 [CreatedBy],
                 [CreatedByFullName])
            VALUES
                (@Id,
                 @ParentFinanceAccountId,
                 @AccountNo,
                 @AccountName,
                 @Description,
                 @FinancialCodeId,
                 @FinancialCode133Id,
                 @IsDeleted,
                 @Created,
                 @CreatedById,
                 @CreatedBy,
                 @CreatedByFullName)";

        public const string UpdateFinancialAccount = @"
            UPDATE [dbo].[FinancialAccounts]
            SET 
                [AccountNo] = @AccountNo,
                [AccountName] = @AccountName,
                [Description] = @Description,
                [FinancialCodeId] = @FinancialCodeId,
                [FinancialCode133Id] = @FinancialCode133Id,
                [Modified] = @Modified,
                [ModifiedById] = @ModifiedById,
                [ModifiedBy] = @ModifiedBy,
                [ModifiedByFullName] = @ModifiedByFullName
            WHERE [Id] = @Id";

        public const string SoftDeleteFinancialAccount = @"UPDATE [dbo].[FinancialAccounts]SET [IsDeleted] = 1 WHERE [Id] IN @Ids";

        public const string SoftDeleteFinancialAccountsByParent = @"UPDATE [dbo].[FinancialAccounts] SET [IsDeleted] = 1 WHERE [Id] NOT IN @Ids And ParentFinanceAccountId = @ParentFinanceAccountId";

        public const string HardDeleteFinancialAccount = @"DELETE FROM [dbo].[FinancialAccounts] WHERE [Id] IN @Ids";

        public const string QueryFinancialAccountParentAndChill = @"WITH ret AS(
                                            SELECT  *
                                            FROM    FinancialAccounts
                                            WHERE   ID IN @ID
                                            UNION ALL
                                            SELECT  t.*
                                            FROM    FinancialAccounts t INNER JOIN
                                                    ret r ON t.ParentFinanceAccountId = r.ID
                                    )
                                    SELECT  Id
                                    FROM ret";

        public const string GetFinancialAccountByAccountNo = @"SELECT * FROM [dbo].[FinancialAccounts] WHERE AccountNo LIKE @AccountNo AND (IsDeleted = 0 OR IsDeleted IS NULL)";

        public const string GetFinancialAccountByAccountNoExact = @"SELECT * FROM [dbo].[FinancialAccounts] WHERE AccountNo = @AccountNo AND (IsDeleted = 0 OR IsDeleted IS NULL)";

    }
}
