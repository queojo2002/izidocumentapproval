using Microsoft.AspNetCore.SignalR;

namespace IZI.DA.Application.Implement.Hubs;

public class CommentHub : Hub
{
    public async Task JoinWork(string workId)
    {
        if (!string.IsNullOrWhiteSpace(workId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, workId);
        }
    }

    public async Task LeaveWork(string workId)
    {
        if (!string.IsNullOrWhiteSpace(workId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, workId);
        }
    }

    public async Task BroadcastCommentAdded(string workId, object comment)
    {
        await Clients.Group(workId).SendAsync("CommentAdded", new
        {
            workId,
            comment
        });
    }

    public async Task BroadcastReplyAdded(string workId, object reply)
    {
        await Clients.Group(workId).SendAsync("ReplyAdded", new
        {
            workId,
            reply
        });
    }

    public async Task BroadcastCommentUpdated(string workId, object comment)
    {
        await Clients.Group(workId).SendAsync("CommentUpdated", new
        {
            workId,
            comment
        });
    }

    public async Task BroadcastCommentLiked(string workId, Guid commentId, int likeCount)
    {
        await Clients.Group(workId).SendAsync("CommentLiked", new
        {
            workId,
            commentId,
            likeCount
        });
    }

    public async Task BroadcastCommentDeleted(string workId, Guid commentId)
    {
        await Clients.Group(workId).SendAsync("CommentDeleted", new
        {
            workId,
            commentId
        });
    }


}

