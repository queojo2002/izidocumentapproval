namespace IZI.DA.Application.Dto.DTOs.Explanation
{
    public class ExplanationDetailDTO
    {
        public Guid Id { get; set; }


        public Guid AccountingBalanceSheetId { get; set; }

        public string Type { get; set; } = null!;

        public string? IndexCode { get; set; }


        public int Index { get; set; }

        public string? IndexName { get; set; }

        public string? Name { get; set; }

        public string? MaSo { get; set; }

        public bool? IsDeleted { get; set; }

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
