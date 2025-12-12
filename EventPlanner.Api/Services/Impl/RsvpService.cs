using System;
using System.Threading.Tasks;
using AutoMapper;
using EventPlanner.Api.DTOs.Requests;
using EventPlanner.Api.DTOs.Responses;
using EventPlanner.Api.Entities;
using EventPlanner.Api.Repositories;
using EventPlanner.Api.Services.Interfaces;

namespace EventPlanner.Api.Services.Impl
{
    public class RsvpService : IRsvpService
    {
        private readonly IRsvpRepository _rsvpRepo;
        private readonly IEventRepository _eventRepo;
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

        public RsvpService(
            IRsvpRepository rsvpRepo,
            IEventRepository eventRepo,
            IUserRepository userRepo,
            IMapper mapper,
            IEmailService emailService)
        {
            _rsvpRepo = rsvpRepo;
            _eventRepo = eventRepo;
            _userRepo = userRepo;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<RsvpResponse> RespondAsync(int eventId, int userId, RsvpRequest request)
        {
            var evt = await _eventRepo.GetByIdAsync(eventId);
            if (evt == null) throw new KeyNotFoundException("Event not found");

            var existing = await _rsvpRepo.GetByEventAndUserAsync(eventId, userId);
            if (existing == null)
            {
                existing = new Rsvp
                {
                    EventId = eventId,
                    UserId = userId,
                    Status = request.Status,
                    Note = request.Note,
                    RespondedAt = DateTime.UtcNow
                };
                await _rsvpRepo.AddAsync(existing);
            }
            else
            {
                existing.Status = request.Status;
                existing.Note = request.Note;
                existing.RespondedAt = DateTime.UtcNow;
                await _rsvpRepo.UpdateAsync(existing);
            }

            // Notify organizer about RSVP (optional)
            try
            {
                var user = await _userRepo.GetByIdAsync(userId);
                var organizer = await _userRepo.GetByIdAsync(evt.OrganizerId);

                var tokens = new System.Collections.Generic.Dictionary<string, string>
                {
                    ["EventTitle"] = evt.Title,
                    ["RecipientName"] = organizer.Email ?? "Organizer",
                    ["UserName"] = user?.Email ?? "Unknown",
                    ["RsvpStatus"] = existing.Status.ToString(),
                    ["RsvpNote"] = existing.Note ?? ""
                };

                _ = _emailService.SendEmailAsync(organizer.Email, organizer.FirstName + " " + organizer.LastName,
                    $"RSVP: {evt.Title} - {existing.Status}", $"RSVP by {user.Email}: {existing.Status}");
            }
            catch { /* ignore errors */ }

            return _mapper.Map<RsvpResponse>(existing);
        }
    }
}
