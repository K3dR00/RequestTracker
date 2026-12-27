using RequestTracker.Models;

namespace RequestTracker.Repositories;

public interface IRequestRepository
{
    Task<List<UserRequest>> GetAllAsync();
    Task<UserRequest?> GetByIdAsync(Guid id);
    Task AddAsync(UserRequest request);
    Task UpdateAsync(UserRequest request);
    Task DeleteAsync(Guid id);
}
