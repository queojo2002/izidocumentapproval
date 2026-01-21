using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Dto.DTOs
{
    public class DocumentMappingPartnerDTO
    {
        public Guid Id { get; set; }
        public Guid? IdDocument { get; set; }
        public Guid? IdPartner { get; set; }
        public DateTime? CreateDate { get; set; }
        public Guid? CreateById { get; set; }
    }
}
