using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Dto.DTOs.Custom
{
    public class PrintFile
    {
        public Guid Id { get; set; }
        public Guid AppId { get; set; }
        public Guid AttachmentFileId { get; set; }
        public string? FileName { get; set; }
        public string? FileDisplayName { get; set; }
        public string? FileUniqueName { get; set; }
        public int? Size { get; set; }
        public string? ContentType { get; set; }
        public string? Extension { get; set; }
    }
}
