using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Queries.Queries
{
    public class WorkScheduleQueries
    {
        public const string Insert = @"
            INSERT INTO WorkSchedule (Id, IdTaskManagement, IdUser, CreateDate)
            VALUES (@Id, @IdTaskManagement, @IdUser, @CreateDate)";

        public const string GetByTaskId = @"
            SELECT *
            FROM [dbo].[WorkSchedule]
            WHERE IdTaskManagement = @IdTaskManagement
            ORDER BY CreateDate DESC";

        public const string GetAll = @"
            SELECT *
            FROM [dbo].[WorkSchedule]
            ORDER BY CreateDate DESC";
    }
}
