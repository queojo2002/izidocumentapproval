namespace IZI.DA.Application.Dto.DTOs;

public class TrialBalanceDTO
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }

    public string AccountNo { get; set; } = null!;

    public string AccountName { get; set; } = null!;

    public DateTime BalanceDate { get; set; }

    public decimal? BeginningDebit { get; set; }

    public decimal? BeginningCredit { get; set; }

    public decimal? DebitInPeriod { get; set; }

    public decimal? CreditInPeriod { get; set; }

    public decimal? EndingDebit { get; set; }

    public decimal? EndingCredit { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public Guid? CompanyId { get; set; }
}

