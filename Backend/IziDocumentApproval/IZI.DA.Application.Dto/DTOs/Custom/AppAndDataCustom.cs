using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Dto.DTOs.Custom;

public class AppAndDataCustom
{
    public Guid? TemplateId { get; set; }
    public dynamic Data { get; set; } = new { };
    public WorkflowInstancesDTO WorkflowInstances { get; set; } = new WorkflowInstancesDTO();
    public List<WorkflowForward>? ListWorkflowForward { get; set; } = new List<WorkflowForward>();
}


public class AppTaskStatistics
{
    public int? TotalCount { get; set; }
    public int? ProcessingCount { get; set; }
    public int? CompletedCount { get; set; }
    public int? RejectedCount { get; set; }
    public List<dynamic>? Items { get; set; }
}

