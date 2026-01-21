using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Domain.Core.Entities
{
    public class PrintAttachmentMappings
    {
        public Guid Id { get; set; }

        public Guid AppId { get; set; }

        public Guid AttachmentFileId { get; set; }

        public int? Type { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public Guid? CreatedById { get; set; }

        public Guid? ModifiedById { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public string? CreatedByFullName { get; set; }

        public string? ModifiedByFullName { get; set; }

        public virtual AttachmentFile AttachmentFile { get; set; } = null!;

        public virtual TaskManagement TaskManagement { get; set; } = null!;
    }
}
