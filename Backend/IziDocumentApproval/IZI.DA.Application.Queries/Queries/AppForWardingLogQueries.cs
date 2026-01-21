using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Queries.Queries
{
    public class AppForWardingLogQueries
    {
        public const string InsertLog = @"
            INSERT INTO AppForWardingLog (Id, ItemId, CreatedAt, UpdatedAt, Action, UserName, Description, UserId)
            VALUES (@Id, @ItemId, @CreatedAt, @UpdatedAt, @Action, @UserName, @Description, @UserId)";

        public const string QueryGetAllAppLog = @"
            SELECT *
            FROM [dbo].[AppForWardingLog]
            WHERE ItemId = @ItemId
            ORDER BY CreatedAt DESC";

        public const string GetAllAppLog = @"
            SELECT *
            FROM [dbo].[AppForWardingLog]
            ORDER BY CreatedAt DESC";

    }
}
