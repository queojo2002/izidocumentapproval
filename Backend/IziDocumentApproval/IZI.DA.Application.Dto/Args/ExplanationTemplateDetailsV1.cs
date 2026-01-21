namespace IZI.DA.Application.Dto.Args.Task
{
    public class ExplanationTemplateDetailV1
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public List<ExplanationTemplateDetailsV2>? ExplanationTemplateDetails { get; set; }

    }
}
