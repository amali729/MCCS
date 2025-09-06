// Hubs/ChatHub.cs
using Microsoft.AspNetCore.SignalR;

namespace MCCS1.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(int senderId, int receiverId, string content, string? audioPath)
        {
            await Clients.User(receiverId.ToString()).SendAsync("ReceiveMessage", senderId, receiverId, content, audioPath);
        }
    }
}
