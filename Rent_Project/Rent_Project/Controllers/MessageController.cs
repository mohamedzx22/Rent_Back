// Controllers/MessageController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rent_Project.DTO;
using Rent_Project.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Rent_Project.Hubs; 
namespace Rent_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly MessageService _messageService;
        private readonly IHubContext<MessageHub> _chatHubContext;
        public MessageController(MessageService messageService, IHubContext<MessageHub> chatHubContext)
        { _messageService = messageService;
        _chatHubContext = chatHubContext;
           
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] CreateMessageDto dto)
        {
            await _messageService.SendMessageAsync(dto);
            return Ok("Message sent successfully");
        }

        [HttpGet("chat/{senderId}/{receiverId}")]
        public async Task<IActionResult> GetChat(int senderId, int receiverId)
        {
            var messages = await _messageService.GetMessagesBetweenUsers(senderId, receiverId);
            return Ok(messages);
        }

        [HttpGet("chat/user/{userId}")]
        public async Task<IActionResult> GetMessagesByUser(int userId)
        {
            var messages = await _messageService.GetMessagesRelatedToUser(userId);
            return Ok(messages);
        }

        [HttpGet("tenant/accepted-landlords")]
        public IActionResult GetAcceptedLandlords()
        {
            var landlords = _messageService.GetAcceptedLandlords();
            return Ok(landlords);
        }
        [HttpGet("landlord/tenants-messaged/{landlordId}")]
        public async Task<IActionResult> GetTenantsWhoMessagedLandlord(int landlordId)
        {
            var result = await _messageService.GetTenantsWhoMessagedLandlord(landlordId);
            return Ok(result);
        }

    }
}
