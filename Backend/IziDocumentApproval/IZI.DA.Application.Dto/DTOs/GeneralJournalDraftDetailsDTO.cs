using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Dto.DTOs
{
    public class GeneralJournalDraftDetailsDTO
    {
        public Guid Id { get; set; }
        public Guid GeneralJournalId { get; set; }
        public Guid? DepartmentId { get; set; }
        public DateTime DateOfPeriod { get; set; }
        public string? DocumentNo { get; set; }
        public DateTime DocumentDate { get; set; }
        public string? Description { get; set; }
        public Guid? DebitAccountId { get; set; }
        public Guid? CreditAccountId { get; set; }
        public decimal Amount { get; set; }
        public Guid? KhId { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTimeOffset? Created { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? CreatedById { get; set; }
        public Guid? ModifiedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public string? CreatedByFullName { get; set; }
        public string? ModifiedByFullName { get; set; }
        public Guid? ObjectMasterId { get; set; }
        public Guid? TypeId { get; set; }
        public string? InterfaceType { get; set; }
    }
}
