using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EventPlanner.Api.Data;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Repositories.Impl
{
    public class GuestRepository : IGuestRepository
    {
        private readonly AppDbContext _db;
        public GuestRepository(AppDbContext db) => _db = db;

        public async Task<Guest> AddAsync(Guest guest)
        {
            _db.Guests.Add(guest);
            await _db.SaveChangesAsync();
            return guest;
        }

        public async Task UpdateAsync(Guest guest)
        {
            _db.Guests.Update(guest);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guest guest)
        {
            _db.Guests.Remove(guest);
            await _db.SaveChangesAsync();
        }

        public async Task<Guest> GetByIdAsync(int id)
        {
            return await _db.Guests.FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<List<Guest>> GetByEventAsync(int eventId)
        {
            return await _db.Guests
                .Where(g => g.EventId == eventId)
                .OrderBy(g => g.Email)
                .ToListAsync();
        }

        public async Task<List<Guest>> GetAllAsync()
        {
            return await _db.Guests.Include(g => g.Event).ToListAsync();
        }
    }
}
