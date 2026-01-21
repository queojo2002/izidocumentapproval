using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Presentation.Validation.Models.AppForwarding
{
    public class AppForwardingModel
    {
        public Guid Id { get; set; }
        public Guid AppId { get; set; }
        public Guid? FromUserId { get; set; }
        public List<Guid>? ToUserId { get; set; }
        public DateTimeOffset? Created { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? CreatedById { get; set; }
        public Guid? ModifiedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public string? CreatedByFullName { get; set; }
        public string? ModifiedByFullName { get; set; }
        public int? Type { get; set; }
        public Guid? IdTableNew { get; set; }
    }
}
