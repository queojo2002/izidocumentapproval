namespace IZI.DA.Presentation.Validation.Models.WorkflowApp
{
    public class WorkflowAppModel
    {
        public Guid Id { get; set; }
        public Guid AppId { get; set; }
        public Guid TemplateId { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsSignature { get; set; }
    }
}
