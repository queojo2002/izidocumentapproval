namespace IZI.DA.Presentation.Validation.Models.DocumentTemplateData;

public class DocumentTemplateDataModel
{
    public Guid Id { get; set; }
    public int? No { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? Created { get; set; }
    public Guid? ModifiedBy { get; set; }
    public DateTime? Modified { get; set; }
    public List<Guid>? AttachmentFileIds { get; set; }
}

