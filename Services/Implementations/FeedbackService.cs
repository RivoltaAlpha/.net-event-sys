using AutoMapper;
using EventManagement.Models.DTOs.Feedback;
using EventManagement.Models.Entities;
using EventManagement.Repositories.Interfaces;
using EventManagement.Services.Interfaces;

namespace EventManagement.Services.Implementations;

public class FeedbackService : IFeedbackService
{
    private readonly IFeedbackRepository _feedbackRepository;
    private readonly IMapper _mapper;

    public FeedbackService(IFeedbackRepository feedbackRepository, IMapper mapper)
    {
        _feedbackRepository = feedbackRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<FeedbackDto>> GetAllFeedbacksAsync()
    {
        var feedbacks = await _feedbackRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<FeedbackDto>>(feedbacks);
    }

    public async Task<FeedbackDto?> GetFeedbackByIdAsync(int id)
    {
        var feedback = await _feedbackRepository.GetByIdAsync(id);
        return feedback == null ? null : _mapper.Map<FeedbackDto>(feedback);
    }

    public async Task<FeedbackDto> CreateFeedbackAsync(CreateFeedbackDto createFeedbackDto)
    {
        var feedback = _mapper.Map<Feedback>(createFeedbackDto);
        feedback.CreatedAt = DateTime.UtcNow;

        await _feedbackRepository.AddAsync(feedback);
        return _mapper.Map<FeedbackDto>(feedback);
    }

    public async Task<bool> DeleteFeedbackAsync(int id)
    {
        return await _feedbackRepository.DeleteAsync(id);
    }
}
