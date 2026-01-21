using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Presentation.Validation.Models.Document
{
    public class SearchDocumentRequest
    {
        public Guid? ReceivingDepartments { get; set; }
        public Guid? RegistryId { get; set; }
        public Guid? DocumentTypeId { get; set; }
        public string? ArrivalNumber { get; set; }
        public Guid? ProfileId { get; set; }
        public string? ReferenceNumber { get; set; }
        public Guid? SecurityLevelId { get; set; }
        public Guid? UrgencyLevelId { get; set; }
        public int? BanBo { get; set; }
        public DateTime? ArrivalDateFrom { get; set; }
        public DateTime? ArrivalDateTo { get; set; }
        public int Type { get; set; }
    }
}
