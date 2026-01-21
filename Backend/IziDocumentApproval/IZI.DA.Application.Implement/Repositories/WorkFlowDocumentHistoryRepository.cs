using Dapper;
using DPD.HR.Application.Queries.Queries;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories
{
    public class WorkFlowDocumentHistoryRepository : IWorkFlowDocumentHistoryRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;

        #endregion

        #region ===[ Constructor ]=================================================================

        public WorkFlowDocumentHistoryRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //public Task<TemplateApi<WorkflowHistoryDTO>> GetWorkFlowHistoryByIdInstance(Guid idWorkFLowInstance, int pageNumber, int pageSize)
        //{
        //    throw new NotImplementedException();
        //}

        #endregion

        #region ===[ WorkflowStepRepository Methods ]==================================================

        public async Task<TemplateApi<WorkflowDocumentHistoryDTO>> GetWorkFlowHistoryByIdInstance(Guid idWorkFLowInstance, int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var workflowHistories = (await connection.QueryAsync<WorkflowDocumentHistory>(WorkflowDocumentHistorySqlQueries.QueryGetAllByIdWorkFlowInstance, new { WorkFlowInstanceId = idWorkFLowInstance })).ToList();

            //var timeline = BuildApprovalTimeline(workflowHistories, startLabel: "Bắt đầu quy trình").Select(x => x.Adapt<WorkflowHistoryDTO>()).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, workflowHistories.Select(u => u.Adapt<WorkflowDocumentHistoryDTO>()), workflowHistories.Count);
        }
        public async Task<TemplateApi<WorkflowHistoryStepDTO>> GetWorkFlowHistoryStepByIdInstance(Guid idWorkFLowInstance, Guid templateId, int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            var workflowSteps = (await connection.QueryAsync<WorkflowHistoryStep>(WorkflowStepSqlQueries.QueryGetWorkflowStepByTemplateId, new { TemplateId = templateId })).ToList();
            var workflowHistories = (await connection.QueryAsync<WorkflowHistoryStep>(WorkflowHistorySqlQueries.QueryGetAllStepByIdWorkFlowDocumentInstance, new { WorkFlowInstanceId = idWorkFLowInstance })).ToList();
            var workflowInstance = (await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstancesDTO>(WorkflowDocumentInstancesSqlQueries.QueryGetById, new { Id = idWorkFLowInstance }));
            var resultSteps = new List<WorkflowHistoryStep>();

            var distinctRounds = workflowHistories.Select(h => h.Round).Distinct().OrderBy(r => r).ToList();
            if (!distinctRounds.Any()) distinctRounds.Add(1);
            foreach (var round in distinctRounds)
            {
                foreach (var step in workflowSteps)
                {
                    var clone = step.Adapt<WorkflowHistoryStep>();
                    clone.Round = round;
                    var checkUserAssignment = workflowHistories.FirstOrDefault(h =>
                       h.CurrentStepId == step.CurrentStepId && h.Round == round && h.UserAssignmentId != null);
                    var history = workflowHistories.FirstOrDefault(h =>
                        h.CurrentStepId == step.CurrentStepId && h.Round == round);
                    if (checkUserAssignment != null)
                    {
                        clone.IsCompleted = checkUserAssignment.IsCompleted;
                        clone.IsAssignment = checkUserAssignment.IsAssignment;
                        clone.IsRequestToChange = checkUserAssignment.IsRequestToChange;
                        clone.IsTerminated = checkUserAssignment.IsTerminated;
                        clone.UserId = checkUserAssignment.UserId;
                        clone.UserAssignmentId = checkUserAssignment.UserAssignmentId;
                        clone.CreatedDate = checkUserAssignment.CreatedDate;
                        clone.ApprovedAt = checkUserAssignment.ApprovedAt;
                    }
                    else if (workflowInstance.CurrentStepId == step.CurrentStepId && workflowInstance.Round == round)
                    {
                        clone.IsCompleted = workflowInstance.IsCompleted;
                        clone.IsAssignment = workflowInstance.IsAssignment;
                        clone.IsRequestToChange = workflowInstance.IsRequestToChange;
                        clone.IsTerminated = workflowInstance.IsTerminated;
                        clone.UserId = workflowInstance.UserId ?? Guid.Empty;
                        clone.CreatedDate = workflowInstance.Modified;
                    }
                    else if (history != null)
                    {
                        clone.IsCompleted = history.IsCompleted;
                        clone.IsAssignment = history.IsAssignment;
                        clone.IsRequestToChange = history.IsRequestToChange;
                        clone.IsTerminated = history.IsTerminated;
                        clone.UserId = history.UserId;
                        clone.UserAssignmentId = history.UserAssignmentId;
                        clone.CreatedDate = history.CreatedDate;
                        clone.ApprovedAt = history.ApprovedAt;
                    }


                    resultSteps.Add(clone);
                }
            }
            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, resultSteps.Select(u => u.Adapt<WorkflowHistoryStepDTO>()), resultSteps.Count);
        }
        private static List<WorkflowHistory> BuildApprovalTimeline(List<WorkflowHistory> histories, string startLabel = "Bắt đầu quy trình")
        {
            var result = new List<WorkflowHistory>();

            if (histories.Count == 0)
                return result; // Không có dữ liệu thì trả về rỗng (hoặc bạn có thể chèn 1 mốc start nếu muốn)

            int round = 1;
            bool needStartForNext = true; // cần chèn start cho item đầu tiên

            for (int i = 0; i < histories.Count; i++)
            {
                var h = histories[i];

                //if (h.IsRequestToChange == false) continue;

                // Nếu đang cần chèn start cho vòng hiện tại
                if (needStartForNext)
                {
                    // Có thể lấy CreatedDate và CreatedBy từ chính record kế tiếp để “bắt đầu” khớp mốc thời gian
                    var start = MakeStartHistory(h, startLabel, round);
                    result.Add(start);
                    needStartForNext = false;
                }

                result.Add(h);

                // Nếu record này yêu cầu chỉnh sửa -> vòng mới sẽ bắt đầu từ record kế tiếp
                if (h.IsRequestToChange)
                {
                    round++;
                    h.Action = h.Action;
                    // Nếu còn phần tử kế tiếp thì chèn “Bắt đầu quy trình” trước nó
                    if (i + 1 < histories.Count)
                    {
                        var next = histories[i + 1];
                        var start = MakeStartHistory(next, startLabel, round);
                        result.Add(start);
                        // vòng mới đã được bắt đầu, không cần đặt cờ
                    }
                    else
                    {
                        // Trường hợp cuối danh sách là IsRequestToChange, không có bản ghi tiếp theo:
                        // Tùy nhu cầu: có thể CHÈN một mốc start “trống” cho vòng mới để hiển thị.
                        // Ở đây mình KHÔNG chèn để tránh dư mốc không có bước theo sau.
                    }
                }
            }

            return result;
        }

        private static WorkflowHistory MakeStartHistory(WorkflowHistory anchor, string startLabel, int round)
        {
            return new WorkflowHistory
            {
                Id = Guid.Empty,
                Created = anchor.Created,
                IsRequestToChange = false,
                UserId = anchor.UserId,
                Action = startLabel,

            };
        }
        #endregion
    }
}
