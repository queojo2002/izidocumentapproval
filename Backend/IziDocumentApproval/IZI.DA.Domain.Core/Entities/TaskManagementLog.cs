using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Domain.Core.Entities
{
    public class TaskManagementLog
    {
        public Guid Id { get; set; }

        public Guid? IdTaskManagement { get; set; }

        public string? Action { get; set; }
        public string? IpAddress { get; set; }
        public DateTime? CreateDate { get; set; }

        public Guid? CreateBy { get; set; }
    }
}
