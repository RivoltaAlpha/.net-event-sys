using AutoMapper;
using EventManagement.Models.DTOs.Payment;
using EventManagement.Models.Entities;
using EventManagement.Repositories.Interfaces;
using EventManagement.Services.Interfaces;

namespace EventManagement.Services.Implementations;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IMapper _mapper;

    public PaymentService(IPaymentRepository paymentRepository, IMapper mapper)
    {
        _paymentRepository = paymentRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
    {
        var payments = await _paymentRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<PaymentDto>>(payments);
    }

    public async Task<PaymentDto?> GetPaymentByIdAsync(int id)
    {
        var payment = await _paymentRepository.GetByIdAsync(id);
        return payment == null ? null : _mapper.Map<PaymentDto>(payment);
    }

    public async Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto createPaymentDto)
    {
        var payment = _mapper.Map<Payment>(createPaymentDto);
        payment.PaymentDate = DateTime.UtcNow;
        payment.Status = "Completed";

        await _paymentRepository.AddAsync(payment);
        return _mapper.Map<PaymentDto>(payment);
    }

    public async Task<bool> DeletePaymentAsync(int id)
    {
        return await _paymentRepository.DeleteAsync(id);
    }
}
