namespace IZI.DA.Presentation.Validation.Models.GeneralInformation
{
    public class GeneralInformationModel
    {
        public Guid Id { get; set; }

        public string OrganizationName { get; set; }
        public string? TaxCode { get; set; }
        public string? BankAccount { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? WorkingTime { get; set; }
        public string? Copyright { get; set; }
        public byte[]? Logo { get; set; }
        public byte[]? Favicon { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public Guid? CreatedById { get; set; }

        public Guid? ModifiedById { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public string? CreatedByFullName { get; set; }

        public string? ModifiedByFullName { get; set; }
    }
}
