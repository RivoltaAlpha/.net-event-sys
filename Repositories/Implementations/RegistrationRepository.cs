using Microsoft.EntityFrameworkCore;
using EventManagement.Data;
using EventManagement.Models.Entities;
using EventManagement.Repositories.Interfaces;

namespace EventManagement.Repositories.Implementations;

public class RegistrationRepository : Repository<Registration>, IRegistrationRepository
{
    public RegistrationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Registration>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(r => r.Event)
            .Include(r => r.Payment)
            .Where(r => r.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Registration>> GetByEventIdAsync(int eventId)
    {
        return await _dbSet
            .Include(r => r.User)
            .Include(r => r.Payment)
            .Where(r => r.EventId == eventId)
            .ToListAsync();
    }

    public async Task<Registration?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(r => r.User)
            .Include(r => r.Event)
            .Include(r => r.Payment)
            .FirstOrDefaultAsync(r => r.Id == id);
    }
}
