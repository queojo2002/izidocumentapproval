using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Dto.DTOs.Task
{
    public class WorkScheduleDTO
    {
        public Guid Id { get; set; }
        public Guid? IdTaskManagement { get; set; }
        public Guid? IdUser { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
