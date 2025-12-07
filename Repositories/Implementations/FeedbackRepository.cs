using Microsoft.EntityFrameworkCore;
using EventManagement.Data;
using EventManagement.Models.Entities;
using EventManagement.Repositories.Interfaces;

namespace EventManagement.Repositories.Implementations;

public class FeedbackRepository : Repository<Feedback>, IFeedbackRepository
{
    public FeedbackRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Feedback>> GetByEventIdAsync(int eventId)
    {
        return await _dbSet
            .Include(f => f.User)
            .Where(f => f.EventId == eventId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Feedback>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(f => f.Event)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task<double> GetAverageRatingForEventAsync(int eventId)
    {
        var feedbacks = await _dbSet.Where(f => f.EventId == eventId).ToListAsync();
        if (!feedbacks.Any())
            return 0;

        return feedbacks.Average(f => f.Rating);
    }
}
