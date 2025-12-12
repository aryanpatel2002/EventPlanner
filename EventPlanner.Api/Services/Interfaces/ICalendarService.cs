using System.Threading.Tasks;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Services.Interfaces
{
    public interface ICalendarService
    {
        Task<string> CreateCalendarEventAsync(Event evt, int organizerUserId);
        Task UpdateCalendarEventAsync(Event evt, int organizerUserId);
        Task DeleteCalendarEventAsync(string googleEventId, int organizerUserId);
    }
}
