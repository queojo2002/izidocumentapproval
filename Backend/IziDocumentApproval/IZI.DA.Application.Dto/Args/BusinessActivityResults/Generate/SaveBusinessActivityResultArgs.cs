using IZI.DA.Application.Dto.DTOs.Custom;

namespace IZI.DA.Application.Dto.Args.BusinessActivityResults.Generate;

public class SaveBusinessActivityResultArgs
{
    public Guid? Id { get; set; }
    public GenerateAccrualBalanceSheetArgs? Filter { get; set; }
    public Guid BusinessActivityResultTemplateId { get; set; }
    public string? Name { get; set; }
    public List<BusinessActivityResultDetailArgs>? BusinessActivityResultDetails { get; set; } = new List<BusinessActivityResultDetailArgs>() { };
}
