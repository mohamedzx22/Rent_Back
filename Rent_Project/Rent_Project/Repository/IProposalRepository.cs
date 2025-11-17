using Rent_Project.DTO;
using Rent_Project.Model;

namespace Rent_Project.Repository
{
    public interface IProposalRepository : IGenericRepository<Proposal>
    {
        public Task<IEnumerable<Proposal>> GetProposalsWithPostsAsync(int userId);
        public Task<IEnumerable<ProposalWithPostDto>> GetPendingProposalsByLandlordAsync(int landlordId);
        public Task<ProposalWithPostDto> GetProposalByIdAndLandlordAsync(int id, int landlordId);

    }
}
