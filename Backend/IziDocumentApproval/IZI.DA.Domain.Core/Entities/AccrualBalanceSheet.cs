namespace IZI.DA.Domain.Core.Entities;

public partial class AccrualBalanceSheet
{
    public Guid Id { get; set; }

    public Guid? DepartmentId { get; set; }

    public string? ReferenceNumber { get; set; }

    public string Name { get; set; } = null!;

    public int? Year { get; set; }

    public string? Filter { get; set; }

    public Guid? CompanyId { get; set; }

    public string? Status { get; set; }

    public decimal? TotalOpeningDebitBalance { get; set; }

    public decimal? TotalOpeningCreditBalance { get; set; }

    public decimal? TotalDebitBalanceDuringPeriod { get; set; }

    public decimal? TotalCreditBalanceDuringPeriod { get; set; }

    public decimal? TotalClosingDebitBalance { get; set; }

    public decimal? TotalClosingCreditBalance { get; set; }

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

    public List<AccrualBalanceSheetDetail> AccrualBalanceSheetDetails { get; set; } = new List<AccrualBalanceSheetDetail>();

    public virtual Unit? Department { get; set; }
}

