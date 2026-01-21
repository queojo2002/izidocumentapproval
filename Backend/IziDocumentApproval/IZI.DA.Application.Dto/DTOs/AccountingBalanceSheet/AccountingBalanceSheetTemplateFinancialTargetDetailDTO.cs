namespace IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet;

public class AccountingBalanceSheetTemplateFinancialTargetDetailDTO
{
    public Guid Id { get; set; }
    public Guid Uid
    {
        get
        {
            return Id;
        }
    }
    public string? Type { get; set; }
    public Guid AccountingBalanceSheetTemplateId { get; set; }
    public Guid? ParentId { get; set; }
    public Guid? Parentuid
    {
        get
        {
            return ParentId;
        }
    }
    public int? Index { get; set; }
    public string? IndexName { get; set; }
    public string? Name { get; set; }
    public string? FinancialCode { get; set; }
    public Guid? ExplanationId { get; set; }
    public bool IsSumChildren { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
    public ICollection<AccountingBalanceSheetTemplateFinancialTargetDetailDTO> Children { get; set; } = null;
}

