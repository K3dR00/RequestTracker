using RequestTracker.Models;
using RequestTracker.Repositories;

namespace RequestTracker.Services;

public class RequestService : IRequestService
{
    private readonly IRequestRepository _repository;

    public RequestService(IRequestRepository repository)
        => _repository = repository;

    public async Task<List<UserRequest>> GetAllAsync(RequestStatus? status = null)
    {
        var all = await _repository.GetAllAsync();
        return status is null ? all : all.Where(r => r.Status == status).ToList();
    }

    public Task<UserRequest?> GetByIdAsync(Guid id)
        => _repository.GetByIdAsync(id);

    public async Task<UserRequest> CreateAsync(RequestCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Тема заявки обязательна");

        var request = new UserRequest
        {
            Title = dto.Title,
            Description = dto.Description,
            AuthorName = string.IsNullOrWhiteSpace(dto.AuthorName) ? "Аноним" : dto.AuthorName,
            Priority = string.IsNullOrWhiteSpace(dto.Priority) ? "Medium" : dto.Priority,
            Status = RequestStatus.New,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(request);
        return request;
    }

    public async Task<UserRequest?> UpdateAsync(Guid id, RequestUpdateDto dto)
    {
        var request = await _repository.GetByIdAsync(id);
        if (request is null) return null;

        if (!string.IsNullOrWhiteSpace(dto.Title)) request.Title = dto.Title;
        if (dto.Description is not null) request.Description = dto.Description;
        if (!string.IsNullOrWhiteSpace(dto.Priority)) request.Priority = dto.Priority;

        await _repository.UpdateAsync(request);
        return request;
    }

    public async Task<UserRequest?> ChangeStatusAsync(Guid id, RequestStatus status)
    {
        var request = await _repository.GetByIdAsync(id);
        if (request is null) return null;

        request.Status = status;
        await _repository.UpdateAsync(request);
        return request;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var request = await _repository.GetByIdAsync(id);
        if (request is null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}
