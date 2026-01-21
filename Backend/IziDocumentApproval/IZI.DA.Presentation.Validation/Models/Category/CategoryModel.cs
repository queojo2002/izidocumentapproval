namespace IZI.DA.Presentation.Validation.Models.Category
{
    public class CategoryModel
    {
        public Guid Id { get; set; }
        public string? CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public string? Description { get; set; }
        public short Status { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
