namespace IZI.DA.Application.Dto.Args.Task
{
    public class ApproveExtendTaskArgs
    {
        public Guid TaskManagementId { get; set; }
        public DateTime? ApproverExtendToDate { get; set; }
        public string? ApproverNote { get; set; }
        public bool IsApproved { get; set; }
    }
}