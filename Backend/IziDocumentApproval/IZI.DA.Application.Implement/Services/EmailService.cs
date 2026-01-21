using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.Services;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace IZI.DA.Application.Implement.Services;


public class EmailService : IEmailService
{
    private readonly IUserRepository _userRepository;
    //private readonly IRoleRepository _roleRepository;
    //private readonly IBCryptPasswordHasherService _bCryptPasswordHasherService;
    //private readonly IJwtProviderService _jwtProviderService;
    private readonly IConfiguration _configuration;

    public EmailService(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task SendEmailAsync(EmailMessage email)
    {
        var smtpHost = _configuration["Smtp:Host"];
        var smtpPort = int.Parse(_configuration["Smtp:Port"]);
        var smtpUser = _configuration["Smtp:Username"];
        var smtpPass = _configuration["Smtp:Password"];
        var fromEmail = _configuration["Smtp:From"];

        var mailMessage = new MailMessage
        {
            From = new MailAddress(fromEmail, "IZI Document Approval"),
            Subject = email.Subject,
            Body = email.Body,
            IsBodyHtml = true,
        };
        mailMessage.To.Add(email.To);

        if (email.Attachments != null)
        {
            foreach (var att in email.Attachments)
            {
                mailMessage.Attachments.Add(
                    new Attachment(new MemoryStream(att.FileBytes), att.FileName, att.ContentType)
                );
            }
        }

        using var smtpClient = new SmtpClient(smtpHost, smtpPort)
        {
            Credentials = new NetworkCredential(smtpUser, smtpPass),
            EnableSsl = true
        };

        await smtpClient.SendMailAsync(mailMessage);
    }

}
