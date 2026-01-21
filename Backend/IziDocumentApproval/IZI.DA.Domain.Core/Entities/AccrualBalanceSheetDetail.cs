namespace IZI.DA.Domain.Core.Entities;

public partial class AccrualBalanceSheetDetail
{
    public Guid Id { get; set; }

    public Guid AccrualBalanceSheetId { get; set; }

    public Guid? FinanceAccountId { get; set; }

    public string? AccountNo { get; set; }

    public string? AccountName { get; set; }

    public string? Description { get; set; }

    public decimal? OpeningDebitBalance { get; set; }

    public decimal? OpeningCreditBalance { get; set; }

    public decimal? DebitBalanceDuringPeriod { get; set; }

    public decimal? CreditBalanceDuringPeriod { get; set; }

    public decimal? ClosingDebitBalance { get; set; }

    public decimal? ClosingCreditBalance { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public AccrualBalanceSheet? AccrualBalanceSheet { get; set; } = null!;

    public FinancialAccount? FinanceAccount { get; set; }

    public Guid? ParentFinanceAccountId { get; set; }
}

