using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Dto.DTOs
{
    public class WorkflowHistoryStepDTO
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? UserAssignmentId { get; set; }
        public int Round { get;set; }
        public Guid? CurrentStepId { get; set; }
        public string? Action { get; set; }
        public DateTimeOffset? CreatedDate { get; set; }
        public DateTimeOffset? ApprovedAt { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsTerminated { get; set; }
        public bool IsRequestToChange { get; set; }
        public bool IsAssignment { get; set; }
    }
}
