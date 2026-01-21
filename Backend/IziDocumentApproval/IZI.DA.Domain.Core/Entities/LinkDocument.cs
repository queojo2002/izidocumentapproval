using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Domain.Core.Entities
{
    public class LinkDocument
    {
        public Guid Id { get; set; }              
        public Guid? DocumentId { get; set; }     
        public string? ReferenceDocumentIds { get; set; } 
        public DateTime? CreatedDate { get; set; }
    }
}
