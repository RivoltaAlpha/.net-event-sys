using Microsoft.AspNetCore.Mvc;
using EventManagement.Models.DTOs.Payment;
using EventManagement.Services.Interfaces;

namespace EventManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAll()
    {
        var payments = await _paymentService.GetAllPaymentsAsync();
        return Ok(payments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentDto>> GetById(int id)
    {
        var paymentDto = await _paymentService.GetPaymentByIdAsync(id);
        if (paymentDto == null)
            return NotFound();

        return Ok(paymentDto);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentDto>> Create([FromBody] CreatePaymentDto createPaymentDto)
    {
        var paymentDto = await _paymentService.CreatePaymentAsync(createPaymentDto);
        return CreatedAtAction(nameof(GetById), new { id = paymentDto.PaymentId }, paymentDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _paymentService.DeletePaymentAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
