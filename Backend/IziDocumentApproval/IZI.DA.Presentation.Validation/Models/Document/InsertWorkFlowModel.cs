using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Presentation.Validation.Models.Document
{
    public class InsertWorkFlowModel
    {
        public Guid? IdWorkflowTemplate { get; set; }
        public Guid IdDocument { get; set; }
        public int Type { get; set; }
        public Guid? ApproverId { get; set; }
        public string? Comment { get; set; }
    }
}
