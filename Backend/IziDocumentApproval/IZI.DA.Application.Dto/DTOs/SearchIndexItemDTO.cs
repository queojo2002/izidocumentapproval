namespace IZI.DA.Application.Dto.DTOs
{
    public class SearchIndexItemDTO
    {
        public Guid Id { get; set; }
        public Guid? IdSearch { get; set; }
        public string? Module { get; set; }
        public string? Title { get; set; }
        public string? Contents { get; set; }
        public string? Extra { get; set; }
        public string? Path { get; set; }
    }
}
