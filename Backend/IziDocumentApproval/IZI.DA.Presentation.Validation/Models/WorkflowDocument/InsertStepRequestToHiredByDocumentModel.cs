namespace IZI.DA.Presentation.Validation.Models.WorkflowDocument
{
    public class InsertStepRequestToHiredByDocumentModel
    {
        public Guid ItemId { get; set; }
        public Guid userId { get; set; }
        public string Message { get; set; } = String.Empty;
        public string TypeDocument { get; set; }
    }
}
