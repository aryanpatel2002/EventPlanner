using System.Collections.Generic;
using System.Threading.Tasks;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Repositories
{
    public interface IRsvpRepository
    {
        Task<Rsvp> GetByIdAsync(int id);
        Task<List<Rsvp>> GetByEventAsync(int eventId);
        Task<Rsvp> GetByEventAndUserAsync(int eventId, int userId);
        Task<Rsvp> AddAsync(Rsvp rsvp);
        Task UpdateAsync(Rsvp rsvp);
        Task DeleteAsync(Rsvp rsvp);
    }
}
