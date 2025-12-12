using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EventPlanner.Api.Data;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Repositories.Impl
{
    public class EventRepository : IEventRepository
    {
        private readonly AppDbContext _db;
        public EventRepository(AppDbContext db) => _db = db;

        public async Task<Event> AddAsync(Event evt)
        {
            _db.Events.Add(evt);
            await _db.SaveChangesAsync();
            return evt;
        }

        public async Task DeleteAsync(Event evt)
        {
            _db.Events.Remove(evt);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Event>> GetAllAsync()
        {
            return await _db.Events
                .Include(e => e.Organizer)
                .Include(e => e.Guests)
                .Include(e => e.Attachments)
                .Include(e => e.Rsvps)
                    .ThenInclude(r => r.User)
                .OrderByDescending(e => e.StartAt)
                .ToListAsync();
        }

        public async Task<Event> GetByIdAsync(int id)
        {
            return await _db.Events
                .Include(e => e.Organizer)
                .Include(e => e.Guests)
                .Include(e => e.Attachments)
                .Include(e => e.Rsvps)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<Event>> GetByOrganizerAsync(int organizerId)
        {
            return await _db.Events
                .Where(e => e.OrganizerId == organizerId)
                .Include(e => e.Guests)
                .Include(e => e.Rsvps)
                .OrderByDescending(e => e.StartAt)
                .ToListAsync();
        }

        public async Task<List<Event>> GetMyEventsAsync(int userId)
        {
            var asOrganizer = _db.Events
                .Where(e => e.OrganizerId == userId);

            var asGuest = _db.Events
                .Where(e => e.Guests.Any(g => g.Email != null) && e.Guests.Any(g => g.Email == _db.Users.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefault()));

            var query = asOrganizer.Union(asGuest)
                .Include(e => e.Organizer)
                .Include(e => e.Guests)
                .Include(e => e.Rsvps)
                .OrderByDescending(e => e.StartAt);

            return await query.ToListAsync();
        }

        public async Task<List<Event>> GetUpcomingAsync(int daysAhead = 30)
        {
            var now = DateTime.UtcNow;
            var until = now.AddDays(daysAhead);
            return await _db.Events
                .Where(e => e.StartAt >= now && e.StartAt <= until)
                .Include(e => e.Organizer)
                .Include(e => e.Rsvps)
                .OrderBy(e => e.StartAt)
                .ToListAsync();
        }

        public async Task UpdateAsync(Event evt)
        {
            _db.Events.Update(evt);
            await _db.SaveChangesAsync();
        }
    }
}
