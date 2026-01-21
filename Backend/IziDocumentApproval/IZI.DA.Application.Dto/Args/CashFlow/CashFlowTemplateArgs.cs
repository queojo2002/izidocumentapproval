namespace IZI.DA.Application.Dto.Args.CashFlow;

public partial class CashFlowTemplateArgs
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Note { get; set; }
    public virtual ICollection<CashFlowTemplateDetailArgs> CashFlowTemplateDetails { get; set; } = new List<CashFlowTemplateDetailArgs>();

}
