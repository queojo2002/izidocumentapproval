namespace IZI.DA.Application.Dto.Args.Task
{
    public class ExtendTaskArgs
    {
        public Guid TaskManagementId { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Content { get; set; }
        public int NumberOfDaysIncurred { get; set; }
        public List<Guid>? AttachmentFileIds { get; set; }
    }
}