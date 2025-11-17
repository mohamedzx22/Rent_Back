// Services/MessageService.cs
using Microsoft.EntityFrameworkCore;
using Rent_Project.DTO;
using Rent_Project.Model;
using Rent_Project.Repository;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Rent_Project.Hubs;

namespace Rent_Project.Services
{
    public class MessageService
    {
        private readonly IMessageRepository _messageRepo;
        private readonly IHubContext<MessageHub> _hubContext;

        public MessageService(IMessageRepository messageRepo, IHubContext<MessageHub> hubContext)
        {
            _messageRepo = messageRepo;
            _hubContext = hubContext;
        }

        public async Task SendMessageAsync(CreateMessageDto dto)
        {
            var entity = new Message
            {
                SenderId = dto.SenderId,
                ReceiverId = dto.ReceiverId,
                text = EncryptionHelper.Encrypt(dto.PlainText),
                date = DateTime.UtcNow
            };
            await _messageRepo.AddAsync(entity);
            await _hubContext.Clients.User(dto.ReceiverId.ToString())
                               .SendAsync("ReceiveMessage", dto.SenderId.ToString(), dto.PlainText);
        }

        public async Task<List<MessageDto>> GetMessagesBetweenUsers(int senderId, int receiverId)
        {
            var chat = await _messageRepo.GetChatAsync(senderId, receiverId);
            return chat.Select(m => new MessageDto
            {
                PlainText = EncryptionHelper.Decrypt(m.text),
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                SentAt = m.date
            }).ToList();
        }
        public async Task<List<MessageDto>> GetMessagesRelatedToUser(int userId)
        {
            var messages = await _messageRepo.GetMessagesRelatedToUser(userId);

            return messages.Select(m => new MessageDto
            {
                PlainText = EncryptionHelper.Decrypt(m.text),
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                SentAt = m.date
            }).ToList();
        }
        public IEnumerable<object> GetAcceptedLandlords()
        {
            return _messageRepo.GetAcceptedLandlords();
        }
        public async Task<List<TenantDto>> GetTenantsWhoMessagedLandlord(int landlordId)
        {
            var users = await _messageRepo.GetTenantsWhoMessagedLandlord(landlordId);
            return users.Select(u => new TenantDto
            {
                Id = u.Id,
                Name = u.Name
            }).ToList();
        }


    }

}
