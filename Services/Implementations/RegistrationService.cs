using AutoMapper;
using EventManagement.Models.DTOs.Registration;
using EventManagement.Models.Entities;
using EventManagement.Repositories.Interfaces;
using EventManagement.Services.Interfaces;

namespace EventManagement.Services.Implementations;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IMapper _mapper;

    public RegistrationService(
        IRegistrationRepository registrationRepository,
        IEventRepository eventRepository,
        IMapper mapper)
    {
        _registrationRepository = registrationRepository;
        _eventRepository = eventRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<RegistrationDto>> GetAllRegistrationsAsync()
    {
        var registrations = await _registrationRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<RegistrationDto>>(registrations);
    }

    public async Task<RegistrationDto?> GetRegistrationByIdAsync(int id)
    {
        var registration = await _registrationRepository.GetWithDetailsAsync(id);
        return registration == null ? null : _mapper.Map<RegistrationDto>(registration);
    }

    public async Task<RegistrationDto> CreateRegistrationAsync(CreateRegistrationDto createRegistrationDto)
    {
        var eventEntity = await _eventRepository.GetByIdAsync(createRegistrationDto.EventId);
        if (eventEntity == null)
            throw new InvalidOperationException("Event not found");

        var registration = _mapper.Map<Registration>(createRegistrationDto);
        registration.RegistrationDate = DateTime.UtcNow;
        registration.Status = "Pending";
        registration.TotalAmount = eventEntity.Price * createRegistrationDto.NumberOfTickets;

        await _registrationRepository.AddAsync(registration);

        var savedRegistration = await _registrationRepository.GetWithDetailsAsync(registration.Id);
        return _mapper.Map<RegistrationDto>(savedRegistration);
    }

    public async Task<RegistrationDto?> UpdateRegistrationAsync(int id, UpdateRegistrationDto updateRegistrationDto)
    {
        var registration = await _registrationRepository.GetByIdAsync(id);
        if (registration == null)
            return null;

        if (!string.IsNullOrEmpty(updateRegistrationDto.Status))
            registration.Status = updateRegistrationDto.Status;

        if (updateRegistrationDto.NumberOfTickets.HasValue)
        {
            var eventEntity = await _eventRepository.GetByIdAsync(registration.EventId);
            if (eventEntity != null)
            {
                registration.NumberOfTickets = updateRegistrationDto.NumberOfTickets.Value;
                registration.TotalAmount = eventEntity.Price * registration.NumberOfTickets;
            }
        }

        registration.UpdatedAt = DateTime.UtcNow;

        await _registrationRepository.UpdateAsync(registration);

        var updatedRegistration = await _registrationRepository.GetWithDetailsAsync(id);
        return _mapper.Map<RegistrationDto>(updatedRegistration);
    }

    public async Task<bool> DeleteRegistrationAsync(int id)
    {
        return await _registrationRepository.DeleteAsync(id);
    }
}
