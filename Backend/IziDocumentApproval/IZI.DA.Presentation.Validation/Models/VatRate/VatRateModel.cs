namespace IZI.DA.Presentation.Validation.Models.VatRate
{
    public class VatRateModel
    {
        public Guid Id { get; set; }

        public string Code { get; set; }

        public decimal Rate { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }
        public bool IsDeleted { get; set; }
    }
}
