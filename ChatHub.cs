using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace SignalRChat
{
    public class ChatHub:Hub
    {
        // Store connected users
        private static ConcurrentDictionary<string, string> Users
            = new ConcurrentDictionary<string, string>();
        // This Function Send message to all connected clients
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // Send message to a specific user
        public async Task SendToUser(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveMessage", message);
        }

        // Join a group (like class, room, merchant)
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        //Send to a group
        public async Task SendToGroup(string groupName, string message)
        {
            await Clients.Group(groupName).SendAsync("ReceiveMessage", message);
        }

        public override Task OnConnectedAsync()
        {
            var username = Context.GetHttpContext()?.Request.Query["username"];

            if (!string.IsNullOrEmpty(username))
            {
                Users[username] = Context.ConnectionId;
                Console.WriteLine($"{username} connected with ID {Context.ConnectionId}");
            }

            return base.OnConnectedAsync();
        }

        public async Task SendPrivateMessage(string toUser, string message)
        {
            var fromUser = Users
                .FirstOrDefault(x => x.Value == Context.ConnectionId).Key;

            if (Users.TryGetValue(toUser, out string? connectionId))
            {
                await Clients.Client(connectionId)
                    .SendAsync("ReceivePrivateMessage", fromUser, message);
            }
        }
    }
}
