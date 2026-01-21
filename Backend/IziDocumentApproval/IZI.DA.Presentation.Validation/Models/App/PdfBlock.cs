using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Presentation.Validation.Models.App
{
    public class PdfBlock
    {
        public string? Text { get; set; }
        public List<List<string>>? Table { get; set; }
        public byte[]? Image { get; set; }
    }
}
