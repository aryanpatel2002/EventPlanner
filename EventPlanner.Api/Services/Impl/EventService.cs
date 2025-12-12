using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using EventPlanner.Api.DTOs.Requests;
using EventPlanner.Api.DTOs.Responses;
using EventPlanner.Api.Entities;
using EventPlanner.Api.Repositories;
using EventPlanner.Api.Services.Interfaces;

namespace EventPlanner.Api.Services.Impl
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _evRepo;
        private readonly IGuestRepository _guestRepo;
        private readonly IAttachmentRepository _attachRepo;
        private readonly IUserRepository _userRepo;
        private readonly IRsvpRepository _rsvpRepo;
        private readonly IEmailService _emailService;
        private readonly ICalendarService _calendarService;
        private readonly IMapper _mapper;

        public EventService(
            IEventRepository evRepo,
            IGuestRepository guestRepo,
            IAttachmentRepository attachRepo,
            IUserRepository userRepo,
            IRsvpRepository rsvpRepo,
            IEmailService emailService,
            ICalendarService calendarService,
            IMapper mapper)
        {
            _evRepo = evRepo;
            _guestRepo = guestRepo;
            _attachRepo = attachRepo;
            _userRepo = userRepo;
            _rsvpRepo = rsvpRepo;
            _emailService = emailService;
            _calendarService = calendarService;
            _mapper = mapper;
        }

        public async Task<EventResponse> GetByIdAsync(int id)
        {
            var evt = await _evRepo.GetByIdAsync(id);
            if (evt == null) return null;
            return _mapper.Map<EventResponse>(evt);
        }

        public async Task<List<EventResponse>> GetAllAsync()
        {
            var list = await _evRepo.GetAllAsync();
            return list.Select(e => _mapper.Map<EventResponse>(e)).ToList();
        }

        public async Task<EventResponse> CreateAsync(CreateEventRequest dto, int organizerId)
        {
            var evt = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                Location = dto.Location,
                StartAt = dto.StartAt.ToUniversalTime(),
                EndAt = dto.EndAt.ToUniversalTime(),
                IsPublic = dto.IsPublic,
                OrganizerId = organizerId,
                CreatedAt = DateTime.UtcNow
            };

            var saved = await _evRepo.AddAsync(evt);

            // add guests
            if (dto.GuestEmails != null && dto.GuestEmails.Any())
            {
                foreach (var email in dto.GuestEmails.Distinct())
                {
                    var guest = new Guest { EventId = saved.Id, Email = email, Name = email, IsExternal = true };
                    await _guestRepo.AddAsync(guest);
                }
            }

            // create on Google Calendar (if configured)
            try
            {
                var gEventId = await _calendarService.CreateCalendarEventAsync(saved, organizerId);
                if (!string.IsNullOrWhiteSpace(gEventId))
                {
                    saved.GoogleCalendarEventId = gEventId;
                    await _evRepo.UpdateAsync(saved);
                }
            }
            catch
            {
                // swallow or log; calendar failure shouldn't break creation
            }

            // Get organizer info for email
            var organizer = await _userRepo.GetByIdAsync(organizerId);
            var organizerName = organizer != null ? $"{organizer.FirstName} {organizer.LastName}" : "Event Organizer";

            var tokensBase = new Dictionary<string, string>
            {
                ["EventTitle"] = saved.Title,
                ["StartAt"] = saved.StartAt.ToString("f"),
                ["EndAt"] = saved.EndAt.ToString("f"),
                ["Location"] = saved.Location,
                ["Description"] = saved.Description ?? "",
                ["OrganizerName"] = organizerName,
                ["RsvpUrl"] = $"http://localhost:5173/events/{saved.Id}"
            };

            // Send emails to all employees
            var allEmployees = await _userRepo.GetAllAsync();
            foreach (var employee in allEmployees)
            {
                var tokens = new Dictionary<string,string>(tokensBase)
                {
                    ["RecipientName"] = $"{employee.FirstName} {employee.LastName}"
                };
                _ = _emailService.SendEventInviteAsync(saved.Id, employee.Email, $"{employee.FirstName} {employee.LastName}", tokens);
            }

            // Send invites to external guests
            if (dto.GuestEmails != null && dto.GuestEmails.Any())
            {
                foreach (var email in dto.GuestEmails.Distinct())
                {
                    var tokens = new Dictionary<string,string>(tokensBase)
                    {
                        ["RecipientName"] = email
                    };
                    _ = _emailService.SendEventInviteAsync(saved.Id, email, email, tokens);
                }
            }

            return _mapper.Map<EventResponse>(saved);
        }

        public async Task<EventResponse> UpdateAsync(int id, UpdateEventRequest dto, int userId)
        {
            var evt = await _evRepo.GetByIdAsync(id);
            if (evt == null) throw new KeyNotFoundException("Event not found");
            
            // Allow organizer or admin to update event
            var user = await _userRepo.GetByIdAsync(userId);
            if (evt.OrganizerId != userId && user?.Role != UserRole.Admin) 
                throw new UnauthorizedAccessException("Only organizer or admin can update event");

            evt.Title = dto.Title;
            evt.Description = dto.Description;
            evt.Location = dto.Location;
            evt.StartAt = dto.StartAt.ToUniversalTime();
            evt.EndAt = dto.EndAt.ToUniversalTime();
            evt.IsPublic = dto.IsPublic;
            evt.UpdatedAt = DateTime.UtcNow;

            await _evRepo.UpdateAsync(evt);

            // update Google Calendar event if present
            if (!string.IsNullOrWhiteSpace(evt.GoogleCalendarEventId))
            {
                try { await _calendarService.UpdateCalendarEventAsync(evt, userId); }
                catch { /* ignore or log */ }
            }

            // notify guests about update
            var guests = await _guestRepo.GetByEventAsync(evt.Id);
            var tokensBase = new Dictionary<string, string>
            {
                ["EventTitle"] = evt.Title,
                ["StartAt"] = evt.StartAt.ToString("f"),
                ["EndAt"] = evt.EndAt.ToString("f"),
                ["Location"] = evt.Location,
                ["Description"] = evt.Description ?? "",
                ["RsvpUrl"] = $"https://your-app/events/{evt.Id}"
            };
            foreach (var g in guests)
            {
                var tokens = new Dictionary<string,string>(tokensBase) { ["RecipientName"] = g.Email ?? g.Name ?? "Guest" };
                _ = _emailService.SendEventInviteAsync(evt.Id, g.Email, g.Name ?? g.Email, tokens);
            }

            return _mapper.Map<EventResponse>(evt);
        }

        public async Task DeleteAsync(int id, int userId)
        {
            var evt = await _evRepo.GetByIdAsync(id);
            if (evt == null) throw new KeyNotFoundException("Event not found");
            
            // Allow organizer or admin to delete event
            var user = await _userRepo.GetByIdAsync(userId);
            if (evt.OrganizerId != userId && user?.Role != UserRole.Admin) 
                throw new UnauthorizedAccessException("Only organizer or admin can delete event");

            // delete calendar event
            if (!string.IsNullOrWhiteSpace(evt.GoogleCalendarEventId))
            {
                try { await _calendarService.DeleteCalendarEventAsync(evt.GoogleCalendarEventId, evt.OrganizerId); }
                catch { /* ignore */ }
            }

            await _evRepo.DeleteAsync(evt);
        }

        public async Task InviteGuestsAsync(int eventId, IEnumerable<string> guestEmails)
        {
            var evt = await _evRepo.GetByIdAsync(eventId);
            if (evt == null) throw new KeyNotFoundException("Event not found");

            foreach (var email in guestEmails.Distinct())
            {
                var guest = new Guest { EventId = eventId, Email = email, Name = email, IsExternal = true };
                await _guestRepo.AddAsync(guest);

                var tokens = new Dictionary<string, string>
                {
                    ["RecipientName"] = email,
                    ["EventTitle"] = evt.Title,
                    ["StartAt"] = evt.StartAt.ToString("f"),
                    ["EndAt"] = evt.EndAt.ToString("f"),
                    ["Location"] = evt.Location,
                    ["Description"] = evt.Description ?? "",
                    ["RsvpUrl"] = $"https://your-app/events/{evt.Id}"
                };

                _ = _emailService.SendEventInviteAsync(evt.Id, email, email, tokens);
            }
        }
    }
}
