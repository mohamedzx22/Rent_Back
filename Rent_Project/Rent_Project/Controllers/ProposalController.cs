using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Rent_Project.DTO;
using Rent_Project.Model;
using Rent_Project.Repository;
using Rent_Project.Services;
using System.Security.Claims;

namespace Rent_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProposalController : ControllerBase
    {
        private readonly ProposalService _proposalService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IGenericRepository<Post> _postRepo;
        private readonly IGenericRepository<Proposal> _proposalRepo;
        private readonly IProposalRepository _proposalRepo_noGeneric;

        public ProposalController(ProposalService proposalService, ICurrentUserService currentUserService,
                                  IGenericRepository<Post> postRepo, IGenericRepository<Proposal> proposalRepo, IProposalRepository proposalRepo_noGeneric)
        {
            _proposalService = proposalService;
            _currentUserService = currentUserService;
            _postRepo = postRepo;
            _proposalRepo = proposalRepo;
            _proposalRepo_noGeneric = proposalRepo_noGeneric;
        }

        /////////////////////////////////////Landlord///////////////////////////////

        [Authorize(Roles = "2")]
        [HttpGet("post/{postId}")]
        public async Task<IActionResult> GetProposalsByPostId(int postId)
        {

            var post = await _postRepo.GetByIdAsync(postId);
            if (post.Landlord_id != _currentUserService.GetUserId())
                return Forbid("You are not allowed to update this post.");


            var proposals = await _proposalRepo.GetAllAsync();
            var postProposals = proposals.Where(p => p.PostId == postId).ToList();

            if (postProposals == null || postProposals.Count == 0)
            {
                return NotFound($"No proposals found for PostId {postId}");
            }

            var proposalsDto = postProposals.Select(p => new
            {
                p.name,
                p.Phone,
                p.PostId,
                p.UserId,
                Document = Convert.ToBase64String(p.Document)
            }).ToList();

            return Ok(proposalsDto);
        }


        [Authorize(Roles = "2")]
        [HttpPut("approve-proposal/{id}")]
        public async Task<IActionResult> ApproveProposal(int id)
        {
            var proposal = await _proposalRepo.GetByIdAsync(id);
            if (proposal == null)
                return NotFound("Proposal not found.");

            proposal.Status = 1;


            var post = await _postRepo.GetByIdAsync(proposal.PostId);
            if (post == null)
                return NotFound("Post associated with the proposal not found.");

            post.rental_status = 1;


            await _proposalRepo.UpdateAsync(proposal);
            await _postRepo.UpdateAsync(post);

            return Ok("Proposal approved and associated Post rental status updated successfully.");
        }

        [Authorize(Roles = "2")]
        [HttpPut("reject-proposal/{id}")]
        public async Task<IActionResult> RejectProposal(int id)
        {
            var proposal = await _proposalRepo.GetByIdAsync(id);
            if (proposal == null)
                return NotFound("Proposal not found.");

            proposal.Status = 2;


            var post = await _postRepo.GetByIdAsync(proposal.PostId);
            if (post == null)
                return NotFound("Post associated with the proposal not found.");

            post.rental_status = 0;


            await _proposalRepo.UpdateAsync(proposal);
            await _postRepo.UpdateAsync(post);

            return Ok("Proposal rejected successfully.");
        }

        [Authorize(Roles = "2")]
        [HttpGet("accepted-proposals/{postId}")]
        public async Task<IActionResult> GetAcceptedProposals(int postId)
        {
            var proposals = await _proposalRepo.GetAllAsync();
            var acceptedProposals = proposals
                .Where(p => p.PostId == postId && p.Status == 1)
                .Select(p => new
                {
                    p.name,
                    p.Phone,
                    p.PostId,
                    p.UserId,
                    Document = Convert.ToBase64String(p.Document)
                })
                .ToList();

            if (acceptedProposals == null || acceptedProposals.Count == 0)
            {
                return NotFound($"No accepted proposals found for PostId {postId}");
            }

            return Ok(acceptedProposals);
        }

        // Get all rejected proposals for a specific post
        [Authorize(Roles = "2")]
        [HttpGet("rejected-proposals/{postId}")]
        public async Task<IActionResult> GetRejectedProposals(int postId)
        {
            var proposals = await _proposalRepo.GetAllAsync();
            var rejectedProposals = proposals
                .Where(p => p.PostId == postId && p.Status == 2)
                .Select(p => new
                {
                    p.name,
                    p.Phone,
                    p.PostId,
                    p.UserId,
                    Document = Convert.ToBase64String(p.Document)
                })
                .ToList();

            if (rejectedProposals == null || rejectedProposals.Count == 0)
            {
                return NotFound($"No rejected proposals found for PostId {postId}");
            }

            return Ok(rejectedProposals);
        }

        [Authorize(Roles = "2")]
        [HttpGet("Pending_Proposals")]
        public async Task<IActionResult> GetPendingProposals()
        {
            // Get the landlordId from the _currentUserService
            var landlordId = _currentUserService.GetUserId();

            if (landlordId == null)
                return Unauthorized("Landlord ID not found in token.");

            // Get pending proposals for the logged-in landlord
            var pendingProposals = await _proposalRepo_noGeneric.GetPendingProposalsByLandlordAsync(landlordId);

            return Ok(pendingProposals);
        }

        [Authorize(Roles = "2")]
        [HttpGet("Proposal/{id}")]
        public async Task<IActionResult> GetProposalById(int id)
        {
            var landlordId = _currentUserService.GetUserId();
            if (landlordId == null)
                return Unauthorized("Landlord ID not found in token.");

            var proposal = await _proposalRepo_noGeneric.GetProposalByIdAndLandlordAsync(id, landlordId);
            if (proposal == null)
                return NotFound("Proposal not found.");

            return Ok(proposal);
        }


        /////////////////////////////////////Tenant///////////////////////////////
        [Authorize(Roles = "3")]
        [HttpGet("my-properties")]
        public async Task<IActionResult> GetMyProposedProperties()
        {
            var userId = _currentUserService.GetUserId();
            var proposals = await _proposalRepo_noGeneric.GetProposalsWithPostsAsync(userId);

            var result = proposals.Select(p => new ProposalWithPostDto
            {
                Id = p.id,
                Name = p.name,
                Phone = p.Phone,
                PostId = p.PostId,
                PostTitle = p.PostNum?.Title,
                rental_status = p.PostNum.rental_status,
                Status = p.Status,
                DocumentBase64 = Convert.ToBase64String(p.Document)
            }).ToList();

            return Ok(result);
        }

        [Authorize(Roles = "3")]
        [HttpGet("my-rejected-proposals")]
        public async Task<IActionResult> GetMyRejectedProposals()
        {
            var userId = _currentUserService.GetUserId();
            var proposals = await _proposalRepo_noGeneric.GetProposalsWithPostsAsync(userId);
            var rejectedProposals = proposals
                .Where(p => p.Status == 2)
                .Select(p => new ProposalWithPostDto
                {
                    Id = p.id,
                    Name = p.name,
                    Phone = p.Phone,
                    PostId = p.PostId,
                    PostTitle = p.PostNum?.Title,
                    rental_status = p.PostNum.rental_status,
                    Status = p.Status,
                    DocumentBase64 = Convert.ToBase64String(p.Document)
                }).ToList();

            return Ok(rejectedProposals);
        }

        [Authorize(Roles = "3")]
        [HttpGet("my-accepted-proposals")]
        public async Task<IActionResult> GetMyAcceptedProposals()
        {
            var userId = _currentUserService.GetUserId();
            var proposals = await _proposalRepo_noGeneric.GetProposalsWithPostsAsync(userId);
            var acceptedProposals = proposals
                .Where(p => p.Status == 1)
                .Select(p => new ProposalWithPostDto
                {
                    Id = p.id,
                    Name = p.name,
                    Phone = p.Phone,
                    PostId = p.PostId,
                    PostTitle = p.PostNum?.Title,
                    rental_status = p.PostNum.rental_status,
                    Status = p.Status,
                    DocumentBase64 = Convert.ToBase64String(p.Document)
                }).ToList();

            return Ok(acceptedProposals);
        }

        [Authorize(Roles = "3")]
        [HttpGet("my-pending-proposals")]
        public async Task<IActionResult> GetMyPendingProposals()
        {
            var userId = _currentUserService.GetUserId();
            var proposals = await _proposalRepo_noGeneric.GetProposalsWithPostsAsync(userId);
            var pendingProposals = proposals
                .Where(p => p.Status == 0)
                .Select(p => new ProposalWithPostDto
                {
                    Id = p.id,
                    Name = p.name,
                    Phone = p.Phone,
                    PostId = p.PostId,
                    PostTitle = p.PostNum?.Title,
                    rental_status = p.PostNum.rental_status,
                    Status = p.Status,
                    DocumentBase64 = Convert.ToBase64String(p.Document)
                }).ToList();

            return Ok(pendingProposals);
        }


        // Delete a proposal by tenant
        [Authorize(Roles = "3")]
        [HttpDelete("delete-proposal/{id}")]
        public async Task<IActionResult> DeleteProposal(int id)
        {
            var userId = _currentUserService.GetUserId();
            var proposal = await _proposalRepo.GetByIdAsync(id);

            if (proposal == null)
                return NotFound("Proposal not found.");

            if (proposal.UserId != userId)
                return Forbid("You are not allowed to delete this proposal.");

            await _proposalRepo.DeleteAsync(proposal);
            return Ok("Proposal deleted successfully.");
        }

        [Authorize(Roles = "3")]
        [HttpPost("AddProposal")]
        public async Task<IActionResult> AddProposal([FromForm] ProposalDto dto)
        {
            var UserId = _currentUserService.GetUserId();
            var result = await _proposalService.AddProposal(UserId, dto.PostId, dto);
            if (result == "Done")
                return Ok("Proposal Sent Successfully" + result);
            return BadRequest(result);
        }




    }



}

