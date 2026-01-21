using Microsoft.AspNetCore.SignalR;

namespace IZI.DA.Application.Implement.Hubs;

public class NotificationHub : Hub
{
    //private readonly INotificationRepository _notificationRepository;


    //public NotificationHub(INotificationRepository notificationRepository)
    //{
    //    _notificationRepository = notificationRepository;
    //}

    public override async Task OnConnectedAsync()
    {
        var claims = Context.User?.Claims.ToList();

        //Console.WriteLine(Context.UserIdentifier);

        //string userIdString = claims?.FirstOrDefault(c => c.Type == "IdUser")?.Value ?? Guid.Empty.ToString();

        //if (!Guid.TryParse(userIdString, out Guid userId))
        //{
        //    Console.WriteLine("[SignalR] Không tìm thấy UserId trong JWT!");
        //    await base.OnConnectedAsync();
        //    return;
        //}

        //var templateApi = await _notificationRepository.GetAll(userId, 0, 0);


        await Clients.Caller.SendAsync("UserConnected");
    }
}

