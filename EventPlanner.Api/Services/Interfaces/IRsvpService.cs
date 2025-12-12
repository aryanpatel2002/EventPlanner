using System.Threading.Tasks;
using EventPlanner.Api.DTOs.Requests;
using EventPlanner.Api.DTOs.Responses;

namespace EventPlanner.Api.Services.Interfaces
{
    public interface IRsvpService
    {
        Task<RsvpResponse> RespondAsync(int eventId, int userId, RsvpRequest request);
    }
}
