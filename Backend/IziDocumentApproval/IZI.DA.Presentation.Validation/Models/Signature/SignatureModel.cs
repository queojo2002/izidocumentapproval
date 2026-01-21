namespace IZI.DA.Presentation.Validation.Models.Signature
{
    public class SignatureModel
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string? SignatureName { get; set; }

        public byte[]? ImageFile { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public Guid? CreatedById { get; set; }

        public Guid? ModifiedById { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public string? CreatedByFullName { get; set; }

        public string? ModifiedByFullName { get; set; }

        public bool IsActive { get; set; }
        public int? TypeSignature { get; set; }
    }
}
