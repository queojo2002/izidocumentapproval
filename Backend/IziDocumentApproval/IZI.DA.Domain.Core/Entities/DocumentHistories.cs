using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Domain.Core.Entities
{
    public class DocumentHistories
    {
        public Guid Id { get; set; }
        public Guid? DocumentId { get; set; }
        public Guid? CreateById { get; set; }
        public string? Action { get; set; }
        public DateTimeOffset? Created { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public string? Note { get; set; }
    }
}
