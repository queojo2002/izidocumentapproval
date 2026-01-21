using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Queries.Queries
{
    public class TaskManagementLogQueries
    {
        public const string InsertLog = @"
            INSERT INTO TaskManagementLog (Id, IdTaskManagement, Action, CreateDate, CreateBy,IpAddress)
            VALUES (@Id, @IdTaskManagement, @Action, @CreateDate, @CreateBy,@IpAddress)";

        public const string QueryGetAllTaskLog = @"
            SELECT *
            FROM [dbo].[TaskManagementLog]
            WHERE IdTaskManagement = @IdTaskManagement
            ORDER BY CreateDate DESC";

        public const string GetAllTaskLog = @"
            SELECT *
            FROM [dbo].[TaskManagementLog]
            ORDER BY CreateDate DESC";
    }
}
