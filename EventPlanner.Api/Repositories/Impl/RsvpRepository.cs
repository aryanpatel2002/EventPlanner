using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EventPlanner.Api.Data;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Repositories.Impl
{
    public class RsvpRepository : IRsvpRepository
    {
        private readonly AppDbContext _db;
        public RsvpRepository(AppDbContext db) => _db = db;

        public async Task<Rsvp> AddAsync(Rsvp rsvp)
        {
            _db.Rsvps.Add(rsvp);
            await _db.SaveChangesAsync();
            return rsvp;
        }

        public async Task DeleteAsync(Rsvp rsvp)
        {
            _db.Rsvps.Remove(rsvp);
            await _db.SaveChangesAsync();
        }

        public async Task<Rsvp> GetByIdAsync(int id)
        {
            return await _db.Rsvps
                .Include(r => r.User)
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Rsvp> GetByEventAndUserAsync(int eventId, int userId)
        {
            return await _db.Rsvps
                .FirstOrDefaultAsync(r => r.EventId == eventId && r.UserId == userId);
        }

        public async Task<List<Rsvp>> GetByEventAsync(int eventId)
        {
            return await _db.Rsvps
                .Where(r => r.EventId == eventId)
                .Include(r => r.User)
                .OrderByDescending(r => r.RespondedAt)
                .ToListAsync();
        }

        public async Task UpdateAsync(Rsvp rsvp)
        {
            _db.Rsvps.Update(rsvp);
            await _db.SaveChangesAsync();
        }
    }
}
