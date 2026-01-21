namespace IZI.DA.Application.Dto.DTOs
{
    public class TaskManagementLogDTO
    {
        public Guid Id { get; set; }

        public Guid? IdTaskManagement { get; set; }

        public string? Action { get; set; }
        public string? IpAddress { get; set; }

        public DateTime? CreateDate { get; set; }

        public Guid? CreateBy { get; set; }

    }
}
