namespace IZI.DA.Presentation.Validation.Models.Category
{
    public class CategoryItemModel
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
