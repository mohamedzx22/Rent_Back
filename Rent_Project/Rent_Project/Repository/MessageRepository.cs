using Rent_Project.Model;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Rent_Project.DTO;

namespace Rent_Project.Repository
{
    public class MessageRepository :IMessageRepository
    {
        
            private readonly RentAppDbContext _context;
            public MessageRepository(RentAppDbContext context) => _context = context;

            public async Task AddAsync(Message message)
            {
                await _context.Masseges.AddAsync(message);
                await _context.SaveChangesAsync();
            }

            public async Task<List<Message>> GetChatAsync(int senderId, int receiverId)
            {
                return await _context.Masseges
                    .Where(m =>
                        (m.SenderId == senderId && m.ReceiverId == receiverId) ||
                        (m.SenderId == receiverId && m.ReceiverId == senderId))
                    .OrderBy(m => m.date)
                    .ToListAsync();
            }
        public async Task<IEnumerable<Message>> GetMessagesRelatedToUser(int userId)
        {
            return await _context.Masseges
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .OrderBy(m => m.date)
                .ToListAsync();
        }
        public IEnumerable<object> GetAcceptedLandlords()
        {
            return _context.Landlords
                .Where(l => l.Status == 1)
                .Include(l => l.User) 
                .Select(l => new
                {
                    Userid=l.UserId,
                    Name = l.User.name,
                    Email = l.User.email
                })
                .ToList();
            
        }

        public async Task<List<TenantDto>> GetTenantsWhoMessagedLandlord(int landlordId)
        {
            return await _context.Masseges
                .Where(m => m.ReceiverId == landlordId)
                .Select(m => m.Sender)
                .Where(u => u.role == 3)
                .Distinct()
                .Select(u => new TenantDto { Id = u.id, Name = u.name })
                .ToListAsync();
        }



    }

}
