namespace IZI.DA.Presentation.Validation.Models.NewFolder
{
    public class NotificationModel
    {
        public Guid Id { get; set; }
        public Guid AppId { get; set; }
        public Guid AppdataId { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; }
        public string MainContent { get; set; }
        public Guid SenderId { get; set; }
        public string Url { get; set; }

        public bool IsRead { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ReadDate { get; set; }
    }
}
