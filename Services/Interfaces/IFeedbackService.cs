using EventManagement.Models.DTOs.Feedback;

namespace EventManagement.Services.Interfaces;

public interface IFeedbackService
{
    Task<IEnumerable<FeedbackDto>> GetAllFeedbacksAsync();
    Task<FeedbackDto?> GetFeedbackByIdAsync(int id);
    Task<FeedbackDto> CreateFeedbackAsync(CreateFeedbackDto createFeedbackDto);
    Task<bool> DeleteFeedbackAsync(int id);
}
