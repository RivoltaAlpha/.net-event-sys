using AutoMapper;
using EventManagement.Models.DTOs.Event;
using EventManagement.Models.Entities;
using EventManagement.Repositories.Interfaces;
using EventManagement.Services.Interfaces;

namespace EventManagement.Services.Implementations;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IMapper _mapper;

    public EventService(IEventRepository eventRepository, IMapper mapper)
    {
        _eventRepository = eventRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<EventDto>> GetAllEventsAsync()
    {
        var events = await _eventRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<EventDto>>(events);
    }

    public async Task<EventDto?> GetEventByIdAsync(int id)
    {
        var eventEntity = await _eventRepository.GetByIdAsync(id);
        return eventEntity == null ? null : _mapper.Map<EventDto>(eventEntity);
    }

    public async Task<EventDto> CreateEventAsync(CreateEventDto createEventDto)
    {
        var eventEntity = _mapper.Map<Event>(createEventDto);
        eventEntity.CreatedAt = DateTime.UtcNow;
        eventEntity.IsActive = true;

        await _eventRepository.AddAsync(eventEntity);
        return _mapper.Map<EventDto>(eventEntity);
    }

    public async Task<EventDto?> UpdateEventAsync(int id, UpdateEventDto updateEventDto)
    {
        var eventEntity = await _eventRepository.GetByIdAsync(id);
        if (eventEntity == null)
            return null;

        if (!string.IsNullOrEmpty(updateEventDto.Title))
            eventEntity.Title = updateEventDto.Title;

        if (!string.IsNullOrEmpty(updateEventDto.Description))
            eventEntity.Description = updateEventDto.Description;

        if (updateEventDto.StartDate.HasValue)
            eventEntity.StartDate = updateEventDto.StartDate.Value;

        if (updateEventDto.EndDate.HasValue)
            eventEntity.EndDate = updateEventDto.EndDate.Value;

        if (!string.IsNullOrEmpty(updateEventDto.Location))
            eventEntity.Location = updateEventDto.Location;

        if (updateEventDto.Capacity.HasValue)
            eventEntity.Capacity = updateEventDto.Capacity.Value;

        if (updateEventDto.Price.HasValue)
            eventEntity.Price = updateEventDto.Price.Value;

        if (!string.IsNullOrEmpty(updateEventDto.Category))
            eventEntity.Category = updateEventDto.Category;

        if (!string.IsNullOrEmpty(updateEventDto.ImageUrl))
            eventEntity.ImageUrl = updateEventDto.ImageUrl;

        if (updateEventDto.IsActive.HasValue)
            eventEntity.IsActive = updateEventDto.IsActive.Value;

        eventEntity.UpdatedAt = DateTime.UtcNow;

        await _eventRepository.UpdateAsync(eventEntity);
        return _mapper.Map<EventDto>(eventEntity);
    }

    public async Task<bool> DeleteEventAsync(int id)
    {
        return await _eventRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<EventDto>> GetUpcomingEventsAsync()
    {
        var events = await _eventRepository.GetUpcomingEventsAsync();
        return _mapper.Map<IEnumerable<EventDto>>(events);
    }
}
