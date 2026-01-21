using IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet.Template;

namespace IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet;

public class AccountingBalanceSheetTemplateDetailDTO
{
    public Guid Id { get; set; }

    public Guid AccountingBalanceSheetTemplateId { get; set; }

    public string? Type { get; set; }

    public int Index { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? MaSo { get; set; }

    public decimal? OpeningBalance { get; set; }

    public decimal? ClosingBalances { get; set; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }

    public bool IsInternalFormula { get; set; }

    public string? ExplanationDetailName { get; set; }

    public bool IsDefault { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    public string? InternalFormulaClosingBalances { get; set; }

    public string? InternalFormulaOpeningBalances { get; set; }

    // public virtual ICollection<AccountingBalanceSheetDetailDTO> AccountingBalanceSheetDetails { get; set; } = new List<AccountingBalanceSheetDetailDTO>();

    //public virtual AccountingBalanceSheetTemplate AccountingBalanceSheetTemplate { get; set; } = null!;

    public virtual List<AccountingBalanceSheetTemplateDetailClosingBalanceMappingDTO>? AccountingBalanceSheetTemplateDetailClosingBalanceMappings { get; set; } = new List<AccountingBalanceSheetTemplateDetailClosingBalanceMappingDTO>();

    public virtual List<AccountingBalanceSheetTemplateDetailOpeningBalanceMappingDTO>? AccountingBalanceSheetTemplateDetailOpeningBalanceMappings { get; set; } = new List<AccountingBalanceSheetTemplateDetailOpeningBalanceMappingDTO>();
}

