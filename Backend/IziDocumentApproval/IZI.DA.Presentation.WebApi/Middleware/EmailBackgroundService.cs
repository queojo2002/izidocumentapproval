using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.Services;
using System.Threading.Channels;

namespace IZI.DA.Application.Implement.Services;
public class EmailBackgroundService : BackgroundService
{
    private readonly Channel<EmailMessage> _channel;
    private readonly IEmailService _emailService;

    public EmailBackgroundService(Channel<EmailMessage> channel, IEmailService emailService)
    {
        _channel = channel;
        _emailService = emailService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await _emailService.SendEmailAsync(message);
            }
            catch (Exception ex)
            {
                // TODO: Log hoặc retry
            }
        }
    }
}


