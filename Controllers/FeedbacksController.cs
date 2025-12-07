using Microsoft.AspNetCore.Mvc;
using EventManagement.Models.DTOs.Feedback;
using EventManagement.Services.Interfaces;

namespace EventManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FeedbacksController : ControllerBase
{
    private readonly IFeedbackService _feedbackService;

    public FeedbacksController(IFeedbackService feedbackService)
    {
        _feedbackService = feedbackService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FeedbackDto>>> GetAll()
    {
        var feedbacks = await _feedbackService.GetAllFeedbacksAsync();
        return Ok(feedbacks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FeedbackDto>> GetById(int id)
    {
        var feedbackDto = await _feedbackService.GetFeedbackByIdAsync(id);
        if (feedbackDto == null)
            return NotFound();

        return Ok(feedbackDto);
    }

    [HttpPost]
    public async Task<ActionResult<FeedbackDto>> Create([FromBody] CreateFeedbackDto createFeedbackDto)
    {
        var feedbackDto = await _feedbackService.CreateFeedbackAsync(createFeedbackDto);
        return CreatedAtAction(nameof(GetById), new { id = feedbackDto.FeedbackId }, feedbackDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _feedbackService.DeleteFeedbackAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
