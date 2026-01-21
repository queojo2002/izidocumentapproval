using System.ComponentModel.DataAnnotations;

namespace IZI.DA.Application.Dto.Args;

public class AccountingBalanceSheetTemplateArgs
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    [Required]
    public string? Type { get; set; }
    [Required]
    public List<AccountingBalanceSheetTemplateDetailArgs> AccountingBalanceSheetTemplateDetail { get; set; } = new List<AccountingBalanceSheetTemplateDetailArgs> { };
}

