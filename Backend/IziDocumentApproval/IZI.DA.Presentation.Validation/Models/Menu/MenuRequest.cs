namespace IZI.DA.Presentation.Validation.Models.Menu
{
    public class MenuRequest
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public Guid? ParentId { get; set; }
    }
}
