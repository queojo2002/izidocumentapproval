using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface INotificationRepository : IRepository<NotificationDTO>
    {
        Task<TemplateApi<NotificationDTO>> GetAll(Guid userId, int pageNumber, int pageSize);
        Task<TemplateApi<NotificationDTO>> RemoveListByUserId(Guid userId);
        Task<TemplateApi<NotificationDTO>> UpdateSeenAllByUserId(Guid userId);
    }
}
