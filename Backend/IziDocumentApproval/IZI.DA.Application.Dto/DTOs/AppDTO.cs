using IZI.DA.Application.Dto.DTOs.Custom;

namespace IZI.DA.Application.Dto.DTOs;

public class AppDTO
{
    public Guid Id { get; set; }
    public string? AppCode { get; set; }
    public string? AppName { get; set; }
    public string? Prefix { get; set; }
    public string? Description { get; set; }
    public short Status { get; set; }
    public bool HasAttachment { get; set; }
    public bool HasWorkflowConfig { get; set; }
    public bool IsAllowSelectDataWhenLinked { get; set; }
    public bool IsAllowAddFileWhenInWorkflow { get; set; }
    public short Type { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool? IsDeleted { get; set; }
    public bool? IsMapping { get; set; }
    public Guid? WorkflowTemplateId { get; set; }
    public bool IsWorkflowConfigured { get; set; }
    public bool IsBlockPage { get; set; }
    public string? Url { get; set; }
    public List<AppFieldDTO>? AppFields { get; set; }
    public List<AppFieldWithSections>? AppFieldsWithSections { get; set; }

}

