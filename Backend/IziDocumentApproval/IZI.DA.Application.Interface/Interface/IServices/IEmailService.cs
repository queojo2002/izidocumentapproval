namespace IZI.DA.Application.Interface.Interface.Services;

using IZI.DA.Application.Dto.DTOs;



public interface IEmailService
{
    public Task SendEmailAsync(EmailMessage email);

}
