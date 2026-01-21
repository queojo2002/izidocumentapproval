namespace IZI.DA.Domain.Core.Entities;

public class GeneralJournal
{
    public Guid Id { get; set; }
    public Guid? DepartmentId { get; set; }
    public DateTimeOffset DateOfPeriod { get; set; }
    public string DocumentNo { get; set; } = null!;
    public DateTimeOffset DocumentDate { get; set; }
    public string? Description { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal? Vatpercent { get; set; }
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
    public bool? Locked { get; set; }
}

