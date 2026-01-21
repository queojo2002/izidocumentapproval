namespace IZI.DA.Domain.Core.Entities
{
    public class Formula
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public int ReportType { get; set; }

        public string? Description { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }
        public bool IsDeleted { get; set; }

    }
}
