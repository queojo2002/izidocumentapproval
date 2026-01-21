namespace IZI.DA.Domain.Core.Entities
{
    public class MappingColumn
    {
        public Guid Id { get; set; }
        public Guid? AppId { get; set; }
        public Guid? AppFieldId { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
