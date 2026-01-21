namespace IZI.DA.Domain.Core.Entities
{
    public class GeneralJournalsDraftMapping
    {
        public Guid Id { get; set; }
        public Guid? AppId { get; set; }
        public Guid? AppFieldId { get; set; }
        public string? AppFiledKey { get; set; }
        public string? GeneralJournalsDraftByFieldCode { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? CreateUpdate { get; set; }
        public Guid? GeneralJournalsDraftByFieldId { get; set; }
    }
}
