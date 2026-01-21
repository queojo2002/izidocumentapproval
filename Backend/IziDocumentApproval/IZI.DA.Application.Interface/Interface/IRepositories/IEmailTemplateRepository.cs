using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IEmailTemplateRepository : IRepository<EmailTemplateDTO>
{
    public Task<TemplateApi<EmailTemplateDTO>> GetByTemplateCodeAsync(
        string templateCode,
        string receiverName,
        string senderName,
        string itemCode,
        string itemTitle,
        string message,
        string linkToSystem,
        string appName,
        string? nextApprover = null);


}

