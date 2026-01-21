using IZI.DA.Presentation.Validation.Models.Signature;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Presentation.Validation.Models.App
{
    public class ExportWordResult
    {
        public byte[] WordBytes { get; set; }=null;
        public List<SignatureInfoModel> Signatures { get; set; } = null;
    }
}
