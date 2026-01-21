namespace IZI.DA.Domain.Core.Entities;

public class AppFieldSectionField
{
    public Guid Id { get; set; }
    public Guid AppFieldSectionId { get; set; }
    public Guid AppFieldId { get; set; }
    public int Sort { get; set; }
    public DateTime CreatedAt { get; set; }
}

