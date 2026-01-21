using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Dto.DTOs.Custom
{
    public class GeneralJournalsDraftRequestAdd
    {
        public Guid? Id { get; set; }
        public DateTimeOffset DateOfPeriod { get; set; }
        public string DocumentNo { get; set; } = null!;
        public DateTimeOffset DocumentDate { get; set; }
        public string? Description { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? Vatpercent { get; set; }
        public Guid? KhId { get; set; }
        public bool? IsEdit { get; set; }
        public List<GeneralJournalDraftDetailsDTO> GeneralJournalDraftrDetails { get; set; } = new List<GeneralJournalDraftDetailsDTO>();
    }
}
