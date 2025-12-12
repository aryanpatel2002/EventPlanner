using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventPlanner.Api.Repositories;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Controllers.Guests
{
    [ApiController]
    [Route("api/guests")]
    [Authorize]
    public class GuestsController : ControllerBase
    {
        private readonly IGuestRepository _guestRepo;
        private readonly IEventRepository _eventRepo;

        public GuestsController(IGuestRepository guestRepo, IEventRepository eventRepo)
        {
            _guestRepo = guestRepo;
            _eventRepo = eventRepo;
        }

        [HttpPost]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> AddGuest([FromBody] AddGuestRequest req)
        {
            var evt = await _eventRepo.GetByIdAsync(req.EventId);
            if (evt == null) return NotFound("Event not found");

            var guest = new Guest 
            { 
                EventId = req.EventId, 
                Email = req.Email, 
                Name = req.Name ?? req.Email, 
                IsExternal = true 
            };
            
            await _guestRepo.AddAsync(guest);
            return Ok(guest);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> UpdateGuest(int id, [FromBody] UpdateGuestRequest req)
        {
            var guest = await _guestRepo.GetByIdAsync(id);
            if (guest == null) return NotFound();

            guest.Email = req.Email;
            guest.Name = req.Name ?? req.Email;
            await _guestRepo.UpdateAsync(guest);
            
            return Ok(guest);
        }

        [HttpGet]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> GetAllGuests()
        {
            var guests = await _guestRepo.GetAllAsync();
            return Ok(guests);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await _guestRepo.GetByIdAsync(id);
            if (guest == null) return NotFound();

            await _guestRepo.DeleteAsync(guest);
            return Ok("Guest removed");
        }
    }

    public class AddGuestRequest
    {
        public int EventId { get; set; }
        public string Email { get; set; }
        public string? Name { get; set; }
    }

    public class UpdateGuestRequest
    {
        public string Email { get; set; }
        public string? Name { get; set; }
    }
}