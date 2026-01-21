using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Presentation.Validation.Models.LinkDocument
{
    public class LinkDocumentModel
    {
        public Guid Id { get; set; }
        public Guid? DocumentId { get; set; }
        public List<string>? ReferenceDocumentIds { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
