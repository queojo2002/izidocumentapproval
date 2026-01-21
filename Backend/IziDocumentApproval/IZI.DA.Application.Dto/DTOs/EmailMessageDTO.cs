namespace IZI.DA.Application.Dto.DTOs
{

    public class EmailMessage
    {
        public string To { get; set; } = default!;
        public string Subject { get; set; } = default!;
        public string Body { get; set; } = default!;
        public List<EmailAttachment>? Attachments { get; set; }
    }

    public class EmailAttachment
    {
        public string FileName { get; set; } = default!;
        public byte[] FileBytes { get; set; } = default!;
        public string ContentType { get; set; } = default!;
    }

}
