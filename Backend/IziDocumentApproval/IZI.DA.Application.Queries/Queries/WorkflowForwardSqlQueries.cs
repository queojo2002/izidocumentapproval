namespace IZI.DA.Application.Queries.Queries
{
    public class WorkflowForwardSqlQueries
    {
        public const string QueryGetById = @"
            SELECT *
            FROM WorkflowForward
            WHERE Id = @Id";

        public const string QueryGet = @"
            SELECT *
            FROM WorkflowForward
            WHERE Id = @Id";

        public const string QueryGetByStepAndInstance = @"
            SELECT *
            FROM WorkflowForward
            WHERE
                WorkflowStepId = @WorkflowStepId
                AND WorkFlowInstanceId = @WorkFlowInstanceId
            ORDER BY CreatedDate";

        public const string QueryGetWorkflowForwardUserOk = @"
             SELECT TOP 1 *
                  FROM WorkflowForward
                  WHERE WorkFlowInstanceId = @WorkflowInstanceId
                    AND ForwardUserId = @UserId AND WorkflowStepId = @WorkflowStepId
                    AND OpinionStatus = 'Waiting'";

        public const string QueryGetByForwardUser = @"
            SELECT *
            FROM WorkflowForward
            WHERE
                WorkflowStepId = @WorkflowStepId
                AND WorkFlowInstanceId = @WorkFlowInstanceId
                AND ForwardUserId = @ForwardUserId";

        public const string QueryGetByForwardByStep = @"
            SELECT
                ws.Id           AS WorkflowStepId,
                ws.StepName     AS WorkflowStepName,
                ws.StepOrder,

                wf.Id           AS OpinionId,
                wf.ForwardUserId,
                wf.RequestUserId,
                u.FullName      AS ForwardUserName,
                wf.Opinion,
                wf.OpinionStatus,
                wf.CreatedDate,
                wf.CommentedDate
            FROM [dbo].[WorkflowForward] wf
            JOIN [dbo].[WorkflowStep] ws ON wf.WorkflowStepId = ws.Id
            JOIN [dbo].[User] u ON wf.ForwardUserId = u.Id
            WHERE wf.WorkFlowInstanceId = @WorkflowInstanceId
              AND (
            @CurrentStepOrder IS NULL
            OR ws.StepOrder <= @CurrentStepOrder
          )
            ORDER BY ws.StepOrder, wf.CommentedDate";
        public const string QueryGetByIntances = @"
            SELECT
                ws.Id                        AS WorkflowStepId,
                ISNULL(ws.StepName, N'Ý kiến') AS WorkflowStepName,
                ISNULL(ws.StepOrder, 0)       AS StepOrder,

                wf.Id                         AS OpinionId,
                wf.ForwardUserId,
                wf.RequestUserId,
                u.FullName                    AS ForwardUserName,
                wf.Opinion,
                wf.OpinionStatus,
                wf.CreatedDate,
                wf.CommentedDate
            FROM [dbo].[WorkflowForward] wf
            LEFT JOIN [dbo].[WorkflowStep] ws
                ON wf.WorkflowStepId = ws.Id   
            JOIN [dbo].[User] u
                ON wf.ForwardUserId = u.Id
            WHERE wf.WorkFlowInstanceId = @WorkflowInstanceId
              AND (
                    @CurrentStepOrder IS NULL  
                    OR ws.StepOrder <= @CurrentStepOrder
                  )
            ORDER BY
                ISNULL(ws.StepOrder, 0),
                wf.CreatedDate";

        public const string QueryInsert = @"
            INSERT INTO WorkflowForward
            (
                Id,
                WorkflowStepId,
                WorkFlowInstanceId,
                ForwardUserId,
                RequestUserId,
                Opinion,
                OpinionStatus,
                CreatedDate,
                CommentedDate
            )
            VALUES
            (
                @Id,
                @WorkflowStepId,
                @WorkFlowInstanceId,
                @ForwardUserId,
                @RequestUserId,
                @Opinion,
                @OpinionStatus,
                @CreatedDate,
                @CommentedDate
            )";

        public const string QueryUpdateOpinion = @"
            UPDATE WorkflowForward
            SET
                Opinion = @Opinion,
                OpinionStatus = @OpinionStatus,
                CommentedDate = @CommentedDate
            WHERE
                WorkflowStepId = @WorkflowStepId
                AND WorkFlowInstanceId = @WorkFlowInstanceId
                AND ForwardUserId = @ForwardUserId";

        public const string QueryDeleteByStepAndInstance = @"
            DELETE FROM WorkflowForward
            WHERE
                WorkflowStepId = @WorkflowStepId
                AND WorkFlowInstanceId = @WorkFlowInstanceId";

        public const string QueryCountPendingByStepAndInstance = @"
            SELECT COUNT(1)
            FROM WorkflowForward
            WHERE
                WorkflowStepId = @WorkflowStepId
                AND WorkFlowInstanceId = @WorkFlowInstanceId
                AND OpinionStatus = N'Pending'";
    }
}
