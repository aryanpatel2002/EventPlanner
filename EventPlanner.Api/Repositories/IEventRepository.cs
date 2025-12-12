using System.Collections.Generic;
using System.Threading.Tasks;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Repositories
{
    public interface IEventRepository
    {
        Task<Event> GetByIdAsync(int id);
        Task<List<Event>> GetAllAsync();
        Task<List<Event>> GetUpcomingAsync(int daysAhead = 30);
        Task<List<Event>> GetByOrganizerAsync(int organizerId);
        Task<List<Event>> GetMyEventsAsync(int userId); // events user is invited/organizer of
        Task<Event> AddAsync(Event evt);
        Task UpdateAsync(Event evt);
        Task DeleteAsync(Event evt);
    }
}
