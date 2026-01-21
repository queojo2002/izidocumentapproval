namespace IZI.DA.Domain.Core.Entities
{
    public class ReceivingDepartmentDocument
    {
        public Guid Id { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid DocumentId { get; set; }
        public string? Status { get; set; }
        public DateTimeOffset? Created { get; set; }
        public DateTimeOffset? Modified { get; set; }

    }
}
