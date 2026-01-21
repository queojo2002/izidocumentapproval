namespace IZI.DA.Presentation.Validation.Models.Delegate
{
    public class DelegateModel
    {
        public Guid Id { get; set; }

        public Guid AppId { get; set; }


        public Guid FromUserId { get; set; }


        public Guid ToUserId { get; set; }


        public DateTimeOffset? FromDate { get; set; }


        public DateTimeOffset? ToDate { get; set; }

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
