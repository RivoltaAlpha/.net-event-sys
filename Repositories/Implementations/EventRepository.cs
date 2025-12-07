using Microsoft.EntityFrameworkCore;
using EventManagement.Data;
using EventManagement.Models.Entities;
using EventManagement.Repositories.Interfaces;

namespace EventManagement.Repositories.Implementations;

public class EventRepository : Repository<Event>, IEventRepository
{
    public EventRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Event>> GetActiveEventsAsync()
    {
        return await _dbSet.Where(e => e.IsActive).ToListAsync();
    }

    public async Task<IEnumerable<Event>> GetEventsByCategoryAsync(string category)
    {
        return await _dbSet.Where(e => e.Category == category && e.IsActive).ToListAsync();
    }

    public async Task<IEnumerable<Event>> GetUpcomingEventsAsync()
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Where(e => e.StartDate > now && e.IsActive)
            .OrderBy(e => e.StartDate)
            .ToListAsync();
    }
}
