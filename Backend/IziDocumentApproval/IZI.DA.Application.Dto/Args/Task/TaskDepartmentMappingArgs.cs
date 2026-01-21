namespace IZI.DA.Application.Dto.Args.Task
{
    public class TaskDepartmentMappingArgs
    {
        public Guid? DepartmentId { get; set; }
        public Guid? UserId { get; set; }
        public bool? IsProcessed { get; set; }
        public bool? IsCoordinated { get; set; }
        public bool? IsViewed { get; set; }
    }
}
