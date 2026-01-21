namespace IZI.DA.Application.Dto.DTOs.CashFlow;

public partial class CashFlowTemplateDetailDTO
{
    public Guid Id { get; set; }

    public Guid CashFlowTemplateId { get; set; }
    public int Index { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? MaSo { get; set; }

    public string? ExplanationDetailName { get; set; }
    public decimal? CurrentYearBalance { get; set; }
    public decimal? PreviousYearBalance { get; set; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }
    public bool IsInternalFormula { get; set; }
    public bool IsNegative { get; set; }
    public string? InternalFormulaCurrentYearBalances { get; set; }
    public string? InternalFormulaPreviousYearBalances { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }

    //public virtual Args.Finance.CashFlows.CashFlowTemplateArgs CashFlowTemplateDtodto { get; set; } = null!;
    public virtual List<CashFlowTemplateDetailPreviousYearBalanceMappingDTO> CashFlowTemplateDetailPreviousYearBalanceMappings { get; set; } = new List<CashFlowTemplateDetailPreviousYearBalanceMappingDTO>();
    public virtual List<CashFlowTemplateDetailCurrentYearBalanceMappingDTO> CashFlowTemplateDetailCurrentYearBalanceMappings { get; set; } = new List<CashFlowTemplateDetailCurrentYearBalanceMappingDTO>();
}

public partial class GenerateCashFlowTemplateDetailDTO
{
    public Guid Id { get; set; }

    public Guid CashFlowTemplateId { get; set; }
    public int Index { get; set; }

    public string? IndexCode { get; set; }

    public string? Name { get; set; }

    public string? MaSo { get; set; }

    public string? ExplanationDetailName { get; set; }

    public decimal? CurrentYearBalance { get; set; }

    public decimal? PreviousYearBalance { get; set; }

    public string? PartOf { get; set; }

    public bool IsBold { get; set; }

    public bool IsInternalFormula { get; set; }

    public string? InternalFormulaCurrentYearBalances { get; set; }

    public string? InternalFormulaPreviousYearBalances { get; set; }

    public DateTimeOffset? Created { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? ModifiedById { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? CreatedByFullName { get; set; }

    public string? ModifiedByFullName { get; set; }
}

public class CashFlowTemplateDetailDTOInternalFormulas
{
    public Guid Id { get; set; }

    public Guid CashFlowTemplateId { get; set; }

    public int Index { get; set; }
    public string? Name { get; set; }
    public string? IndexCode { get; set; }
    public string? FullFormula => string.IsNullOrEmpty(IndexCode) ? Name : $"{IndexCode}. {Name}";
}