using IZI.DA.Application.Dto.Enums;

namespace IZI.DA.Application.Dto.Args.Task
{
    public class AssignTaskArgs
    {
        public Guid? Id { get; set; }
        public Guid? ParentTaskId { get; set; }
        public string? Name { get; set; }
        public TaskTypeEnum Type { get; set; }
        public int CriticalLevel { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public float Hour { get; set; }
        public Guid? ClassifyId { get; set; }
        public string? Content { get; set; }
        public int? PercentCompleted { get; set; }
        public bool IsCompleted { get; set; }
        public List<Guid> AttachmentFileIds { get; set; } = new List<Guid> { };
        public List<Guid> TaskDepartmentMappings { get; set; } = new List<Guid>();
        public PlanTypeEnums? PlanType { get; set; }
    }
}
