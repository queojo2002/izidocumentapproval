using IZI.DA.Application.Dto.DTOs.Custom;

namespace IZI.DA.Application.Dto.Args.CashFlow.Generate;


public class SaveCashFlowArgs
{
    public Guid? Id { get; set; }
    public GenerateAccrualBalanceSheetArgs? Filter { get; set; }
    public Guid CashFlowTemplateId { get; set; }
    public string? Name { get; set; }
    public List<CashFlowDetailArgs>? CashFlowDetails { get; set; } = new List<CashFlowDetailArgs>() { };
}
