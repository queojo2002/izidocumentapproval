namespace IZI.DA.Application.Dto.Args;

public class GeneralJournalDetailSearchArgs
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? ObjectMasterId { get; set; }
    public DateTime? FromDateOfPeriod { get; set; }
    public DateTime? ToDateOfPeriod { get; set; }
    public DateTime? FromDocumentDate { get; set; }
    public DateTime? ToDocumentDate { get; set; }
    public string? DocumentNo { get; set; }
    public string? DebitAccounts { get; set; }
    public string? CreditAccounts { get; set; }
}

