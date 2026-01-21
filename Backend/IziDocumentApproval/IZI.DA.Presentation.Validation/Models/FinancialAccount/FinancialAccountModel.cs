using IZI.DA.Application.Dto.DTOs;

namespace IZI.DA.Presentation.Validation.Models.FinancialAccount
{
    public class FinancialAccountModel
    {
        public Guid Id { get; set; }

        public Guid? ParentFinanceAccountId { get; set; }

        public string AccountNo { get; set; } = null!;

        public string? AccountName { get; set; }

        public string? Description { get; set; }

        public Guid? FinancialCodeId { get; set; }

        public Guid? FinancialCode133Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public Guid? CreatedById { get; set; }

        public Guid? ModifiedById { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public string? CreatedByFullName { get; set; }

        public string? ModifiedByFullName { get; set; }

        public List<FinancialAccountDTO>? Children { get; set; }
    }
}
