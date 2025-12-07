using Microsoft.EntityFrameworkCore;
using EventManagement.Data;
using EventManagement.Models.Entities;
using EventManagement.Repositories.Interfaces;

namespace EventManagement.Repositories.Implementations;

public class PaymentRepository : Repository<Payment>, IPaymentRepository
{
    public PaymentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Payment?> GetByRegistrationIdAsync(int registrationId)
    {
        return await _dbSet
            .Include(p => p.Registration)
            .FirstOrDefaultAsync(p => p.RegistrationId == registrationId);
    }

    public async Task<IEnumerable<Payment>> GetByTransactionIdAsync(string transactionId)
    {
        return await _dbSet
            .Include(p => p.Registration)
            .Where(p => p.TransactionId == transactionId)
            .ToListAsync();
    }
}
