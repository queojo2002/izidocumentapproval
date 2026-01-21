namespace IZI.DA.Presentation.Validation.Models.PLMasterData
{
    public class PLMasterDataModel
    {
        public Guid Id { get; set; }

        public string PlCode { get; set; }

        public string PlName { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public Guid? CreatedById { get; set; }

        public Guid? ModifiedById { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public string? CreatedByFullName { get; set; }

        public string? ModifiedByFullName { get; set; }
        public bool IsDeleted { get; set; }
    }
}
