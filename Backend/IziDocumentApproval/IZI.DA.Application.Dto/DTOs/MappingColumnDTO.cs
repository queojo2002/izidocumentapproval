namespace IZI.DA.Application.Dto.DTOs
{
    public class MappingColumnDTO
    {
        public Guid Id { get; set; }
        public Guid? AppId { get; set; }
        public Guid? AppFieldId { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
