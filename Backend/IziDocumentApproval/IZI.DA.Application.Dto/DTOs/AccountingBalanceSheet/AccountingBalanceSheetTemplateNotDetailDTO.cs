namespace IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet;

public class AccountingBalanceSheetTemplateNotDetailDTO
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
    public bool IsDefault { get; set; }
    public DateTimeOffset? Created { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? ModifiedById { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public string? ModifiedByFullName { get; set; }
    // public List<AccountingBalanceSheetTemplateDetailDTO> Children { get; set; } = null;
    //public List<AccountingBalanceSheetTemplateCapitalSourceDetailDTO> AccountingBalanceSheetTemplateCapitalSourceDetails { get; set; } = null;
    //public List<AccountingBalanceSheetTemplateDetailDTO> AccountingBalanceSheetTemplateDetails { get; set; } = null;
    //public List<AccountingBalanceSheetTemplateFinancialTargetDetailDTO> AccountingBalanceSheetTemplateFinancialTargetDetails { get; set; } = null;
}

