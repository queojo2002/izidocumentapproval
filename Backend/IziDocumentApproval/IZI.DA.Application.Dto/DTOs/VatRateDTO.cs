namespace IZI.DA.Application.Dto.DTOs
{
    public class VatRateDTO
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
