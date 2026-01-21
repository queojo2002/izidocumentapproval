namespace IZI.DA.Application.Dto.DTOs
{
    public class GeneralJournalsDraftDTO
    {
        public Guid Id { get; set; }
        public Guid? DepartmentId { get; set; }
        public DateTimeOffset DateOfPeriod { get; set; }
        public string? DocumentNo { get; set; }
        public DateTimeOffset DocumentDate { get; set; }
        public string? Description { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? VATPercent { get; set; }
        public Guid? KhId { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTimeOffset? Created { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? CreatedById { get; set; }
        public Guid? ModifiedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public string? CreatedByFullName { get; set; }
        public string? ModifiedByFullName { get; set; }
        public Guid? AppId { get; set; }
        public int? Status { get; set; }
        public Guid? IdTableNew { get; set; }
        public List<GeneralJournalDraftDetailsDTO> GeneralJournalDraftrDetails { get; set; } = new List<GeneralJournalDraftDetailsDTO>();
    }
}
