using RequestTracker.Models;

namespace RequestTracker.Services;

public interface IRequestService
{
    Task<List<UserRequest>> GetAllAsync(RequestStatus? status = null);
    Task<UserRequest?> GetByIdAsync(Guid id);
    Task<UserRequest> CreateAsync(RequestCreateDto dto);
    Task<UserRequest?> UpdateAsync(Guid id, RequestUpdateDto dto);
    Task<UserRequest?> ChangeStatusAsync(Guid id, RequestStatus status);
    Task<bool> DeleteAsync(Guid id);
}
