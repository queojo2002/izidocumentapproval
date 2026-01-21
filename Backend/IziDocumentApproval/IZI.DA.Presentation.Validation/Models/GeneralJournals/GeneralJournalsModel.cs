using IZI.DA.Application.Dto.DTOs;

namespace IZI.DA.Presentation.Validation.Models.GeneralJournals;

public class GeneralJournalsModel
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
    public List<GeneralJournalDetailDTO> GeneralJournalDetails { get; set; } = new List<GeneralJournalDetailDTO>();
}

