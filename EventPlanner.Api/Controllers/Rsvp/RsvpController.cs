using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EventPlanner.Api.Services.Interfaces;
using EventPlanner.Api.DTOs.Requests;

namespace EventPlanner.Api.Controllers.Rsvp
{
    [ApiController]
    [Authorize]
    [Route("api/rsvp")]
    public class RsvpController : ControllerBase
    {
        private readonly IRsvpService _rsvpService;

        public RsvpController(IRsvpService rsvpService)
        {
            _rsvpService = rsvpService;
        }

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        [HttpPost("{eventId}")]
        public async Task<IActionResult> Respond(int eventId, RsvpRequest req)
        {
            var result = await _rsvpService.RespondAsync(eventId, UserId, req);
            return Ok(result);
        }
    }
}
