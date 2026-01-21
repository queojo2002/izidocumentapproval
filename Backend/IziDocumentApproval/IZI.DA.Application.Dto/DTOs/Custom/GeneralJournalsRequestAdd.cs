namespace IZI.DA.Application.Dto.DTOs.Custom;

public class GeneralJournalsRequestAdd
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
    public List<GeneralJournalDetailDTO> GeneralJournalDetails { get; set; } = new List<GeneralJournalDetailDTO>();
}

