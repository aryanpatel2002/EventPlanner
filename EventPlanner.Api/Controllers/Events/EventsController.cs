using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EventPlanner.Api.Services.Interfaces;
using EventPlanner.Api.DTOs.Requests;

namespace EventPlanner.Api.Controllers.Events
{
    [ApiController]
    [Route("api/events")]
    [Authorize]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var events = await _eventService.GetAllAsync();
            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var evt = await _eventService.GetByIdAsync(id);
            if (evt == null) return NotFound();
            return Ok(evt);
        }

        [HttpPost]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> Create(CreateEventRequest req)
        {
            var evt = await _eventService.CreateAsync(req, UserId);
            return Ok(evt);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> Update(int id, UpdateEventRequest req)
        {
            var evt = await _eventService.UpdateAsync(id, req, UserId);
            return Ok(evt);
        }

        [HttpDelete]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> Delete([FromBody] DeleteEventRequest request)
        {
            if (request == null || request.EventId <= 0)
                return BadRequest("Invalid event id.");

            await _eventService.DeleteAsync(request.EventId, UserId);
            return Ok();
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _eventService.DeleteAsync(id, UserId);
            return Ok("Deleted");
        }

        [HttpPost("{id}/invite")]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> Invite(int id, [FromBody] List<string> emails)
        {
            await _eventService.InviteGuestsAsync(id, emails);
            return Ok("Invitations sent");
        }
    }
}
