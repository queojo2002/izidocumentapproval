namespace IZI.DA.Presentation.Validation.Models.UnitOfMeasure
{
    public class UnitOfMeasureModel
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }
        public bool IsDeleted { get; set; }
    }
}
