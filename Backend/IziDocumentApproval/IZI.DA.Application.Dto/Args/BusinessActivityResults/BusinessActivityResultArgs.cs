namespace IZI.DA.Application.Dto.Args.BusinessActivityResults;

public partial class BusinessActivityResultArgs
{
    public Guid? Id { get; set; }

    public Guid? BusinessActivityResultTemplateId { get; set; }

    public string? ReferenceNumber { get; set; }

    public int? Year { get; set; }

    public string? Filter { get; set; }

    public Guid CompanyId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<BusinessActivityResultDetailArgs> BusinessActivityResultDetails { get; set; } = new List<BusinessActivityResultDetailArgs>();

    public virtual BusinessActivityResultTemplateArgs? BusinessActivityResultTemplate { get; set; }
}
