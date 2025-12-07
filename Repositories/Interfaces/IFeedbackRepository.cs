using EventManagement.Models.Entities;

namespace EventManagement.Repositories.Interfaces;

public interface IFeedbackRepository : IRepository<Feedback>
{
    Task<IEnumerable<Feedback>> GetByEventIdAsync(int eventId);
    Task<IEnumerable<Feedback>> GetByUserIdAsync(int userId);
    Task<double> GetAverageRatingForEventAsync(int eventId);
}
