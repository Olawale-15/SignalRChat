using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace SignalRChat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatsController : ControllerBase
    {
        private readonly IHubContext<ChatHub> _hubContext;
        public ChatsController(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        // Send message to ALL
        [HttpPost("send-to-all")]
        public async Task<IActionResult> SendMessage(
            [FromQuery] string user,
            [FromBody] string message)
        {
            await _hubContext.Clients.All
                .SendAsync("ReceiveMessage", user, message);

            return Ok("Message sent to all clients");
        }

        //  Send message to specific USER
        [HttpPost("send-to-user")]
        public async Task<IActionResult> SendToUser(
            [FromQuery] string userId,
            [FromBody] string message)
        {
            await _hubContext.Clients.User(userId)
                .SendAsync("ReceiveMessage", message);

            return Ok($"Message sent to user {userId}");
        }

        //  Join Group
        // Must pass connectionId from frontend
        [HttpPost("join-group")]
        public async Task<IActionResult> JoinGroup(
            [FromQuery] string connectionId,
            [FromQuery] string groupName)
        {
            await _hubContext.Groups
                .AddToGroupAsync(connectionId, groupName);

            return Ok($"Connection added to group {groupName}");
        }

        //  Send to Group
        [HttpPost("send-to-group")]
        public async Task<IActionResult> SendToGroup(
            [FromQuery] string groupName,
            [FromBody] string message)
        {
            await _hubContext.Clients.Group(groupName)
                .SendAsync("ReceiveMessage", message);

            return Ok($"Message sent to group {groupName}");
        }
    }
}
