using Rent_Project.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Rent_Project.DTO;
namespace Rent_Project.Repository
{
    public interface IMessageRepository
    {
        Task AddAsync(Message message);
        Task<List<Message>> GetChatAsync(int senderId, int receiverId);
        Task<IEnumerable<Message>> GetMessagesRelatedToUser(int userId);
        IEnumerable<object> GetAcceptedLandlords();
        Task<List<TenantDto>> GetTenantsWhoMessagedLandlord(int landlordId);

    }
}
