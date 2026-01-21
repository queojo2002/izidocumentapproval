namespace IZI.DA.Application.Dto.DTOs.Custom;

public class SearchTaskDTO
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public string? Name { get; set; }
    public string? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public Guid? MainAssigneeId { get; set; }
    public Guid? AppTaskId { get; set; }
    public List<Guid>? UserCoordinatedIds { get; set; }
}

