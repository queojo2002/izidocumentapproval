namespace IZI.DA.Presentation.Validation.Models.WorkFlow
{
    public class SendWorkflowOpinionRequest
    {
        public Guid AppId { get; set; }
        public Guid ItemId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
