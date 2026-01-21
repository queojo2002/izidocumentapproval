using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Presentation.Validation.Models.AttachmentFile
{
    public class AttachmentFileRequest
    {
        public string? FileName { get; set; } = null;
        public string? FileUniqueName { get; set; }
        public Guid? DocumentId { get; set; }
        public Guid? AttachmentId { get; set; }
    }
}
