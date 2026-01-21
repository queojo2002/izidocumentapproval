namespace IZI.DA.Domain.Core.Entities
{
    public class ExplanationTemplateMapping
    {
        public Guid Id { get; set; }
        public Guid IdReport { get; set; }
        public Guid? IdParent { get; set; }
        public Guid IdExplanationTemplate { get; set; }
        public string? Type { get; set; }
        public int Index { get; set; }
        public string? IndexCode { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? MaSo { get; set; }
        public string? ExplanationDetailName { get; set; }
        public string? PartOf { get; set; }
        public bool IsBold { get; set; }
        public DateTimeOffset? Created { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? CreatedById { get; set; }
        public Guid? ModifiedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public string? CreatedByFullName { get; set; }
        public string? ModifiedByFullName { get; set; }
        public string? RowType { get; set; }
        public string? SubTable { get; set; }

        public virtual ExplanationTemplate ExplanationTemplate { get; set; } = null!;
    }
}
