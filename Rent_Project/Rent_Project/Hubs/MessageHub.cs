using Microsoft.AspNetCore.SignalR;
using Rent_Project.Model;

namespace Rent_Project.Hubs
{
    public class MessageHub : Hub
    {
        private readonly ILogger<MessageHub> _logger;


        public async Task SendMessage(string senderId, string receiverId, string message)
        {
            Console.WriteLine("SendMessage called");
            Console.WriteLine($"receiverId: {receiverId}");
            Console.WriteLine($"Clients.User(receiverId) found? {Clients.User(receiverId) != null}");

            try
            {
                Console.WriteLine($"SignalR: from {senderId} to {receiverId} => {message}");
                await Clients.User(receiverId).SendAsync("ReceiveMessage", senderId, message, DateTime.UtcNow);
                Console.WriteLine($"ارحمنا يارببببب");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in SignalR SendMessage: {ex.Message}");
            }
        }



        public MessageHub(ILogger<MessageHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            Console.WriteLine("محاولة الاتصال...");
            if (Context.User?.Identity?.IsAuthenticated == true)
            {
                var userId = Context.UserIdentifier;  
                Console.WriteLine($"تم المصادقة للمستخدم. معرف المستخدم: {userId}");
                await Groups.AddToGroupAsync(Context.ConnectionId, userId);
                Console.WriteLine($"🧠 Connected: {Context.ConnectionId}, User: {Context.UserIdentifier}");
            }
            else
            {
                Console.WriteLine("المستخدم غير مصادق عليه.");
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier ?? Context.ConnectionId;
            _logger.LogInformation("User disconnected: {UserId}, ConnectionId: {ConnectionId}", userId, Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }


    }
}

