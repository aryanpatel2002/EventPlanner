using System.Collections.Generic;
using System.Threading.Tasks;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Repositories
{
    public interface IGuestRepository
    {
        Task<Guest> GetByIdAsync(int id);
        Task<List<Guest>> GetByEventAsync(int eventId);
        Task<List<Guest>> GetAllAsync();
        Task<Guest> AddAsync(Guest guest);
        Task UpdateAsync(Guest guest);
        Task DeleteAsync(Guest guest);
    }
}
