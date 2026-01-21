namespace IZI.DA.Domain.Core.Entities
{
    public class VatRate
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = null!;

        public decimal Rate { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }
        public bool IsDeleted { get; set; }

    }
}
