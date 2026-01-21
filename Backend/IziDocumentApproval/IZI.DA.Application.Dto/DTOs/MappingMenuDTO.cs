namespace IZI.DA.Application.Dto.DTOs
{
    public class MappingMenuDTO
    {
        public Guid Id { get; set; }
        public Guid? IdMenu { get; set; }
        public int? Sort { get; set; }
        public int? TypeMenu { get; set; }
        public DateTime? Created { get; set; }
        public string? MenuName { get; set; }
        public Guid? IdParent { get; set; }
        public string? Icon { get; set; }
        public string? Url { get; set; }
        public Guid? AppId { get; set; }
        public Guid? AnalystId { get; set; }
        public MappingMenuDTO? Parent { get; set; }
        public List<MappingMenuDTO> Children { get; set; } = new List<MappingMenuDTO>();
    }
}
