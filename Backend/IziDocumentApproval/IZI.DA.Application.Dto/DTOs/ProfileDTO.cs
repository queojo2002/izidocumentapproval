namespace IZI.DA.Application.Dto.DTOs
{
    public class ProfileDTO
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }
        public DateTimeOffset? Created { get; set; }
        public Guid? CreatedById { get; set; }
        public Guid? ModifiedById { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public string? CreatedByFullName { get; set; }
        public string? ModifiedByFullName { get; set; }
        //public virtual ICollection<ProfileAttachmentFileMappingDTO> ProfileAttachmentFileMappings { get; set; } = new List<ProfileAttachmentFileMappingDTO>();
    }

}
