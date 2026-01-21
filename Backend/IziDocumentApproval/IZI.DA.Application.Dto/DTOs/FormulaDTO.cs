namespace IZI.DA.Application.Dto.DTOs
{
    public class FormulaDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public int ReportType { get; set; }

        public string? Description { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }
        public bool IsDeleted { get; set; }
    }
}
