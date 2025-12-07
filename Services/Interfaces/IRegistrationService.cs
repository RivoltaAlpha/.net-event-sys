using EventManagement.Models.DTOs.Registration;

namespace EventManagement.Services.Interfaces;

public interface IRegistrationService
{
    Task<IEnumerable<RegistrationDto>> GetAllRegistrationsAsync();
    Task<RegistrationDto?> GetRegistrationByIdAsync(int id);
    Task<RegistrationDto> CreateRegistrationAsync(CreateRegistrationDto createRegistrationDto);
    Task<RegistrationDto?> UpdateRegistrationAsync(int id, UpdateRegistrationDto updateRegistrationDto);
    Task<bool> DeleteRegistrationAsync(int id);
}
