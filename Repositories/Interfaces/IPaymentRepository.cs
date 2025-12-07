using EventManagement.Models.Entities;

namespace EventManagement.Repositories.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<Payment?> GetByRegistrationIdAsync(int registrationId);
    Task<IEnumerable<Payment>> GetByTransactionIdAsync(string transactionId);
}
