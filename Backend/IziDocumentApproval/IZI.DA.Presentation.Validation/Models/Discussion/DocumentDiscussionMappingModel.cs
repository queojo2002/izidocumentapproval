using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Presentation.Validation.Models.Discussion
{
    public class DocumentDiscussionMappingModel
    {
        public Guid Id { get; set; }

        public Guid DocumentId { get; set; }

        public Guid DiscussionId { get; set; }

        public DateTimeOffset? Created { get; set; }

        public DateTimeOffset? Modified { get; set; }
    }
}
