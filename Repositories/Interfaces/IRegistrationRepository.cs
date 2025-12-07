using EventManagement.Models.Entities;

namespace EventManagement.Repositories.Interfaces;

public interface IRegistrationRepository : IRepository<Registration>
{
    Task<IEnumerable<Registration>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Registration>> GetByEventIdAsync(int eventId);
    Task<Registration?> GetWithDetailsAsync(int id);
}
