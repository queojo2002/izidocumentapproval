namespace IZI.DA.Presentation.Validation.Models.Explanation
{
    public class ExplanationTemplateModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? CurrencyUnit { get; set; }

        public bool IsDefault { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public Guid? CreatedById { get; set; }

        public Guid? ModifiedById { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public string? CreatedByFullName { get; set; }

        public string? ModifiedByFullName { get; set; }
    }
}
