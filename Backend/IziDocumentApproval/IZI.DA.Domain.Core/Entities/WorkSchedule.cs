using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Domain.Core.Entities
{
    public class WorkSchedule
    {
        public Guid Id { get; set; }
        public Guid? IdTaskManagement { get; set; }
        public Guid? IdUser { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
