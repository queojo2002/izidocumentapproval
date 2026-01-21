namespace IZI.DA.Application.Implement.Services;

using IZI.DA.Application.Dto.DTOs;
using System.Threading.Channels;

public interface IEmailQueueService
{
    void QueueEmail(string to, string subject, string body);
}

public class EmailQueueService : IEmailQueueService
{
    private readonly Channel<EmailMessage> _channel;

    public EmailQueueService(Channel<EmailMessage> channel)
    {
        _channel = channel;
    }

    public void QueueEmail(string to, string subject, string body)
    {
        var message = new EmailMessage { To = to, Subject = subject, Body = body };
        _channel.Writer.TryWrite(message);
    }
}

