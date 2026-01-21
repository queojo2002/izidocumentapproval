namespace IZI.DA.Presentation.Validation.Models.GeneralJournals;

public class GeneralJournalsRequestAddModel
{
    public Guid? Id { get; set; }
    public DateTimeOffset DateOfPeriod { get; set; }
    public string DocumentNo { get; set; } = null!;
    public DateTimeOffset DocumentDate { get; set; }
    public string? Description { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal? Vatpercent { get; set; }
    public Guid? KhId { get; set; }
    public bool? IsEdit { get; set; }
    public List<GeneralJournalDetailModel> GeneralJournalDetails { get; set; } = new List<GeneralJournalDetailModel>();
}

public class GeneralJournalDetailModel
{
    public Guid? Id { get; set; }
    public Guid GeneralJournalId { get; set; }
    public Guid? DebitAccountId { get; set; }
    public Guid? CreditAccountId { get; set; }
    public Guid? KhId { get; set; }
    public Guid? ObjectMasterId { get; set; }
    public Guid? TypeId { get; set; }
    public DateTime DateOfPeriod { get; set; }
    public DateTime DocumentDate { get; set; }
    public string? DocumentNo { get; set; }
    public string? Description { get; set; }
    public decimal Amount { get; set; }
}