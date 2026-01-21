namespace IZI.DA.Domain.Core.Entities
{
    public class GeneralJournalsDraftByField
    {
        public Guid Id { get; set; }
        public string? GeneralJournalsDraftFieldCode { get; set; }
        public string? GeneralJournalsDraftName { get; set; }
        public string? Type { get; set; }
    }
}
