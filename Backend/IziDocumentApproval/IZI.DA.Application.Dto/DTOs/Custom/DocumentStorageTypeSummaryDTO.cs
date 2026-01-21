namespace IZI.DA.Application.Dto.DTOs.Custom;

public class DocumentStorageTypeSummaryDTO
{
    public string? Label { get; set; }
    public string? Value { get; set; }
    public string? Icon { get; set; }
    public string? Color { get; set; }
    public int TotalFiles { get; set; } = 0;
    public double TotalSize { get; set; } = 0;
    public double UsedPercentage { get; set; } = 0;
}

public class DocumentStorageStatisticsDTO
{
    public double TotalDriveSizeGB { get; set; }
    public double FreeDriveSizeGB { get; set; }
    public List<DocumentStorageTypeSummaryDTO> Types { get; set; } = new();
}
