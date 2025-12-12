using AutoMapper;
using EventPlanner.Api.Entities;
using EventPlanner.Api.DTOs.Responses;

namespace EventPlanner.Api.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Event → Response
            CreateMap<Event, EventResponse>();

            // RSVP
            CreateMap<Rsvp, RsvpResponse>();

            // Attachment
            CreateMap<Attachment, AttachmentResponse>();

            // Guest
            CreateMap<Guest, GuestResponse>();

            // User → UserSummary
            CreateMap<User, UserSummary>()
                .ForMember(dest => dest.FullName,
                    opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.Role,
                    opt => opt.MapFrom(src => src.Role.ToString()));
        }
    }
}
