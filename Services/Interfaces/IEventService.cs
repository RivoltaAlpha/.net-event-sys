using EventManagement.Models.DTOs.Event;

namespace EventManagement.Services.Interfaces;

public interface IEventService
{
    Task<IEnumerable<EventDto>> GetAllEventsAsync();
    Task<EventDto?> GetEventByIdAsync(int id);
    Task<EventDto> CreateEventAsync(CreateEventDto createEventDto);
    Task<EventDto?> UpdateEventAsync(int id, UpdateEventDto updateEventDto);
    Task<bool> DeleteEventAsync(int id);
    Task<IEnumerable<EventDto>> GetUpcomingEventsAsync();
}
