namespace IZI.DA.Application.Dto.Args.BusinessActivityResults;

public partial class BusinessActivityResultTemplateArgs
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Note { get; set; }
    public virtual ICollection<BusinessActivityResultTemplateDetailArgs> BusinessActivityResultTemplateDetails { get; set; } = new List<BusinessActivityResultTemplateDetailArgs>();
}