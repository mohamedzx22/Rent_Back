using Microsoft.AspNetCore.Identity;
using Rent_Project.Model;
using Microsoft.EntityFrameworkCore;
using Rent_Project.DTO;

namespace Rent_Project.Repository
{
    public class ProposalRepository : IProposalRepository
    {
        private readonly RentAppDbContext _context;

        public ProposalRepository(RentAppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Proposal>> GetAllAsync()
        {
            return await _context.Proposals.ToListAsync();
        }

        public async Task<Proposal> GetByIdAsync(int id)
        {
            return await _context.Proposals.FindAsync(id);
        }

        public async Task<Proposal> FindAsync(Func<Proposal, bool> predicate)
        {
            return _context.Proposals.FirstOrDefault(predicate);
        }

        public async Task AddAsync(Proposal entity)
        {
            await _context.Proposals.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Proposal entity)
        {
            _context.Proposals.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Proposal entity)
        {
            _context.Proposals.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Proposal>> GetProposalsWithPostsAsync(int userId)
        {
            return await _context.Proposals
                                 .Where(p => p.UserId == userId)
                                 .Include(p => p.PostNum)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<ProposalWithPostDto>> GetPendingProposalsByLandlordAsync(int landlordId)
        {
            return await _context.Proposals
                .Include(p => p.PostNum)
                .Where(p => p.PostNum.Landlord_id == landlordId && p.Status == 0)
                .Select(p => new ProposalWithPostDto
                {
                    Id = p.id,
                    Name = p.name,
                    Phone = p.Phone,
                    PostId = p.PostId,
                    PostTitle = p.PostNum.Title, // assuming Title موجودة في Post model
                    Status = p.Status,
                    DocumentBase64 = p.Document != null ? Convert.ToBase64String(p.Document) : null,
                    rental_status = p.PostNum.rental_status,// assuming RentalStatus موجود في Post model
                    Image = p.PostNum.image != null ? $"data:image/jpeg;base64,{Convert.ToBase64String(p.PostNum.image)}" : null
                })
                .ToListAsync();
        }

        public async Task<ProposalWithPostDto> GetProposalByIdAndLandlordAsync(int id, int landlordId)
        {
            var proposal = await _context.Proposals
                .Include(p => p.PostNum)
                .Where(p => p.id == id && p.PostNum.Landlord_id == landlordId)
                .Select(p => new ProposalWithPostDto
                {
                    Id = p.id,
                    Name = p.name,
                    Phone = p.Phone,
                    PostId = p.PostId,
                    PostTitle = p.PostNum.Title,
                    Status = p.Status,
                    DocumentBase64 = p.Document != null ? Convert.ToBase64String(p.Document) : null,
                    rental_status = p.PostNum.rental_status,
                    //Image = p.PostNum.image != null ? $"data:image/jpeg;base64,{Convert.ToBase64String(p.PostNum.image)}" : null,
                })
                .FirstOrDefaultAsync();  // ✅ استخدم FirstOrDefaultAsync عشان ترجّع عنصر واحد

            return proposal;
        }


    }
}

