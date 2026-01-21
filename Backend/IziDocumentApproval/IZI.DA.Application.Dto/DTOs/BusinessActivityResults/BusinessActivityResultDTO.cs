namespace IZI.DA.Application.Dto.DTOs.BusinessActivityResults;

public partial class BusinessActivityResultDTO
{
    public Guid Id { get; set; }

    public Guid? BusinessActivityResultTemplateId { get; set; }

    public string? ReferenceNumber { get; set; }
    public int? Year { get; set; }
    public string? Filter { get; set; }

    public Guid CompanyId { get; set; }

    public string? Name { get; set; }
    public string? Status { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public string? FileName { get; set; }
    public virtual ICollection<BusinessActivityResultDetailDTO> BusinessActivityResultDetails { get; set; } = new List<BusinessActivityResultDetailDTO>();
}

public partial class BusinessActivityResultDTOV2
{
    public Guid Id { get; set; }

    public Guid? BusinessActivityResultTemplateId { get; set; }

    public string? ReferenceNumber { get; set; }

    public int? Year { get; set; }

    public string? Filter { get; set; }

    public Guid CompanyId { get; set; }

    public string? Name { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
}