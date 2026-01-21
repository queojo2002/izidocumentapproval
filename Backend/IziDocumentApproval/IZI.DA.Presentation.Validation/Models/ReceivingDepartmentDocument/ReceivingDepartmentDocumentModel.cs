using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Presentation.Validation.Models.ReceivingDepartmentDocument
{
    public class ReceivingDepartmentDocumentModel
    {
        public Guid Id { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid DocumentId { get; set; }
        public string? Status { get; set; }
        public DateTimeOffset? Created { get; set; }
        public DateTimeOffset? Modified { get; set; }
    }
}
