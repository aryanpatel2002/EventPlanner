using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventPlanner.Api.Repositories;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Controllers.Admin
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUserRepository _userRepo;

        public AdminController(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        [HttpPost("promote/{userId}")]
        public async Task<IActionResult> PromoteToOrganizer(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) return NotFound();

            user.Role = UserRole.Organizer;
            await _userRepo.UpdateAsync(user);

            return Ok("Promoted to Organizer");
        }

        [HttpPost("promote-admin/{userId}")]
        [Authorize(Roles = "Organizer,Admin")] // Temporarily allow Organizers
        public async Task<IActionResult> PromoteToAdmin(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) return NotFound();

            user.Role = UserRole.Admin;
            await _userRepo.UpdateAsync(user);

            return Ok("Promoted to Admin");
        }

        [HttpPost("demote/{userId}")]
        public async Task<IActionResult> DemoteToEmployee(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) return NotFound();

            user.Role = UserRole.Employee;
            await _userRepo.UpdateAsync(user);

            return Ok("Demoted to Employee");
        }
    }
}
