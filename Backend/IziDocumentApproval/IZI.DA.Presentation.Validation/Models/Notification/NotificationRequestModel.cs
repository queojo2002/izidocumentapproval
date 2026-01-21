namespace IZI.DA.Presentation.Validation.Models.Notification
{
    public class NotificationRequestModel
    {
        public Guid Id { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadDate { get; set; }
    }
}
