namespace IZI.DA.Domain.Core.Entities;

public class Analyst
{
    public Guid Id { get; set; }
    public Guid AppId { get; set; }
    public string? AnalystName { get; set; }
    public string? AnalystCode { get; set; }
    public string? Description { get; set; }
    public int Type { get; set; }
    public int Status { get; set; }
    public Guid CreatedBy { get; set; }
    public Guid UpdatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedAt { get; set; }
}
