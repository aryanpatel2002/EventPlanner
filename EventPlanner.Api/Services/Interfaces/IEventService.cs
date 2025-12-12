using System.Collections.Generic;
using System.Threading.Tasks;
using EventPlanner.Api.DTOs.Requests;
using EventPlanner.Api.DTOs.Responses;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Services.Interfaces
{
    public interface IEventService
    {
        Task<EventResponse> GetByIdAsync(int id);
        Task<List<EventResponse>> GetAllAsync();
        Task<EventResponse> CreateAsync(CreateEventRequest dto, int organizerId);
        Task<EventResponse> UpdateAsync(int id, UpdateEventRequest dto, int userId);
        Task DeleteAsync(int id, int userId);
        Task InviteGuestsAsync(int eventId, IEnumerable<string> guestEmails);
    }
}
