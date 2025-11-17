using System.IO;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Rent_Project.DTO;
using Rent_Project.Model;
using Rent_Project.Repository;

namespace Rent_Project.Services
{
    public class ProposalService
    {
        private readonly ProposalRepository _proposalRepository;
        private readonly RentAppDbContext _context;

        public ProposalService(ProposalRepository proposalRepository, RentAppDbContext context)
        {
            _proposalRepository = proposalRepository;
            _context = context;

        }
        public async Task<string> AddProposal(int UserId, int PostId, ProposalDto dto)
        { 
           using var stream = new MemoryStream();
             await dto.Document.CopyToAsync(stream);
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.id == PostId);

            if (post != null && post.rental_status == 1)
            {
                return "This property has already been rented.";
            }
            var proposal = new Proposal
        {
            name = dto.name,
            Phone = dto.Phone,
            PostId = PostId,
            UserId = UserId,
            Document = stream.ToArray(),

        };


        await _proposalRepository.AddAsync(proposal);
            return "Done";
        }

    }
}
