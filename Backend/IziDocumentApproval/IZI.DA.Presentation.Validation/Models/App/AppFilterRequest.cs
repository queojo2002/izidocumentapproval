namespace IZI.DA.Presentation.Validation.Models.App;

public class AppFilterRequest
{
    public Guid AppId { get; set; }
    public string? TableName { get; set; }
    public int? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? Year { get; set; }
    public short? Type { get; set; }
}

