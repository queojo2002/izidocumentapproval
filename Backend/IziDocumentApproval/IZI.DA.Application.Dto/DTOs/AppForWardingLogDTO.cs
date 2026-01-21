using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Dto.DTOs
{
    public class AppForWardingLogDTO
    {
        public Guid Id { get; set; }
        public Guid? ItemId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Action { get; set; }
        public string? UserName { get; set; }
        public string? Description { get; set; }
        public Guid? UserId { get; set; }
    }
}
