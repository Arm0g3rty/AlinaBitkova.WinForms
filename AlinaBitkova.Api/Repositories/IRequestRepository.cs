using AlinaBitkova.Api.Models;

namespace AlinaBitkova.Api.Repositories;

public interface IRequestRepository
{
    Task<List<Request>> GetAllAsync();
    Task<Request?> GetByIdAsync(Guid id);
    Task AddAsync(Request request);
    Task UpdateAsync(Request request);
    Task DeleteAsync(Guid id);
}