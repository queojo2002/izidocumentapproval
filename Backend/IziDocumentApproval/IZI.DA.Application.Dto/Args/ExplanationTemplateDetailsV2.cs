namespace IZI.DA.Application.Dto.Args
{
    public class ExplanationTemplateDetailsV2
    {
        public Guid? Id { get; set; }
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
        public bool Isitali { get; set; }
        public bool IsBold { get; set; }
        public string? RowType { get; set; }
        public string? SubTable { get; set; }


    }
}
