using Microsoft.AspNetCore.Mvc;
using EventManagement.Models.DTOs.Registration;
using EventManagement.Services.Interfaces;

namespace EventManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RegistrationDto>>> GetAll()
    {
        var registrations = await _registrationService.GetAllRegistrationsAsync();
        return Ok(registrations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RegistrationDto>> GetById(int id)
    {
        var registrationDto = await _registrationService.GetRegistrationByIdAsync(id);
        if (registrationDto == null)
            return NotFound();

        return Ok(registrationDto);
    }

    [HttpPost]
    public async Task<ActionResult<RegistrationDto>> Create([FromBody] CreateRegistrationDto createRegistrationDto)
    {
        var registrationDto = await _registrationService.CreateRegistrationAsync(createRegistrationDto);
        return CreatedAtAction(nameof(GetById), new { id = registrationDto.RegistrationId }, registrationDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RegistrationDto>> Update(int id, [FromBody] UpdateRegistrationDto updateRegistrationDto)
    {
        var registrationDto = await _registrationService.UpdateRegistrationAsync(id, updateRegistrationDto);
        if (registrationDto == null)
            return NotFound();

        return Ok(registrationDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _registrationService.DeleteRegistrationAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
