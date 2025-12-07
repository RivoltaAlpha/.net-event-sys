using AutoMapper;
using EventManagement.Models.Entities;
using EventManagement.Models.DTOs.User;
using EventManagement.Models.DTOs.Event;
using EventManagement.Models.DTOs.Registration;
using EventManagement.Models.DTOs.Payment;
using EventManagement.Models.DTOs.Feedback;

namespace EventManagement.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Event mappings
            CreateMap<Event, EventDto>()
                .ForMember(dest => dest.CreatedByUserName, opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.TotalRegistrations, opt => opt.MapFrom(src => src.Registrations.Count))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 
                    src.Feedbacks.Any() ? src.Feedbacks.Average(f => f.Rating) : 0));
            
            CreateMap<CreateEventDto, Event>();
            CreateMap<UpdateEventDto, Event>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Registration mappings
            CreateMap<Registration, RegistrationDto>()
                .ForMember(dest => dest.EventName, opt => opt.MapFrom(src => src.Event.EventName))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name));
            
            CreateMap<CreateRegistrationDto, Registration>();

            // Payment mappings
            CreateMap<Payment, PaymentDto>();
            CreateMap<CreatePaymentDto, Payment>();

            // Feedback mappings
            CreateMap<Feedback, FeedbackDto>()
                .ForMember(dest => dest.EventName, opt => opt.MapFrom(src => src.Event.EventName))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name));
            
            CreateMap<CreateFeedbackDto, Feedback>();
        }
    }
}